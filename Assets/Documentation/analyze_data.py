from __future__ import annotations

import argparse
import csv
import json
import math
import statistics
from dataclasses import dataclass
from datetime import datetime
from pathlib import Path
from typing import Any


PRACTICE_TRIALS = 5
RT_FLOOR_MS = 150.0
RT_MAD_MULTIPLIER = 3.0
HEAD_DECOY_MAX_DISTANCE_DEG = 30.0
FBC_MIRROR_TOLERANCE_DEG = 30.0

CONDITION_MAP = {
    0: "Congruent",
    1: "Incongruent",
    2: "AudioOnly",
}

TRIALS_PER_CONDITION = 20

OUTCOME_MAP = {
    0: "Miss",
    1: "HitRealTarget",
    2: "HitFakeTarget",
}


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
    # Truncate fractional seconds to 6 digits to avoid ValueError (Python supports up to microseconds)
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
    mirrored_azimuth = mirror_azimuth_deg(target_azimuth_deg)
    mirror_distance = great_circle_distance_deg(
        hand_azimuth_deg,
        hand_elevation_deg,
        mirrored_azimuth,
        target_elevation_deg,
    )
    opposite_hemisphere = is_front_hemisphere(hand_azimuth_deg) != is_front_hemisphere(target_azimuth_deg)
    is_fbc = opposite_hemisphere and mirror_distance <= FBC_MIRROR_TOLERANCE_DEG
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


def build_trial_record(session: SessionInfo, raw_trial: dict[str, Any]) -> dict[str, Any]:
    trial_id = int(raw_trial["TrialID"])
    is_practice = trial_id <= PRACTICE_TRIALS
    condition_code = int(raw_trial["Condition"])
    condition_name = CONDITION_MAP[condition_code]
    attempts = raw_trial.get("Attempts", [])
    response_attempt = attempts[0] if attempts else None

    start_time = parse_iso8601(raw_trial.get("Timestamp_Start_UtcIso"))
    click_time = parse_iso8601(response_attempt.get("Timestamp_UtcIso") if response_attempt else None)
    response_time_ms = None
    if start_time and click_time:
        response_time_ms = (click_time - start_time).total_seconds() * 1000.0

    target_azimuth_deg = wrap_angle_deg(to_float(response_attempt.get("Target_Azimuth_deg")) or 0.0) if response_attempt else None
    target_elevation_deg = to_float(response_attempt.get("Target_Elevation_deg")) if response_attempt else None
    hand_azimuth_deg = wrap_angle_deg(to_float(response_attempt.get("Hand_Azimuth_deg")) or 0.0) if response_attempt else None
    hand_elevation_deg = to_float(response_attempt.get("Hand_Elevation_deg")) if response_attempt else None
    head_azimuth_deg = wrap_angle_deg(to_float(response_attempt.get("Head_Azimuth_deg")) or 0.0) if response_attempt else None
    head_elevation_deg = to_float(response_attempt.get("Head_Elevation_deg")) if response_attempt else None

    has_decoy = bool(response_attempt.get("HasDecoy")) if response_attempt else False
    decoy_azimuth_deg = None
    decoy_elevation_deg = None
    if response_attempt and has_decoy:
        decoy_azimuth_deg = wrap_angle_deg(to_float(response_attempt.get("Decoy_Azimuth_deg")) or 0.0)
        decoy_elevation_deg = to_float(response_attempt.get("Decoy_Elevation_deg"))

    missing_data = any(
        value is None
        for value in [
            response_time_ms,
            target_azimuth_deg,
            target_elevation_deg,
            hand_azimuth_deg,
            hand_elevation_deg,
            head_azimuth_deg,
            head_elevation_deg,
        ]
    )
    if condition_name == "Incongruent":
        missing_data = missing_data or decoy_azimuth_deg is None or decoy_elevation_deg is None

    angular_error_deg = None
    az_error_deg = None
    el_error_deg = None
    head_hand_dissociation_deg = None
    head_decoy_distance_deg = None
    decoy_distance_deg = None
    vbi = None
    is_fbc = None
    fbc_mirror_distance_deg = None

    if not missing_data:
        # Note: Coordinate transformation (Cartesian to Spherical) is performed in the Unity source environment.
        angular_error_deg = great_circle_distance_deg(
            hand_azimuth_deg,
            hand_elevation_deg,
            target_azimuth_deg,
            target_elevation_deg,
        )
        az_error_deg = azimuth_error_deg(hand_azimuth_deg, target_azimuth_deg)
        el_error_deg = elevation_error_deg(hand_elevation_deg, target_elevation_deg)
        head_hand_dissociation_deg = great_circle_distance_deg(
            head_azimuth_deg,
            head_elevation_deg,
            hand_azimuth_deg,
            hand_elevation_deg,
        )
        is_fbc, fbc_mirror_distance_deg = compute_fbc(
            hand_azimuth_deg,
            hand_elevation_deg,
            target_azimuth_deg,
            target_elevation_deg,
        )
        if condition_name == "Incongruent" and decoy_azimuth_deg is not None and decoy_elevation_deg is not None:
            head_decoy_distance_deg = great_circle_distance_deg(
                head_azimuth_deg,
                head_elevation_deg,
                decoy_azimuth_deg,
                decoy_elevation_deg,
            )
            decoy_distance_deg = great_circle_distance_deg(
                hand_azimuth_deg,
                hand_elevation_deg,
                decoy_azimuth_deg,
                decoy_elevation_deg,
            )
            vbi = safe_divide(angular_error_deg - decoy_distance_deg, angular_error_deg + decoy_distance_deg)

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
        "response_utc": response_attempt.get("Timestamp_UtcIso", "") if response_attempt else "",
        "attempts_allowed": raw_trial.get("AttemptsAllowed", ""),
        "attempt_count": len(attempts),
        "trial_success": bool(raw_trial.get("Success", False)),
        "response_outcome": OUTCOME_MAP.get(int(response_attempt.get("Outcome", -1))) if response_attempt and response_attempt.get("Outcome") is not None else "",
        "response_ray_hit": bool(response_attempt.get("RayHit", False)) if response_attempt else False,
        "response_time_ms": response_time_ms,
        "target_azimuth_deg": target_azimuth_deg,
        "target_elevation_deg": target_elevation_deg,
        "decoy_azimuth_deg": decoy_azimuth_deg,
        "decoy_elevation_deg": decoy_elevation_deg,
        "head_azimuth_deg": head_azimuth_deg,
        "head_elevation_deg": head_elevation_deg,
        "hand_azimuth_deg": hand_azimuth_deg,
        "hand_elevation_deg": hand_elevation_deg,
        "angular_error_deg": angular_error_deg,
        "azimuth_error_deg": az_error_deg,
        "elevation_error_deg": el_error_deg,
        "is_fbc": is_fbc,
        "fbc_mirror_distance_deg": fbc_mirror_distance_deg,
        "vbi": vbi,
        "head_hand_dissociation_deg": head_hand_dissociation_deg,
        "head_decoy_distance_deg": head_decoy_distance_deg,
        "decoy_distance_deg": decoy_distance_deg,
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
        rts = [row["response_time_ms"] for row in rows if row["response_time_ms"] is not None]
        if not rts:
            thresholds[key] = (math.nan, math.nan, math.nan)
            continue
        median_rt = statistics.median(rts)
        mad_rt = median_absolute_deviation(rts)
        upper_bound = median_rt + (RT_MAD_MULTIPLIER * mad_rt)
        thresholds[key] = (median_rt, mad_rt, upper_bound)

    for row in trial_rows:
        if row["is_practice"] or row["missing_data"] or row["response_time_ms"] is None:
            continue
        _, _, upper_bound = thresholds[(row["analysis_participant_id"], row["condition"])]
        row["rt_too_fast"] = row["response_time_ms"] < RT_FLOOR_MS
        row["rt_slow_outlier"] = row["response_time_ms"] > upper_bound
        row["exclude_for_rt"] = row["rt_too_fast"] or row["rt_slow_outlier"]


def apply_alignment_rule(trial_rows: list[dict[str, Any]]) -> None:
    for row in trial_rows:
        if row["condition"] != "Incongruent":
            row["exclude_for_alignment"] = False
            continue
        distance = row["head_decoy_distance_deg"]
        row["exclude_for_alignment"] = distance is None or distance > HEAD_DECOY_MAX_DISTANCE_DEG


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
            angular_errors = [row["angular_error_deg"] for row in retained_rows if row["angular_error_deg"] is not None]
            rts = [row["response_time_ms"] for row in retained_rows if row["response_time_ms"] is not None]
            fbcs = [row["is_fbc"] for row in retained_rows if row["is_fbc"] is not None]
            vbis = [row["vbi"] for row in retained_rows if row["vbi"] is not None]
            dissociations = [
                row["head_hand_dissociation_deg"]
                for row in retained_rows
                if row["head_hand_dissociation_deg"] is not None
            ]

            summary_rows.append(
                {
                    "analysis_participant_id": participant_id,
                    "condition": condition_name,
                    "main_trials_after_practice": len(rows),
                    "pre_participant_exclusion_retained_trials": len(retained_rows),
                    "final_retained_trials": len(retained_rows),
                    "participant_excluded": False,
                    "median_angular_error_deg": statistics.median(angular_errors) if angular_errors else None,
                    "median_response_time_ms": statistics.median(rts) if rts else None,
                    "fbc_rate": safe_divide(sum(1 for value in fbcs if value), len(fbcs)) if fbcs else None,
                    "median_vbi": statistics.median(vbis) if vbis else None,
                    "median_head_hand_dissociation_deg": statistics.median(dissociations) if dissociations else None,
                }
            )

    return summary_rows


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


def build_detailed_report(
    trial_rows: list[dict[str, Any]],
    main_trial_rows: list[dict[str, Any]],
    retention_rows: list[dict[str, Any]],
    summary_rows: list[dict[str, Any]],
    summary_rows_unfiltered: list[dict[str, Any]],
) -> str:
    lines: list[str] = []
    conditions = ["Congruent", "Incongruent", "AudioOnly"]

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
    lines.append("Only the first response attempt per trial is used, matching the analysis script.")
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
    lines.append(f"Retained trials for unfiltered LMM analysis: {retained_unfiltered_trials}")
    lines.append(f"Retained trials for main LMM analysis: {retained_main_trials}")
    lines.append("")

    lines.append("CONDITION-LEVEL SUMMARY")
    lines.append("-" * 88)
    for condition_name in conditions:
        condition_rows = [row for row in main_trial_rows if row["condition"] == condition_name]
        retained_rows = [row for row in condition_rows if row["retain_for_main_analysis"]]
        angular_error_stats = _summarize_numeric(_numeric_values(retained_rows, "angular_error_deg"))
        rt_stats = _summarize_numeric(_numeric_values(retained_rows, "response_time_ms"))
        dissociation_stats = _summarize_numeric(_numeric_values(retained_rows, "head_hand_dissociation_deg"))
        vbi_stats = _summarize_numeric(_numeric_values(retained_rows, "vbi"))
        fbc_count = sum(1 for row in retained_rows if row.get("is_fbc"))
        fbc_rate = safe_divide(fbc_count, len(retained_rows))

        lines.append(f"{condition_name}:")
        lines.append(f"  Trials after practice removal: {len(condition_rows)}")
        lines.append(f"  Retained for main analysis: {len(retained_rows)}")
        lines.append(f"  Median angular error (°): {_fmt_stat(angular_error_stats['median'])}")
        lines.append(f"  Median RT (ms): {_fmt_stat(rt_stats['median'], 0)}")
        if fbc_rate is None:
            lines.append(f"  FBC rate: {fbc_count}/{len(retained_rows)} (N/A)")
        else:
            lines.append(f"  FBC rate: {fbc_count}/{len(retained_rows)} ({_fmt_stat(fbc_rate * 100, 1)}%)")
        lines.append(f"  Median VBI: {_fmt_stat(vbi_stats['median'], 3)}")
        lines.append(f"  Median head-hand dissociation (°): {_fmt_stat(dissociation_stats['median'])}")
        lines.append("")

    lines.append("PARTICIPANT RETENTION")
    lines.append("-" * 88)
    for row in retention_rows:
        retained_ratio = row.get("retained_ratio")
        ratio_text = f" ({retained_ratio:.2f})" if retained_ratio is not None else ""
        lines.append(
            f"{row['analysis_participant_id']} | {row['condition']:<11} | retained {row['retained_trials']:>2}/{row['expected_trials']}{ratio_text}"
        )
    lines.append("")

    lines.append("PARTICIPANT SUMMARY")
    lines.append("-" * 88)
    header = (
        f"{'ID':<6} {'Condition':<12} {'Trials':<6} {'Med Err°':<9} {'Med RT':<8} "
        f"{'FBC%':<7} {'VBI':<8} {'Dissoc°':<9}"
    )
    lines.append(header)
    lines.append("-" * len(header))
    for row in summary_rows:
        pid = row["analysis_participant_id"]
        cond = row["condition"]
        n = row["final_retained_trials"]
        err = _fmt_stat(row["median_angular_error_deg"]) if row["median_angular_error_deg"] is not None else "N/A"
        rt = _fmt_stat(row["median_response_time_ms"], 0) if row["median_response_time_ms"] is not None else "N/A"
        fbc = f"{row['fbc_rate'] * 100:.1f}%" if row["fbc_rate"] is not None else "N/A"
        vbi = _fmt_stat(row["median_vbi"], 3) if row["median_vbi"] is not None else "N/A"
        dissociation = _fmt_stat(row["median_head_hand_dissociation_deg"]) if row["median_head_hand_dissociation_deg"] is not None else "N/A"
        lines.append(f"{pid:<6} {cond:<12} {n:<6} {err:<9} {rt:<8} {fbc:<7} {vbi:<8} {dissociation:<9}")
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
    lines.append("- Angular error uses the great-circle distance between the hand response and the target direction.")
    lines.append(f"- RT exclusions follow the floor of {RT_FLOOR_MS:.0f} ms and a participant-condition median + 3*MAD rule.")
    lines.append(f"- Incongruent trials are additionally filtered when the head-decoy distance exceeds {HEAD_DECOY_MAX_DISTANCE_DEG:.0f}°.")
    lines.append("- FBC is coded only when the response lies in the opposite hemisphere and within the mirror tolerance.")
    lines.append("")
    lines.append(f"Retained rows written to lmm_trial_data.csv: {retained_main_trials}")
    lines.append(f"Retained rows written to lmm_trial_data_unfiltered.csv: {retained_unfiltered_trials}")
    lines.append("=" * 88)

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

    main_trial_rows = [row for row in trial_rows if not row["is_practice"]]
    def _to_lmm_dict(r: dict[str, Any]) -> dict[str, Any]:
        return {
            "analysis_participant_id": r["analysis_participant_id"],
            "session_id": r["session_id"],
            "trial_order_idx": r["trial_order_idx"],
            "condition": r["condition"],
            "angular_error_deg": r["angular_error_deg"],
            "response_time_ms": r["response_time_ms"],
            "is_fbc": int(bool(r["is_fbc"])),
            "vbi": r["vbi"],
            "head_hand_dissociation_deg": r["head_hand_dissociation_deg"],
            "target_azimuth_deg": r["target_azimuth_deg"],
            "decoy_azimuth_deg": r["decoy_azimuth_deg"],
        }

    lmm_rows = [_to_lmm_dict(row) for row in main_trial_rows if row["retain_for_main_analysis"]]
    lmm_rows_unfiltered = [_to_lmm_dict(row) for row in main_trial_rows if row.get("retain_for_unfiltered_analysis", False)]

    write_csv(output_dir / "trial_level_processed.csv", main_trial_rows)
    write_csv(output_dir / "participant_retention_summary.csv", retention_rows)
    write_csv(output_dir / "participant_condition_summary.csv", summary_rows)
    write_csv(output_dir / "participant_condition_summary_unfiltered.csv", summary_rows_unfiltered)

    lmm_fieldnames = [
        "analysis_participant_id",
        "session_id",
        "trial_order_idx",
        "condition",
        "angular_error_deg",
        "response_time_ms",
        "is_fbc",
        "vbi",
        "head_hand_dissociation_deg",
        "target_azimuth_deg",
        "decoy_azimuth_deg",
    ]
    write_csv(output_dir / "lmm_trial_data.csv", lmm_rows, fieldnames=lmm_fieldnames)
    write_csv(output_dir / "lmm_trial_data_unfiltered.csv", lmm_rows_unfiltered, fieldnames=lmm_fieldnames)

    report_text = build_detailed_report(
        trial_rows=trial_rows,
        main_trial_rows=main_trial_rows,
        retention_rows=retention_rows,
        summary_rows=summary_rows,
        summary_rows_unfiltered=summary_rows_unfiltered,
    )
    report_path = output_dir / "analysis_report.txt"
    report_path.write_text(report_text + "\n", encoding="utf-8")

    print(report_text)
    print(f"\nDetailed report written to: {report_path}")
    print(f"Outputs written to: {output_dir}")

    # ── Figure generation ──────────────────────────────────────────────────────
    if not args.no_plots:
        try:
            import sys as _sys
            _sys.path.insert(0, str(Path(__file__).parent))
            from plot_data import generate_all_figures
            generate_all_figures(trial_rows, lmm_rows, summary_rows, output_dir)
        except ImportError as _exc:
            print(f"\nPlotting skipped — could not import plot_data: {_exc}")
            print("Run:  pip install matplotlib numpy seaborn scipy plotly kaleido statsmodels")
    else:
        print("\nFigure generation skipped (--no-plots).\n")


if __name__ == "__main__":
    main()