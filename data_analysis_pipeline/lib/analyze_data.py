from __future__ import annotations

import argparse
import csv
import json
import math
import statistics
from collections import defaultdict
from dataclasses import dataclass
from datetime import datetime
from itertools import combinations
from pathlib import Path
from typing import Any

import numpy as np
import pandas as pd
from scipy import stats
from statsmodels.stats.contingency_tables import cochrans_q, mcnemar
from statsmodels.stats.anova import AnovaRM


PRACTICE_TRIALS = 5
RT_FLOOR_MS = 150.0
RT_MAD_MULTIPLIER = 3.0
FBC_MIRROR_TOLERANCE_DEG = 30.0

CONDITION_MAP = {
    0: "Congruent",
    1: "Incongruent",
    2: "AudioOnly",
}

CONDITION_DISPLAY_MAP = {
    "Congruent": "Congruent",
    "Incongruent": "Incongruent",
    "AudioOnly": "Audio-only",
}

CONDITION_ORDER = ["Congruent", "Incongruent", "AudioOnly"]

TRIALS_PER_CONDITION = 20

OUTCOME_MAP = {
    0: "Miss",
    1: "HitRealTarget",
    2: "HitFakeTarget",
}


def condition_display(condition: str) -> str:
    return CONDITION_DISPLAY_MAP.get(condition, condition)


def condition_sort_key(condition: str) -> int:
    try:
        return CONDITION_ORDER.index(condition)
    except ValueError:
        return len(CONDITION_ORDER)


@dataclass(frozen=True)
class SessionInfo:
    analysis_participant_id: str
    source_folder: str
    session_id: str
    jsonl_path: Path


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(
        description=(
            "Process raw VR localization trials.jsonl files into methodology-aligned "
            "trial-level and analysis-ready CSV outputs."
        )
    )
    parser.add_argument(
        "--input-root",
        default="/Users/goldenfung/Documents/Research/Participant_P000",
        help="Folder containing session subfolders with trials.jsonl files.",
    )
    parser.add_argument(
        "--output-dir",
        default="./analysis_outputs",
        help="Folder where processed CSV outputs will be written.",
    )
    parser.add_argument(
        "--no-plots",
        action="store_true",
        default=False,
        help="Skip figure generation (useful for CI or headless environments).",
    )
    return parser.parse_args()


def parse_iso8601(timestamp: str | None) -> datetime | None:
    if not timestamp:
        return None
    if "." in timestamp:
        base, frac = timestamp.split(".", 1)
        suffix = ""
        if "Z" in frac:
            frac, suffix = frac.split("Z", 1)
            suffix = "Z"
        elif "+" in frac:
            frac, suffix = frac.split("+", 1)
            suffix = "+" + suffix
        elif "-" in frac:
            frac, suffix = frac.split("-", 1)
            suffix = "-" + suffix
            
        timestamp = f"{base}.{frac[:6]}{suffix}"
        
    return datetime.fromisoformat(timestamp.replace("Z", "+00:00"))


def wrap_angle_deg(angle: float) -> float:
    wrapped = ((angle + 180.0) % 360.0) - 180.0
    if wrapped == -180.0:
        return 180.0
    return wrapped


def to_float(value: Any) -> float | None:
    if value is None:
        return None
    try:
        result = float(value)
    except (TypeError, ValueError):
        return None
    if math.isfinite(result):
        return result
    return None


def deg2rad(angle_deg: float) -> float:
    return math.radians(angle_deg)


def great_circle_distance_deg(
    azimuth_a_deg: float,
    elevation_a_deg: float,
    azimuth_b_deg: float,
    elevation_b_deg: float,
) -> float:
    azimuth_a = deg2rad(azimuth_a_deg)
    elevation_a = deg2rad(elevation_a_deg)
    azimuth_b = deg2rad(azimuth_b_deg)
    elevation_b = deg2rad(elevation_b_deg)
    cosine = (
        math.sin(elevation_a) * math.sin(elevation_b)
        + math.cos(elevation_a)
        * math.cos(elevation_b)
        * math.cos(azimuth_a - azimuth_b)
    )
    cosine = min(1.0, max(-1.0, cosine))
    return math.degrees(math.acos(cosine))


def azimuth_error_deg(hand_azimuth_deg: float, target_azimuth_deg: float) -> float:
    return wrap_angle_deg(hand_azimuth_deg - target_azimuth_deg)


def elevation_error_deg(hand_elevation_deg: float, target_elevation_deg: float) -> float:
    return hand_elevation_deg - target_elevation_deg


def mirror_azimuth_deg(target_azimuth_deg: float) -> float:
    return wrap_angle_deg(180.0 - target_azimuth_deg)


def is_front_hemisphere(azimuth_deg: float) -> bool:
    return abs(wrap_angle_deg(azimuth_deg)) <= 90.0


def compute_fbc(
    hand_azimuth_deg: float,
    hand_elevation_deg: float,
    target_azimuth_deg: float,
    target_elevation_deg: float,
) -> tuple[bool, float]:
    angular_error = great_circle_distance_deg(
        hand_azimuth_deg,
        hand_elevation_deg,
        target_azimuth_deg,
        target_elevation_deg,
    )
    mirrored_azimuth = mirror_azimuth_deg(target_azimuth_deg)
    mirror_distance = great_circle_distance_deg(
        hand_azimuth_deg,
        hand_elevation_deg,
        mirrored_azimuth,
        target_elevation_deg,
    )
    opposite_hemisphere = is_front_hemisphere(hand_azimuth_deg) != is_front_hemisphere(target_azimuth_deg)
    is_fbc = (
        angular_error > 90.0
        and opposite_hemisphere
        and mirror_distance <= FBC_MIRROR_TOLERANCE_DEG
    )
    return is_fbc, mirror_distance


def median_absolute_deviation(values: list[float]) -> float:
    if not values:
        return 0.0
    median_value = statistics.median(values)
    deviations = [abs(value - median_value) for value in values]
    return statistics.median(deviations)


def safe_divide(numerator: float, denominator: float) -> float | None:
    if denominator == 0.0:
        return None
    return numerator / denominator


def format_value(value: Any) -> str:
    if value is None:
        return ""
    if isinstance(value, bool):
        return "True" if value else "False"
    if isinstance(value, float):
        if math.isnan(value) or math.isinf(value):
            return ""
        return f"{value:.6f}"
    return str(value)


def find_session_files(input_root: Path) -> list[SessionInfo]:
    session_paths = sorted(input_root.glob("Session_*/trials.jsonl"))
    if not session_paths:
        raise FileNotFoundError(f"No session trials.jsonl files found under {input_root}")

    sessions: list[SessionInfo] = []
    for index, jsonl_path in enumerate(session_paths, start=1):
        session_id = jsonl_path.parent.name
        sessions.append(
            SessionInfo(
                analysis_participant_id=f"P{index:03d}",
                source_folder=input_root.name,
                session_id=session_id,
                jsonl_path=jsonl_path,
            )
        )
    return sessions


def _extract_attempt(attempt: dict[str, Any] | None, start_time: datetime | None, target_az: float | None, target_el: float | None, decoy_az: float | None, decoy_el: float | None, condition: str) -> dict[str, Any]:
    if not attempt:
        return {
            "response_time_ms": None,
            "hand_azimuth_deg": None,
            "hand_elevation_deg": None,
            "head_azimuth_deg": None,
            "head_elevation_deg": None,
            "angular_error_deg": None,
            "azimuth_error_deg": None,
            "elevation_error_deg": None,
            "head_hand_dissociation_deg": None,
            "head_decoy_distance_deg": None,
            "decoy_distance_deg": None,
            "vbi": None,
            "is_fbc": None,
            "fbc_mirror_distance_deg": None,
        }
    click_time = parse_iso8601(attempt.get("Timestamp_UtcIso"))
    rt = (click_time - start_time).total_seconds() * 1000.0 if start_time and click_time else None
    
    hand_az = to_float(attempt.get("Hand_Azimuth_deg"))
    hand_az = wrap_angle_deg(hand_az) if hand_az is not None else None
    hand_el = to_float(attempt.get("Hand_Elevation_deg"))
    
    head_az = to_float(attempt.get("Head_Azimuth_deg"))
    head_az = wrap_angle_deg(head_az) if head_az is not None else None
    head_el = to_float(attempt.get("Head_Elevation_deg"))
    
    ang_err = None
    az_err = None
    el_err = None
    hhd = None
    hdd = None
    dd = None
    vbi = None
    fbc = None
    fbc_dist = None
    
    missing = rt is None or target_az is None or target_el is None or hand_az is None or hand_el is None or head_az is None or head_el is None
    if condition == "Incongruent" and (decoy_az is None or decoy_el is None):
        missing = True
        
    if not missing:
        ang_err = great_circle_distance_deg(hand_az, hand_el, target_az, target_el)  # type: ignore
        az_err = azimuth_error_deg(hand_az, target_az) # type: ignore
        el_err = elevation_error_deg(hand_el, target_el) # type: ignore
        hhd = great_circle_distance_deg(head_az, head_el, hand_az, hand_el) # type: ignore
        fbc, fbc_dist = compute_fbc(hand_az, hand_el, target_az, target_el) # type: ignore
        if condition == "Incongruent" and decoy_az is not None and decoy_el is not None:
            hdd = great_circle_distance_deg(head_az, head_el, decoy_az, decoy_el) # type: ignore
            dd = great_circle_distance_deg(hand_az, hand_el, decoy_az, decoy_el) # type: ignore
            vbi = safe_divide(ang_err - dd, ang_err + dd)
            
    return {
        "response_time_ms": rt,
        "hand_azimuth_deg": hand_az,
        "hand_elevation_deg": hand_el,
        "head_azimuth_deg": head_az,
        "head_elevation_deg": head_el,
        "angular_error_deg": ang_err,
        "azimuth_error_deg": az_err,
        "elevation_error_deg": el_err,
        "head_hand_dissociation_deg": hhd,
        "head_decoy_distance_deg": hdd,
        "decoy_distance_deg": dd,
        "vbi": vbi,
        "is_fbc": fbc,
        "fbc_mirror_distance_deg": fbc_dist,
    }

def build_trial_record(session: SessionInfo, raw_trial: dict[str, Any]) -> dict[str, Any]:
    trial_id = int(raw_trial["TrialID"])
    is_practice = trial_id <= PRACTICE_TRIALS
    condition_code = int(raw_trial["Condition"])
    condition_name = CONDITION_MAP[condition_code]
    attempts = raw_trial.get("Attempts", [])
    
    first_op = attempts[0] if attempts else None
    final_op = attempts[-1] if attempts else None

    start_time = parse_iso8601(raw_trial.get("Timestamp_Start_UtcIso"))
    
    target_azimuth_deg = None
    target_elevation_deg = None
    decoy_azimuth_deg = None
    decoy_elevation_deg = None
    
    if first_op:
        t_az = to_float(first_op.get("Target_Azimuth_deg"))
        target_azimuth_deg = wrap_angle_deg(t_az) if t_az is not None else None
        target_elevation_deg = to_float(first_op.get("Target_Elevation_deg"))
        if first_op.get("HasDecoy"):
            d_az = to_float(first_op.get("Decoy_Azimuth_deg"))
            decoy_azimuth_deg = wrap_angle_deg(d_az) if d_az is not None else None
            decoy_elevation_deg = to_float(first_op.get("Decoy_Elevation_deg"))

    first = _extract_attempt(first_op, start_time, target_azimuth_deg, target_elevation_deg, decoy_azimuth_deg, decoy_elevation_deg, condition_name)
    final = _extract_attempt(final_op, start_time, target_azimuth_deg, target_elevation_deg, decoy_azimuth_deg, decoy_elevation_deg, condition_name)
    
    missing_data = first["response_time_ms"] is None or final["response_time_ms"] is None
    if condition_name == "Incongruent":
        if decoy_azimuth_deg is None or decoy_elevation_deg is None:
            missing_data = True
            
    attempt_count = len(attempts)
    trial_success = bool(raw_trial.get("Success", False))
    response_outcome = OUTCOME_MAP.get(int(final_op.get("Outcome", -1))) if final_op and final_op.get("Outcome") is not None else ""
    hit_on_first_attempt = (attempt_count == 1)

    return {
        "analysis_participant_id": session.analysis_participant_id,
        "raw_participant_id": raw_trial.get("ParticipantID", ""),
        "source_folder": session.source_folder,
        "session_id": session.session_id,
        "trial_id": trial_id,
        "trial_order_idx": max(0, trial_id - PRACTICE_TRIALS),
        "is_practice": is_practice,
        "condition_code": condition_code,
        "condition": condition_name,
        "session_start_utc": raw_trial.get("SessionStart_UtcIso", ""),
        "trial_start_utc": raw_trial.get("Timestamp_Start_UtcIso", ""),
        "response_utc": final_op.get("Timestamp_UtcIso", "") if final_op else "",
        "attempts_allowed": raw_trial.get("AttemptsAllowed", ""),
        "attempt_count": attempt_count,
        "trial_success": trial_success,
        "hit_on_first_attempt": hit_on_first_attempt,
        "response_outcome": response_outcome,
        
        "target_azimuth_deg": target_azimuth_deg,
        "target_elevation_deg": target_elevation_deg,
        "decoy_azimuth_deg": decoy_azimuth_deg,
        "decoy_elevation_deg": decoy_elevation_deg,

        "first_response_time_ms": first["response_time_ms"],
        "first_hand_azimuth_deg": first["hand_azimuth_deg"],
        "first_hand_elevation_deg": first["hand_elevation_deg"],
        "first_head_azimuth_deg": first["head_azimuth_deg"],
        "first_head_elevation_deg": first["head_elevation_deg"],
        "first_angular_error_deg": first["angular_error_deg"],
        "first_azimuth_error_deg": first["azimuth_error_deg"],
        "first_elevation_error_deg": first["elevation_error_deg"],
        "first_is_fbc": first["is_fbc"],
        "first_fbc_mirror_distance_deg": first["fbc_mirror_distance_deg"],
        "first_vbi": first["vbi"],
        "first_head_hand_dissociation_deg": first["head_hand_dissociation_deg"],
        "first_head_decoy_distance_deg": first["head_decoy_distance_deg"],
        "first_decoy_distance_deg": first["decoy_distance_deg"],

        "final_response_time_ms": final["response_time_ms"],
        "final_hand_azimuth_deg": final["hand_azimuth_deg"],
        "final_hand_elevation_deg": final["hand_elevation_deg"],
        "final_head_azimuth_deg": final["head_azimuth_deg"],
        "final_head_elevation_deg": final["head_elevation_deg"],
        "final_angular_error_deg": final["angular_error_deg"],
        "final_azimuth_error_deg": final["azimuth_error_deg"],
        "final_elevation_error_deg": final["elevation_error_deg"],
        "final_is_fbc": final["is_fbc"],
        "final_fbc_mirror_distance_deg": final["fbc_mirror_distance_deg"],
        "final_vbi": final["vbi"],
        "final_head_hand_dissociation_deg": final["head_hand_dissociation_deg"],
        "final_head_decoy_distance_deg": final["head_decoy_distance_deg"],
        "final_decoy_distance_deg": final["decoy_distance_deg"],

        "missing_data": missing_data,
        "rt_too_fast": False,
        "rt_slow_outlier": False,
        "exclude_for_rt": False,
        "exclude_for_alignment": False,
        "retain_for_main_analysis": False,
        "retain_for_unfiltered_analysis": False,
        "participant_excluded": False,
    }


def apply_rt_rules(trial_rows: list[dict[str, Any]]) -> None:
    grouped: dict[tuple[str, str], list[dict[str, Any]]] = {}
    for row in trial_rows:
        if row["is_practice"] or row["missing_data"]:
            continue
        grouped.setdefault((row["analysis_participant_id"], row["condition"]), []).append(row)

    thresholds: dict[tuple[str, str], tuple[float, float, float]] = {}
    for key, rows in grouped.items():
        rts = [row["first_response_time_ms"] for row in rows if row["first_response_time_ms"] is not None]
        if not rts:
            thresholds[key] = (math.nan, math.nan, math.nan)
            continue
        median_rt = statistics.median(rts)
        mad_rt = median_absolute_deviation(rts)
        upper_bound = median_rt + (RT_MAD_MULTIPLIER * mad_rt)
        thresholds[key] = (median_rt, mad_rt, upper_bound)

    for row in trial_rows:
        if row["is_practice"] or row["missing_data"] or row["first_response_time_ms"] is None:
            continue
        _, _, upper_bound = thresholds[(row["analysis_participant_id"], row["condition"])]
        row["rt_too_fast"] = row["first_response_time_ms"] < RT_FLOOR_MS
        row["rt_slow_outlier"] = row["first_response_time_ms"] > upper_bound
        row["exclude_for_rt"] = row["rt_too_fast"] or row["rt_slow_outlier"]


def apply_alignment_rule(trial_rows: list[dict[str, Any]]) -> None:
    for row in trial_rows:
        # 30-degree alignment filter has been removed to preserve
        # auditory-dominant and conflict-hesitation trials.
        row["exclude_for_alignment"] = False


def apply_retention_rule(trial_rows: list[dict[str, Any]]) -> list[dict[str, Any]]:
    participant_condition_counts: dict[tuple[str, str], int] = {}

    for row in trial_rows:
        if row["is_practice"]:
            continue
        retain_unfiltered = (
            not row["missing_data"]
            and not row["exclude_for_rt"]
        )
        retain_trial = retain_unfiltered and not row["exclude_for_alignment"]
        row["retain_for_main_analysis"] = retain_trial
        row["retain_for_unfiltered_analysis"] = retain_unfiltered
        if retain_trial:
            key = (row["analysis_participant_id"], row["condition"])
            participant_condition_counts[key] = participant_condition_counts.get(key, 0) + 1

    exclusion_rows: list[dict[str, Any]] = []

    condition_targets = {"Congruent": TRIALS_PER_CONDITION, "Incongruent": TRIALS_PER_CONDITION, "AudioOnly": TRIALS_PER_CONDITION}
    participants = sorted({row["analysis_participant_id"] for row in trial_rows})
    for participant_id in participants:
        for condition_name, target_count in condition_targets.items():
            retained_count = participant_condition_counts.get((participant_id, condition_name), 0)
            exclusion_rows.append(
                {
                    "analysis_participant_id": participant_id,
                    "condition": condition_name,
                    "retained_trials": retained_count,
                    "expected_trials": target_count,
                    "retained_ratio": safe_divide(retained_count, target_count),
                    "below_retention_threshold": False,
                }
            )

    for row in trial_rows:
        row["participant_excluded"] = False

    return exclusion_rows


def build_condition_summary(trial_rows: list[dict[str, Any]], retention_key: str = "retain_for_main_analysis") -> list[dict[str, Any]]:
    summary_rows: list[dict[str, Any]] = []
    participants = sorted({row["analysis_participant_id"] for row in trial_rows})
    conditions = ["Congruent", "Incongruent", "AudioOnly"]

    for participant_id in participants:
        for condition_name in conditions:
            rows = [
                row
                for row in trial_rows
                if row["analysis_participant_id"] == participant_id
                and row["condition"] == condition_name
                and not row["is_practice"]
            ]
            retained_rows = [row for row in rows if row.get(retention_key, False)]
            
            first_angular_errors = [row["first_angular_error_deg"] for row in retained_rows if row["first_angular_error_deg"] is not None]
            final_angular_errors = [row["final_angular_error_deg"] for row in retained_rows if row["final_angular_error_deg"] is not None]
            first_rts = [row["first_response_time_ms"] for row in retained_rows if row["first_response_time_ms"] is not None]
            attempt_counts = [row["attempt_count"] for row in retained_rows if row["attempt_count"] is not None]
            first_fbcs = [row["first_is_fbc"] for row in retained_rows if row["first_is_fbc"] is not None]
            first_vbis = [row["first_vbi"] for row in retained_rows if row["first_vbi"] is not None]
            first_dissociations = [
                row["first_head_hand_dissociation_deg"]
                for row in retained_rows
                if row["first_head_hand_dissociation_deg"] is not None
            ]
            first_hits = [row["hit_on_first_attempt"] for row in retained_rows]
            trial_successes = [row["trial_success"] for row in retained_rows]

            summary_rows.append(
                {
                    "analysis_participant_id": participant_id,
                    "condition": condition_name,
                    "condition_display": condition_display(condition_name),
                    "main_trials_after_practice": len(rows),
                    "pre_participant_exclusion_retained_trials": len(retained_rows),
                    "final_retained_trials": len(retained_rows),
                    "participant_excluded": False,
                    "mean_attempt_count": statistics.mean(attempt_counts) if attempt_counts else None,
                    "first_hit_rate": safe_divide(sum(1 for hit in first_hits if hit), len(first_hits)) if first_hits else None,
                    "success_rate": safe_divide(sum(1 for success in trial_successes if success), len(trial_successes)) if trial_successes else None,
                    "median_first_angular_error_deg": statistics.median(first_angular_errors) if first_angular_errors else None,
                    "median_final_angular_error_deg": statistics.median(final_angular_errors) if final_angular_errors else None,
                    "median_first_response_time_ms": statistics.median(first_rts) if first_rts else None,
                    "first_fbc_count": sum(1 for value in first_fbcs if value),
                    "first_fbc_valid_trials": len(first_fbcs),
                    "first_fbc_rate": safe_divide(sum(1 for value in first_fbcs if value), len(first_fbcs)) if first_fbcs else None,
                    "median_first_vbi": statistics.median(first_vbis) if first_vbis else None,
                    "median_first_head_hand_dissociation_deg": statistics.median(first_dissociations) if first_dissociations else None,
                }
            )

    return summary_rows


def _participant_condition_values(summary_rows: list[dict[str, Any]], value_key: str) -> dict[str, dict[str, float]]:
    values_by_condition: dict[str, dict[str, float]] = defaultdict(dict)
    for row in summary_rows:
        value = row.get(value_key)
        if value is None:
            continue
        values_by_condition[row["condition"]][row["analysis_participant_id"]] = float(value)
    return values_by_condition


def _paired_condition_frame(summary_rows: list[dict[str, Any]], value_key: str) -> list[dict[str, Any]]:
    values_by_condition = _participant_condition_values(summary_rows, value_key)
    participant_ids = sorted(
        set(values_by_condition.get("Congruent", {}).keys())
        & set(values_by_condition.get("Incongruent", {}).keys())
        & set(values_by_condition.get("AudioOnly", {}).keys())
    )
    rows: list[dict[str, Any]] = []
    for participant_id in participant_ids:
        row = {"analysis_participant_id": participant_id}
        for condition in CONDITION_ORDER:
            condition_values = values_by_condition.get(condition, {})
            if participant_id in condition_values:
                row[condition] = condition_values[participant_id]
        if len(row) == len(CONDITION_ORDER) + 1:
            rows.append(row)
    return rows


def _paired_differences(rows: list[dict[str, Any]], a: str, b: str) -> list[float]:
    return [row[a] - row[b] for row in rows]


def _mean_and_ci(values: list[float], confidence: float = 0.95) -> tuple[float | None, float | None, float | None, float | None, float | None]:
    n = len(values)
    if n == 0:
        return None, None, None, None, None
    mean_value = statistics.mean(values)
    if n == 1:
        return mean_value, 0.0, 0.0, mean_value, mean_value
    sd_value = statistics.stdev(values)
    se_value = sd_value / math.sqrt(n)
    df = n - 1
    t_stat = mean_value / se_value if se_value else None
    crit = stats.t.ppf((1.0 + confidence) / 2.0, df)
    ci_low = mean_value - crit * se_value
    ci_high = mean_value + crit * se_value
    return mean_value, se_value, t_stat, ci_low, ci_high


def _cohens_dz(differences: list[float]) -> float | None:
    if len(differences) < 2:
        return None
    sd_value = statistics.stdev(differences)
    if sd_value == 0.0:
        return None
    return statistics.mean(differences) / sd_value


def _partial_eta_squared(f_value: float | None, df_num: float | None, df_den: float | None) -> float | None:
    if f_value is None or df_num is None or df_den is None:
        return None
    denominator = (f_value * df_num) + df_den
    if denominator == 0.0:
        return None
    return (f_value * df_num) / denominator


def _bootstrap_ci(values: list[float], stat_fn, iterations: int = 5000, seed: int = 42) -> tuple[float | None, float | None]:
    if not values:
        return None, None
    if len(values) == 1:
        single = stat_fn(values)
        return single, single
    rng = np.random.default_rng(seed)
    estimates: list[float] = []
    array = np.asarray(values, dtype=float)
    for _ in range(iterations):
        sample = rng.choice(array, size=len(array), replace=True)
        estimate = stat_fn(sample.tolist())
        if estimate is not None and math.isfinite(float(estimate)):
            estimates.append(float(estimate))
    if not estimates:
        return None, None
    return float(np.percentile(estimates, 2.5)), float(np.percentile(estimates, 97.5))


def _hodges_lehmann(values: list[float]) -> float | None:
    if not values:
        return None
    walsh_averages = [(values[i] + values[j]) / 2.0 for i in range(len(values)) for j in range(i, len(values))]
    return float(statistics.median(walsh_averages))


def _rank_biserial_from_differences(differences: list[float]) -> float | None:
    nonzero = [value for value in differences if value != 0.0]
    if not nonzero:
        return None
    ranks = stats.rankdata([abs(value) for value in nonzero])
    rank_sum_positive = sum(rank for rank, value in zip(ranks, nonzero) if value > 0)
    rank_sum_negative = sum(rank for rank, value in zip(ranks, nonzero) if value < 0)
    total_rank_sum = len(nonzero) * (len(nonzero) + 1) / 2.0
    if total_rank_sum == 0.0:
        return None
    return float((rank_sum_positive - rank_sum_negative) / total_rank_sum)


def _format_p_value(p_value: float | None) -> str:
    if p_value is None:
        return "N/A"
    if p_value < 0.001:
        return "<0.001"
    return f"{p_value:.3f}"


def _result_row(**kwargs: Any) -> dict[str, Any]:
    base = {
        "family": "",
        "outcome": "",
        "test_name": "",
        "contrast": "",
        "n": None,
        "statistic_name": "",
        "statistic": None,
        "df_num": None,
        "df_den": None,
        "p_value": None,
        "p_value_adjusted": None,
        "estimate_name": "",
        "estimate": None,
        "ci_low": None,
        "ci_high": None,
        "effect_size_name": "",
        "effect_size": None,
        "interpretation": "",
        "notes": "",
    }
    base.update(kwargs)
    return base


def _paired_ttest_result(
    family: str,
    outcome: str,
    contrast: str,
    paired_values: list[dict[str, Any]],
    left: str,
    right: str,
) -> dict[str, Any]:
    differences = _paired_differences(paired_values, left, right)
    mean_diff, se_diff, t_value, ci_low, ci_high = _mean_and_ci(differences)
    p_value = None
    if len(differences) > 1 and t_value is not None:
        p_value = float(2.0 * stats.t.sf(abs(t_value), df=len(differences) - 1))
    return _result_row(
        family=family,
        outcome=outcome,
        test_name="Paired t-test",
        contrast=contrast,
        n=len(differences),
        statistic_name="t",
        statistic=t_value,
        df_num=len(differences) - 1 if len(differences) > 1 else None,
        p_value=p_value,
        estimate_name="mean_difference",
        estimate=mean_diff,
        ci_low=ci_low,
        ci_high=ci_high,
        effect_size_name="cohen_dz",
        effect_size=_cohens_dz(differences),
        interpretation="significant" if p_value is not None and p_value < 0.05 else "not significant",
        notes=f"{left} minus {right}; participant-level medians",
    )


def _rm_anova_result(
    family: str,
    outcome: str,
    data_rows: list[dict[str, Any]],
    value_column: str,
) -> dict[str, Any]:
    if not data_rows:
        return _result_row(family=family, outcome=outcome, test_name="Repeated-measures ANOVA", notes="No data")
    frame = []
    for row in data_rows:
        for condition in CONDITION_ORDER:
            value = row.get(condition)
            if value is None:
                continue
            frame.append({"participant": row["analysis_participant_id"], "condition": condition, "value": value})
    if not frame:
        return _result_row(family=family, outcome=outcome, test_name="Repeated-measures ANOVA", notes="No balanced data")
    try:
        anova = AnovaRM(
            data=pd.DataFrame(frame),
            depvar="value",
            subject="participant",
            within=["condition"],
        ).fit()
        table = anova.anova_table
        f_value = float(table.iloc[0]["F Value"])
        df_num = float(table.iloc[0]["Num DF"])
        df_den = float(table.iloc[0]["Den DF"])
        p_value = float(table.iloc[0]["Pr > F"])
        effect_size = _partial_eta_squared(f_value, df_num, df_den)
        return _result_row(
            family=family,
            outcome=outcome,
            test_name="Repeated-measures ANOVA",
            contrast="Congruent vs Incongruent vs AudioOnly",
            n=len({row["analysis_participant_id"] for row in data_rows}),
            statistic_name="F",
            statistic=f_value,
            df_num=df_num,
            df_den=df_den,
            p_value=p_value,
            estimate_name="partial_eta_squared",
            estimate=effect_size,
            effect_size_name="partial_eta_squared",
            effect_size=effect_size,
            interpretation="significant" if p_value < 0.05 else "not significant",
            notes=f"Participant-level medians from {value_column}",
        )
    except Exception as exc:
        return _result_row(family=family, outcome=outcome, test_name="Repeated-measures ANOVA", notes=f"Failed: {exc}")


def _wilcoxon_result(
    family: str,
    outcome: str,
    contrast: str,
    values: list[float],
    mu: float = 0.0,
    alternative: str = "two-sided",
) -> dict[str, Any]:
    if not values:
        return _result_row(family=family, outcome=outcome, test_name="Wilcoxon signed-rank test", contrast=contrast, notes="No data")
    differences = [value - mu for value in values]
    filtered = [value for value in differences if value != 0.0]
    if not filtered:
        return _result_row(family=family, outcome=outcome, test_name="Wilcoxon signed-rank test", contrast=contrast, notes="All differences were zero")
    wilcoxon = stats.wilcoxon(filtered, zero_method="wilcox", alternative=alternative, method="auto")
    estimate = _hodges_lehmann(filtered)
    ci_low, ci_high = _bootstrap_ci(filtered, _hodges_lehmann)
    effect_size = _rank_biserial_from_differences(filtered)
    return _result_row(
        family=family,
        outcome=outcome,
        test_name="Wilcoxon signed-rank test",
        contrast=contrast,
        n=len(filtered),
        statistic_name="W",
        statistic=float(wilcoxon.statistic),
        p_value=float(wilcoxon.pvalue),
        estimate_name="hodges_lehmann",
        estimate=estimate,
        ci_low=ci_low,
        ci_high=ci_high,
        effect_size_name="rank_biserial_r",
        effect_size=effect_size,
        interpretation="significant" if wilcoxon.pvalue < 0.05 else "not significant",
        notes=f"Alternative={alternative}",
    )


def _fbc_descriptive_table(summary_rows: list[dict[str, Any]]) -> list[dict[str, Any]]:
    rows: list[dict[str, Any]] = []
    for condition in CONDITION_ORDER:
        condition_rows = [row for row in summary_rows if row["condition"] == condition]
        valid_trials = sum(int(row.get("first_fbc_valid_trials") or 0) for row in condition_rows)
        fbc_count = sum(int(row.get("first_fbc_count") or 0) for row in condition_rows)
        rate = safe_divide(fbc_count, valid_trials)
        ci_low = ci_high = None
        if valid_trials > 0:
            ci = stats.binomtest(fbc_count, valid_trials).proportion_ci(confidence_level=0.95, method="exact")
            ci_low, ci_high = float(ci.low), float(ci.high)
        rows.append(
            {
                "condition": condition,
                "condition_display": condition_display(condition),
                "fbc_count": fbc_count,
                "valid_trials": valid_trials,
                "fbc_rate": rate,
                "ci_low": ci_low,
                "ci_high": ci_high,
            }
        )
    return rows


def _fbc_binary_subject_table(summary_rows: list[dict[str, Any]]) -> list[dict[str, Any]]:
    participant_conditions: dict[str, dict[str, int]] = defaultdict(dict)
    for row in summary_rows:
        participant_conditions[row["analysis_participant_id"]][row["condition"]] = int(row.get("first_fbc_count") or 0)

    rows: list[dict[str, Any]] = []
    for participant_id, condition_counts in participant_conditions.items():
        row = {"analysis_participant_id": participant_id}
        for condition in CONDITION_ORDER:
            row[condition] = 1 if condition_counts.get(condition, 0) > 0 else 0
        rows.append(row)
    return rows


def _mcnemar_result(
    family: str,
    outcome: str,
    contrast: str,
    subject_rows: list[dict[str, Any]],
    left: str,
    right: str,
) -> dict[str, Any]:
    left_values = [row[left] for row in subject_rows]
    right_values = [row[right] for row in subject_rows]
    table = np.zeros((2, 2), dtype=int)
    for left_value, right_value in zip(left_values, right_values, strict=True):
        table[left_value, right_value] += 1
    result = mcnemar(table, exact=True, correction=False)
    discordant_left = int(table[1, 0])
    discordant_right = int(table[0, 1])
    estimate = safe_divide(discordant_left - discordant_right, len(subject_rows))
    ci_low, ci_high = _bootstrap_ci([float(left_value - right_value) for left_value, right_value in zip(left_values, right_values, strict=True)], statistics.mean)
    odds_ratio = safe_divide(discordant_left + 0.5, discordant_right + 0.5)
    return _result_row(
        family=family,
        outcome=outcome,
        test_name="Exact McNemar test",
        contrast=contrast,
        n=len(subject_rows),
        statistic_name="discordant_pairs",
        statistic=discordant_left + discordant_right,
        p_value=float(result.pvalue),
        estimate_name="paired_risk_difference",
        estimate=estimate,
        ci_low=ci_low,
        ci_high=ci_high,
        effect_size_name="odds_ratio",
        effect_size=odds_ratio,
        interpretation="significant" if result.pvalue < 0.05 else "not significant",
        notes=f"Discordant pairs left/right = {discordant_left}/{discordant_right}",
    )


def build_inferential_results(summary_rows: list[dict[str, Any]]) -> list[dict[str, Any]]:
    results: list[dict[str, Any]] = []

    angular_rows = _paired_condition_frame(summary_rows, "median_first_angular_error_deg")
    rt_rows = _paired_condition_frame(summary_rows, "median_first_response_time_ms")
    vbi_values = [float(row["median_first_vbi"]) for row in summary_rows if row["condition"] == "Incongruent" and row.get("median_first_vbi") is not None]
    hhd_rows = _paired_condition_frame(summary_rows, "median_first_head_hand_dissociation_deg")

    results.append(_rm_anova_result("Angular error", "First-attempt angular error", angular_rows, "median_first_angular_error_deg"))
    angular_pairs = [
        ("Incongruent", "Congruent"),
        ("Incongruent", "AudioOnly"),
        ("AudioOnly", "Congruent"),
    ]
    angular_pairwise = [
        _paired_ttest_result("Angular error", "First-attempt angular error", f"{condition_display(left)} - {condition_display(right)}", angular_rows, left, right)
        for left, right in angular_pairs
    ]
    for row, adjusted_p in zip(angular_pairwise, [min(1.0, (row["p_value"] or 1.0) * len(angular_pairs)) for row in angular_pairwise], strict=True):
        row["p_value_adjusted"] = adjusted_p
        results.append(row)

    results.append(_rm_anova_result("Response time", "First-attempt response time", rt_rows, "median_first_response_time_ms"))
    rt_pairwise = [
        _paired_ttest_result("Response time", "First-attempt response time", f"{condition_display(left)} - {condition_display(right)}", rt_rows, left, right)
        for left, right in angular_pairs
    ]
    for row, adjusted_p in zip(rt_pairwise, [min(1.0, (row["p_value"] or 1.0) * len(angular_pairs)) for row in rt_pairwise], strict=True):
        row["p_value_adjusted"] = adjusted_p
        results.append(row)

    results.append(_wilcoxon_result("Visual bias", "Visual Bias Index", "Incongruent vs zero", vbi_values, mu=0.0, alternative="two-sided"))
    hhd_differences = [row["Incongruent"] - row["Congruent"] for row in hhd_rows if "Incongruent" in row and "Congruent" in row]
    hhd_result = _wilcoxon_result("Head-hand dissociation", "Head-Hand Dissociation", "Incongruent - Congruent", hhd_differences, mu=0.0, alternative="two-sided")
    hhd_result["notes"] = "Participant-level median dissociation difference"
    results.append(hhd_result)

    fbc_descriptives = _fbc_descriptive_table(summary_rows)
    for row in fbc_descriptives:
        results.append(
            _result_row(
                family="Front-back confusion",
                outcome="Front-back confusion rate",
                test_name="Binomial proportion CI",
                contrast=condition_display(row["condition"]),
                n=row["valid_trials"],
                statistic_name="count",
                statistic=row["fbc_count"],
                estimate_name="rate",
                estimate=row["fbc_rate"],
                ci_low=row["ci_low"],
                ci_high=row["ci_high"],
                notes="Condition-level pooled count and exact binomial CI",
            )
        )

    fbc_subject_rows = _fbc_binary_subject_table(summary_rows)
    q_data = np.asarray([[row[condition] for condition in CONDITION_ORDER] for row in fbc_subject_rows], dtype=int)
    if len(fbc_subject_rows) > 0:
        q_result = cochrans_q(q_data)
        q_statistic = float(q_result.statistic)
        q_p_value = float(q_result.pvalue)
        q_df = len(CONDITION_ORDER) - 1
    else:
        q_statistic = None
        q_p_value = None
        q_df = None
    results.append(
        _result_row(
            family="Front-back confusion",
            outcome="Any FBC per participant",
            test_name="Cochran's Q test",
            contrast="Congruent vs Incongruent vs AudioOnly",
            n=len(fbc_subject_rows),
            statistic_name="Q",
            statistic=q_statistic,
            df_num=q_df,
            p_value=q_p_value,
                effect_size_name="kendalls_w",
                effect_size=safe_divide(q_statistic, len(fbc_subject_rows) * (len(CONDITION_ORDER) - 1)) if q_statistic is not None and len(fbc_subject_rows) > 0 else None,
            interpretation="significant" if q_p_value is not None and q_p_value < 0.05 else "not significant",
            notes="Participant-level binary incidence of any FBC in a condition",
        )
    )
    fbc_pairs = [
        ("Incongruent", "Congruent"),
        ("Incongruent", "AudioOnly"),
        ("AudioOnly", "Congruent"),
    ]
    for left, right in fbc_pairs:
        results.append(
            _mcnemar_result(
                "Front-back confusion",
                "Any FBC per participant",
                f"{condition_display(left)} vs {condition_display(right)}",
                fbc_subject_rows,
                left,
                right,
            )
        )

    incongruent_rows = [row for row in summary_rows if row["condition"] == "Incongruent" and row.get("median_first_vbi") is not None and row.get("median_first_response_time_ms") is not None]
    rt_vbi_values = [
        {
            "analysis_participant_id": row["analysis_participant_id"],
            "rt": float(row["median_first_response_time_ms"]),
            "vbi": float(row["median_first_vbi"]),
        }
        for row in incongruent_rows
    ]
    if len(rt_vbi_values) >= 3:
        rt_values = [row["rt"] for row in rt_vbi_values]
        vbi_values_for_regression = [row["vbi"] for row in rt_vbi_values]
        slope, intercept, r_value, p_value, stderr = stats.linregress(rt_values, vbi_values_for_regression)
        df = len(rt_vbi_values) - 2
        t_value = slope / stderr if stderr else None
        ci_low = ci_high = None
        if stderr is not None and df > 0:
            crit = stats.t.ppf(0.975, df)
            ci_low = slope - crit * stderr
            ci_high = slope + crit * stderr
        results.append(
            _result_row(
                family="RT to VBI",
                outcome="VBI predicted by response time",
                test_name="Ordinary least squares regression",
                contrast="Incongruent participant medians",
                n=len(rt_vbi_values),
                statistic_name="t",
                statistic=t_value,
                df_num=df,
                p_value=float(p_value),
                estimate_name="slope",
                estimate=float(slope),
                ci_low=ci_low,
                ci_high=ci_high,
                effect_size_name="r_squared",
                effect_size=float(r_value**2),
                interpretation="significant" if p_value < 0.05 else "not significant",
                notes="Participant-level median RT predicting participant-level median VBI",
            )
        )

    return results


def _numeric_values(rows: list[dict[str, Any]], key: str) -> list[float]:
    values: list[float] = []
    for row in rows:
        value = row.get(key)
        if value is None:
            continue
        try:
            numeric_value = float(value)
        except (TypeError, ValueError):
            continue
        if math.isfinite(numeric_value):
            values.append(numeric_value)
    return values


def _count_rows(rows: list[dict[str, Any]], key: str) -> int:
    return sum(1 for row in rows if bool(row.get(key)))


def _summarize_numeric(values: list[float]) -> dict[str, float | int | None]:
    if not values:
        return {
            "count": 0,
            "mean": None,
            "median": None,
            "min": None,
            "max": None,
            "sd": None,
        }
    if len(values) == 1:
        return {
            "count": 1,
            "mean": values[0],
            "median": values[0],
            "min": values[0],
            "max": values[0],
            "sd": 0.0,
        }
    return {
        "count": len(values),
        "mean": statistics.mean(values),
        "median": statistics.median(values),
        "min": min(values),
        "max": max(values),
        "sd": statistics.stdev(values),
    }


def _fmt_stat(value: float | int | None, precision: int = 2) -> str:
    if value is None:
        return "N/A"
    if isinstance(value, int):
        return str(value)
    return f"{value:.{precision}f}"


def build_attempt_change_rows(summary_rows: list[dict[str, Any]]) -> list[dict[str, Any]]:
    rows: list[dict[str, Any]] = []
    for condition in CONDITION_ORDER:
        condition_rows = [row for row in summary_rows if row["condition"] == condition]
        paired_rows: list[dict[str, Any]] = []
        first_error_values: list[float] = []
        final_error_values: list[float] = []
        first_hit_rates: list[float] = []
        final_success_rates: list[float] = []

        for row in condition_rows:
            first_error = row.get("median_first_angular_error_deg")
            final_error = row.get("median_final_angular_error_deg")
            if first_error is not None and final_error is not None:
                first_error_value = float(first_error)
                final_error_value = float(final_error)
                paired_rows.append(
                    {
                        "analysis_participant_id": row["analysis_participant_id"],
                        "First": first_error_value,
                        "Final": final_error_value,
                    }
                )
                first_error_values.append(first_error_value)
                final_error_values.append(final_error_value)

            first_hit_rate = row.get("first_hit_rate")
            if first_hit_rate is not None:
                first_hit_rates.append(float(first_hit_rate))

            success_rate = row.get("success_rate")
            if success_rate is not None:
                final_success_rates.append(float(success_rate))

        paired_result = _paired_ttest_result(
            "Attempt change",
            "First vs final angular error",
            f"{condition_display(condition)}: First - Final",
            paired_rows,
            "First",
            "Final",
        )
        rows.append(
            {
                "condition": condition,
                "condition_display": condition_display(condition),
                "n": len(paired_rows),
                "median_first_hit_rate": statistics.median(first_hit_rates) if first_hit_rates else None,
                "median_final_success_rate": statistics.median(final_success_rates) if final_success_rates else None,
                "median_first_angular_error_deg": statistics.median(first_error_values) if first_error_values else None,
                "median_final_angular_error_deg": statistics.median(final_error_values) if final_error_values else None,
                "mean_angular_improvement_deg": paired_result.get("estimate"),
                "ci_low": paired_result.get("ci_low"),
                "ci_high": paired_result.get("ci_high"),
                "p_value": paired_result.get("p_value"),
                "effect_size": paired_result.get("effect_size"),
            }
        )
    return rows


def build_detailed_report(
    trial_rows: list[dict[str, Any]],
    main_trial_rows: list[dict[str, Any]],
    retention_rows: list[dict[str, Any]],
    summary_rows: list[dict[str, Any]],
    summary_rows_unfiltered: list[dict[str, Any]],
    inferential_results: list[dict[str, Any]],
) -> str:
    lines: list[str] = []
    conditions = ["Congruent", "Incongruent", "AudioOnly"]
    attempt_change_rows = build_attempt_change_rows(summary_rows)

    total_trials = len(trial_rows)
    practice_trials = _count_rows(trial_rows, "is_practice")
    missing_trials = _count_rows(main_trial_rows, "missing_data")
    rt_fast_trials = _count_rows(main_trial_rows, "rt_too_fast")
    rt_slow_trials = _count_rows(main_trial_rows, "rt_slow_outlier")
    rt_excluded_trials = _count_rows(main_trial_rows, "exclude_for_rt")
    alignment_excluded_trials = _count_rows(main_trial_rows, "exclude_for_alignment")
    retained_unfiltered_trials = _count_rows(main_trial_rows, "retain_for_unfiltered_analysis")
    retained_main_trials = _count_rows(main_trial_rows, "retain_for_main_analysis")

    lines.append("=" * 88)
    lines.append("DETAILED ANALYSIS REPORT")
    lines.append("=" * 88)
    lines.append("")
    lines.append("Methodology-aligned output generated from the processed VR localization trials.")
    lines.append("Extracts both FIRST attempt (instinct/visual capture) and FINAL attempt (auditory correction).")
    lines.append("")
    lines.append("DATA FLOW")
    lines.append("-" * 88)
    lines.append(f"Raw trials processed: {total_trials}")
    lines.append(f"Practice trials removed: {practice_trials}")
    lines.append(f"Main trials after practice removal: {len(main_trial_rows)}")
    lines.append(f"Trials with missing data: {missing_trials}")
    lines.append(f"Trials below RT floor ({RT_FLOOR_MS:.0f} ms): {rt_fast_trials}")
    lines.append(f"Trials flagged as slow outliers: {rt_slow_trials}")
    lines.append(f"Trials excluded by RT rules: {rt_excluded_trials}")
    lines.append(f"Incongruent trials excluded by head-decoy alignment rule: {alignment_excluded_trials}")
    lines.append(f"Retained trials for unfiltered analysis: {retained_unfiltered_trials}")
    lines.append(f"Retained trials for primary analysis: {retained_main_trials}")
    lines.append("")

    lines.append("CONDITION-LEVEL SUMMARY")
    lines.append("-" * 88)
    for condition_name in conditions:
        condition_rows = [row for row in main_trial_rows if row["condition"] == condition_name]
        retained_rows = [row for row in condition_rows if row["retain_for_main_analysis"]]
        
        first_angular_error_stats = _summarize_numeric(_numeric_values(retained_rows, "first_angular_error_deg"))
        final_angular_error_stats = _summarize_numeric(_numeric_values(retained_rows, "final_angular_error_deg"))
        first_rt_stats = _summarize_numeric(_numeric_values(retained_rows, "first_response_time_ms"))
        attempt_stats = _summarize_numeric(_numeric_values(retained_rows, "attempt_count"))
        first_vbi_stats = _summarize_numeric(_numeric_values(retained_rows, "first_vbi"))
        first_dissociation_stats = _summarize_numeric(_numeric_values(retained_rows, "first_head_hand_dissociation_deg"))
        
        first_fbc_count = sum(1 for row in retained_rows if row.get("first_is_fbc"))
        first_fbc_rate = safe_divide(first_fbc_count, len(retained_rows))
        
        success_count = sum(1 for row in retained_rows if row.get("trial_success"))
        success_rate = safe_divide(success_count, len(retained_rows))

        lines.append(f"{condition_display(condition_name)}:")
        lines.append(f"  Trials after practice removal: {len(condition_rows)}")
        lines.append(f"  Retained for main analysis: {len(retained_rows)}")
        if success_rate is not None:
            lines.append(f"  Success Rate: {success_count}/{len(retained_rows)} ({_fmt_stat(success_rate * 100, 1)}%)")
        lines.append(f"  Mean Attempt Count: {_fmt_stat(attempt_stats['mean'])}")
        lines.append(f"  Median First Angular Error (°): {_fmt_stat(first_angular_error_stats['median'])}")
        lines.append(f"  Median Final Angular Error (°): {_fmt_stat(final_angular_error_stats['median'])}")
        lines.append(f"  Median First RT (ms): {_fmt_stat(first_rt_stats['median'], 0)}")
        if first_fbc_rate is None:
            lines.append(f"  First FBC rate: {first_fbc_count}/{len(retained_rows)} (N/A)")
        else:
            lines.append(f"  First FBC rate: {first_fbc_count}/{len(retained_rows)} ({_fmt_stat(first_fbc_rate * 100, 1)}%)")
        lines.append(f"  Median First VBI: {_fmt_stat(first_vbi_stats['median'], 3)}")
        lines.append(f"  Median First head-hand dissociation (°): {_fmt_stat(first_dissociation_stats['median'])}")
        lines.append("")

    lines.append("FIRST VS FINAL ATTEMPT CHANGE")
    lines.append("-" * 88)
    transition_header = (
        f"{'Condition':<12} {'N':<4} {'1stHit%':<8} {'FinalSucc%':<11} "
        f"{'1stErr°':<9} {'FinErr°':<9} {'Imp°':<9} {'CI95%':<23} {'p':<8} {'ES':<6}"
    )
    lines.append(transition_header)
    lines.append("-" * len(transition_header))
    for row in attempt_change_rows:
        first_hit = f"{row['median_first_hit_rate'] * 100:.1f}%" if row.get("median_first_hit_rate") is not None else "N/A"
        final_success = f"{row['median_final_success_rate'] * 100:.1f}%" if row.get("median_final_success_rate") is not None else "N/A"
        ci_text = "N/A"
        if row.get("ci_low") is not None and row.get("ci_high") is not None:
            ci_text = f"[{_fmt_stat(row['ci_low'], 2)}, {_fmt_stat(row['ci_high'], 2)}]"
        lines.append(
            f"{row['condition_display']:<12} {row['n']:<4} {first_hit:<8} {final_success:<11} "
            f"{_fmt_stat(row['median_first_angular_error_deg']):<9} {_fmt_stat(row['median_final_angular_error_deg']):<9} "
            f"{_fmt_stat(row['mean_angular_improvement_deg']):<9} {ci_text:<23} {_format_p_value(row.get('p_value')):<8} {_fmt_stat(row.get('effect_size'), 3):<6}"
        )
    lines.append("")
    lines.append("Positive Imp° values indicate lower angular error on the final attempt than on the first attempt.")
    lines.append("p-values and effect sizes are from within-condition paired t-tests on participant-level median angular error (First - Final).")
    lines.append("")

    lines.append("INFERENTIAL RESULTS")
    lines.append("-" * 88)
    grouped_results: dict[str, list[dict[str, Any]]] = defaultdict(list)
    for row in inferential_results:
        grouped_results[row.get("family", "Uncategorized")].append(row)

    family_order = ["Angular error", "Response time", "Visual bias", "Head-hand dissociation", "Front-back confusion", "RT to VBI"]
    for family in family_order:
        family_rows = grouped_results.get(family, [])
        if not family_rows:
            continue
        lines.append(f"{family}:")
        for row in family_rows:
            estimate = row.get("estimate")
            effect_size = row.get("effect_size")
            ci_low = row.get("ci_low")
            ci_high = row.get("ci_high")
            statistic = row.get("statistic")
            stat_name = row.get("statistic_name") or "stat"
            df_num = row.get("df_num")
            df_den = row.get("df_den")
            p_value = row.get("p_value")
            p_adjusted = row.get("p_value_adjusted")
            parts = [f"  - {row.get('outcome', '')} | {row.get('test_name', '')} | {row.get('contrast', '')}"]
            metric_parts = [f"{stat_name}={_fmt_stat(statistic, 3)}"]
            if df_num is not None and df_den is not None:
                metric_parts.append(f"df={_fmt_stat(df_num, 0)}, {_fmt_stat(df_den, 0)}")
            elif df_num is not None:
                metric_parts.append(f"df={_fmt_stat(df_num, 0)}")
            metric_parts.append(f"p={_format_p_value(p_value)}")
            if p_adjusted is not None:
                metric_parts.append(f"p_adj={_format_p_value(p_adjusted)}")
            if estimate is not None:
                metric_parts.append(f"est={_fmt_stat(estimate, 3)}")
            if ci_low is not None and ci_high is not None:
                metric_parts.append(f"CI95%=[{_fmt_stat(ci_low, 3)}, {_fmt_stat(ci_high, 3)}]")
            if effect_size is not None:
                metric_parts.append(f"ES={_fmt_stat(effect_size, 3)}")
            lines.append(parts[0])
            lines.append("    " + " | ".join(metric_parts))
            if row.get("notes"):
                lines.append(f"    note: {row['notes']}")
        lines.append("")

    lines.append("PARTICIPANT RETENTION")
    lines.append("-" * 88)
    for row in retention_rows:
        retained_ratio = row.get("retained_ratio")
        ratio_text = f" ({retained_ratio:.2f})" if retained_ratio is not None else ""
        lines.append(
            f"{row['analysis_participant_id']} | {condition_display(row['condition']):<11} | retained {row['retained_trials']:>2}/{row['expected_trials']}{ratio_text}"
        )
    lines.append("")

    lines.append("PARTICIPANT SUMMARY")
    lines.append("-" * 88)
    header = (
        f"{'ID':<6} {'Condition':<12} {'Trials':<6} {'Att#':<6} {'Succ%':<7} "
        f"{'1stHit%':<8} {'1stErr°':<9} {'FinErr°':<9} {'1stRT':<7} {'1stFBC%':<8} {'1stVBI':<8}"
    )
    lines.append(header)
    lines.append("-" * len(header))
    for row in summary_rows:
        pid = row["analysis_participant_id"]
        cond = row.get("condition_display", condition_display(row["condition"]))
        n = row["final_retained_trials"]
        att = _fmt_stat(row["mean_attempt_count"], 2) if row["mean_attempt_count"] is not None else "N/A"
        succ = f"{row['success_rate'] * 100:.1f}%" if row.get("success_rate") is not None else "N/A"
        hit1 = f"{row['first_hit_rate'] * 100:.1f}%" if row.get("first_hit_rate") is not None else "N/A"
        err1 = _fmt_stat(row["median_first_angular_error_deg"]) if row.get("median_first_angular_error_deg") is not None else "N/A"
        errF = _fmt_stat(row["median_final_angular_error_deg"]) if row.get("median_final_angular_error_deg") is not None else "N/A"
        rt1 = _fmt_stat(row["median_first_response_time_ms"], 0) if row.get("median_first_response_time_ms") is not None else "N/A"
        fbc1 = f"{row['first_fbc_rate'] * 100:.1f}%" if row.get("first_fbc_rate") is not None else "N/A"
        vbi1 = _fmt_stat(row["median_first_vbi"], 3) if row.get("median_first_vbi") is not None else "N/A"
        lines.append(f"{pid:<6} {cond:<12} {n:<6} {att:<6} {succ:<7} {hit1:<8} {err1:<9} {errF:<9} {rt1:<7} {fbc1:<8} {vbi1:<8}")
    lines.append("")

    lines.append("UNFILTERED SUMMARY CHECK")
    lines.append("-" * 88)
    for row in summary_rows_unfiltered:
        lines.append(
            f"{row['analysis_participant_id']} | {row['condition']:<11} | unfiltered retained {row['final_retained_trials']:>2}"
        )
    lines.append("")

    lines.append("NOTES")
    lines.append("-" * 88)
    lines.append("- Output contains both FIRST and FINAL attempts for complex multi-stage behavioral analysis.")
    lines.append("- Angular error uses the great-circle distance between the hand response and the target direction.")
    lines.append(f"- RT exclusions follow the floor of {RT_FLOOR_MS:.0f} ms and a participant-condition median + 3*MAD rule (applied to First Attempt).")
    lines.append("- The 30-degree head-decoy distance filter has been removed to accurately capture all conflict responses.")
    lines.append("- FBC is coded only when angular error exceeds 90 degrees, the response lies in the opposite hemisphere, and the mirrored-target distance is within the mirror tolerance.")
    lines.append("")
    lines.append(f"Retained rows written to lmm_trial_data.csv (analysis-ready trial-level export): {retained_main_trials}")
    lines.append(f"Retained rows written to lmm_trial_data_unfiltered.csv (analysis-ready trial-level export): {retained_unfiltered_trials}")
    lines.append("=" * 88)

    return "\n".join(lines)


def build_latex_participant_table(summary_rows: list[dict[str, Any]]) -> str:
    participants = sorted({row["analysis_participant_id"] for row in summary_rows})
    
    lines = []
    lines.append("\\begin{table*}[t]")
    lines.append("\\centering")
    lines.append("\\caption{Participant-Level Descriptive Statistics across Conditions}")
    lines.append("\\label{tab:raw_data}")
    lines.append("\\footnotesize")
    lines.append("\\begin{tabular}{llccccccccc}")
    lines.append("\\toprule")
    lines.append("\\textbf{ID} & \\textbf{Condition} & \\textbf{Trials} & \\textbf{Att\\#} & \\textbf{Succ\\,\\%} & \\textbf{1stHit\\,\\%} & \\textbf{1stErr ($^\\circ$)} & \\textbf{FinErr ($^\\circ$)} & \\textbf{1stRT (ms)} & \\textbf{1stFBC\\,\\%} & \\textbf{1stVBI} \\\\")
    lines.append("\\midrule")
    
    for i, pid in enumerate(participants):
        for cond in CONDITION_ORDER:
            row = next((r for r in summary_rows if r["analysis_participant_id"] == pid and r["condition"] == cond), None)
            if not row:
                continue
            
            cond_disp = row.get("condition_display", condition_display(cond))
            n_trials = str(row.get("final_retained_trials", "---"))
            
            def fmt_stat(val, precision=2):
                return f"{float(val):.{precision}f}" if val is not None else "---"
                
            att = fmt_stat(row.get("mean_attempt_count"), 2)
            succ = f"{row['success_rate'] * 100:.1f}" if row.get("success_rate") is not None else "---"
            hit1 = f"{row['first_hit_rate'] * 100:.1f}" if row.get("first_hit_rate") is not None else "---"
            err1 = fmt_stat(row.get("median_first_angular_error_deg"), 2)
            errF = fmt_stat(row.get("median_final_angular_error_deg"), 2)
            rt1 = fmt_stat(row.get("median_first_response_time_ms"), 0)
            fbc1 = f"{row['first_fbc_rate'] * 100:.1f}" if row.get("first_fbc_rate") is not None else "---"
            vbi1 = fmt_stat(row.get("median_first_vbi"), 3)
            
            # Print ID only on the first row for this participant block
            id_disp = str(pid) if cond == CONDITION_ORDER[0] else ""
            
            lines.append(f"{id_disp} & {cond_disp} & {n_trials} & {att} & {succ} & {hit1} & {err1} & {errF} & {rt1} & {fbc1} & {vbi1} \\\\")
            
    lines.append("\\bottomrule")
    lines.append("\\end{tabular}")
    lines.append("\\vspace{1ex}")
    lines.append("\\par\\parbox{\\textwidth}{\\small Note: Data shown are post-filtering (excluding practice trials, fast misclicks and outliers). Trials = Retained Trials; Att\\# = Mean Attempt Count; Succ\\,\\% = Success Rate; 1stHit\\,\\% = First Attempt Hit Rate; 1stErr / FinErr = Median First / Final Angular Error; 1stRT = Median First Response Time; 1stFBC\\,\\% = First Attempt Front-Back Confusion Rate; 1stVBI = Median Visual Bias Index.}")
    lines.append("\\end{table*}")
    
    return "\n".join(lines)


def write_csv(path: Path, rows: list[dict[str, Any]], fieldnames: list[str] | None = None) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    if fieldnames is None:
        if not rows:
            raise ValueError(f"No rows available for {path}")
        fieldnames = list(rows[0].keys())
    with path.open("w", newline="", encoding="utf-8") as handle:
        writer = csv.DictWriter(handle, fieldnames=fieldnames)
        writer.writeheader()
        for row in rows:
            writer.writerow({key: format_value(value) for key, value in row.items()})


def main() -> None:
    args = parse_args()
    input_root = Path(args.input_root)
    output_dir = Path(args.output_dir)
    sessions = find_session_files(input_root)

    trial_rows: list[dict[str, Any]] = []
    for session in sessions:
        with session.jsonl_path.open("r", encoding="utf-8-sig") as handle:
            for line in handle:
                if not line.strip():
                    continue
                raw_trial = json.loads(line)
                trial_rows.append(build_trial_record(session, raw_trial))

    apply_rt_rules(trial_rows)
    apply_alignment_rule(trial_rows)
    retention_rows = apply_retention_rule(trial_rows)
    summary_rows = build_condition_summary(trial_rows, "retain_for_main_analysis")
    summary_rows_unfiltered = build_condition_summary(trial_rows, "retain_for_unfiltered_analysis")
    inferential_results = build_inferential_results(summary_rows)

    main_trial_rows = [row for row in trial_rows if not row["is_practice"]]
    def _to_analysis_trial_dict(r: dict[str, Any]) -> dict[str, Any]:
        return {
            "analysis_participant_id": r["analysis_participant_id"],
            "session_id": r["session_id"],
            "trial_order_idx": r["trial_order_idx"],
            "condition": r["condition"],
            "attempt_count": r["attempt_count"],
            "trial_success": int(r["trial_success"]),
            "hit_on_first_attempt": int(r["hit_on_first_attempt"]),
            
            "first_angular_error_deg": r["first_angular_error_deg"],
            "first_response_time_ms": r["first_response_time_ms"],
            "first_is_fbc": int(bool(r["first_is_fbc"])),
            "first_vbi": r["first_vbi"],
            "first_head_hand_dissociation_deg": r["first_head_hand_dissociation_deg"],
            
            "final_angular_error_deg": r["final_angular_error_deg"],
            "final_response_time_ms": r["final_response_time_ms"],
            "final_is_fbc": int(bool(r["final_is_fbc"])),
            "final_vbi": r["final_vbi"],
            "final_head_hand_dissociation_deg": r["final_head_hand_dissociation_deg"],
            
            "target_azimuth_deg": r["target_azimuth_deg"],
            "decoy_azimuth_deg": r["decoy_azimuth_deg"],
        }

    analysis_rows = [_to_analysis_trial_dict(row) for row in main_trial_rows if row["retain_for_main_analysis"]]
    analysis_rows_unfiltered = [_to_analysis_trial_dict(row) for row in main_trial_rows if row.get("retain_for_unfiltered_analysis", False)]

    write_csv(output_dir / "trial_level_processed.csv", main_trial_rows)
    write_csv(output_dir / "participant_retention_summary.csv", retention_rows)
    write_csv(output_dir / "participant_condition_summary.csv", summary_rows)
    write_csv(output_dir / "participant_condition_summary_unfiltered.csv", summary_rows_unfiltered)

    inferential_fieldnames = [
        "family",
        "outcome",
        "test_name",
        "contrast",
        "n",
        "statistic_name",
        "statistic",
        "df_num",
        "df_den",
        "p_value",
        "p_value_adjusted",
        "estimate_name",
        "estimate",
        "ci_low",
        "ci_high",
        "effect_size_name",
        "effect_size",
        "interpretation",
        "notes",
    ]
    write_csv(output_dir / "inferential_results.csv", inferential_results, fieldnames=inferential_fieldnames)
    (output_dir / "inferential_results.json").write_text(json.dumps(inferential_results, indent=2), encoding="utf-8")

    analysis_trial_fieldnames = [
        "analysis_participant_id",
        "session_id",
        "trial_order_idx",
        "condition",
        "attempt_count",
        "trial_success",
        "hit_on_first_attempt",
        "first_angular_error_deg",
        "first_response_time_ms",
        "first_is_fbc",
        "first_vbi",
        "first_head_hand_dissociation_deg",
        "final_angular_error_deg",
        "final_response_time_ms",
        "final_is_fbc",
        "final_vbi",
        "final_head_hand_dissociation_deg",
        "target_azimuth_deg",
        "decoy_azimuth_deg",
    ]
    # Preserve the legacy filenames because the plotting script and existing outputs use them.
    write_csv(output_dir / "lmm_trial_data.csv", analysis_rows, fieldnames=analysis_trial_fieldnames)
    write_csv(output_dir / "lmm_trial_data_unfiltered.csv", analysis_rows_unfiltered, fieldnames=analysis_trial_fieldnames)

    report_text = build_detailed_report(
        trial_rows=trial_rows,
        main_trial_rows=main_trial_rows,
        retention_rows=retention_rows,
        summary_rows=summary_rows,
        summary_rows_unfiltered=summary_rows_unfiltered,
        inferential_results=inferential_results,
    )
    report_path = output_dir / "analysis_report.txt"
    report_path.write_text(report_text + "\n", encoding="utf-8")

    latex_table_text = build_latex_participant_table(summary_rows)
    latex_table_path = output_dir / "participant_raw_data_table.tex"
    latex_table_path.write_text(latex_table_text + "\n", encoding="utf-8")

    print(report_text)
    print(f"\nDetailed report written to: {report_path}")
    print(f"Outputs written to: {output_dir}")

    # ── Figure generation ──────────────────────────────────────────────────────
    if not args.no_plots:
        try:
            import sys as _sys
            _sys.path.insert(0, str(Path(__file__).parent))
            from plot_data import generate_all_figures
            generate_all_figures(trial_rows, analysis_rows, summary_rows, output_dir)
        except ImportError as _exc:
            print(f"\nPlotting skipped — could not import plot_data: {_exc}")
            print("Run:  pip install matplotlib numpy seaborn scipy plotly kaleido statsmodels")
        except Exception as _exc:
            import traceback
            traceback.print_exc()
            print(f"\nPlotting failed: {_exc}")
    else:
        print("\nFigure generation skipped (--no-plots).\n")


if __name__ == "__main__":
    main()