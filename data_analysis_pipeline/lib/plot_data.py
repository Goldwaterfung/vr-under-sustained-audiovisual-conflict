"""plot_data.py — Publication-quality figures for the VR auditory localisation study.

Generates all data-driven figures (B1–B6, C1–C7) from the processed outputs
produced by analyze_data.py. Each figure is written to:

    <output_dir>/figures/<ID>_<description>.{pdf,png}

C1 (polar response plot) uses Plotly and is written as an interactive HTML file
plus a static PNG (requires the kaleido package for PNG export).

Usage (integrated):
    Called automatically from analyze_data.main() unless --no-plots is set.

Usage (standalone):
    python lib/plot_data.py --analysis-csv analysis_outputs/lmm_trial_data.csv \\
                            --trial-csv analysis_outputs/trial_level_processed.csv \\
                            --summary-csv analysis_outputs/participant_condition_summary.csv \\
                            --output-dir analysis_outputs
"""

from __future__ import annotations

import argparse
import csv
import math
from pathlib import Path
from typing import Any

import matplotlib
matplotlib.use("Agg")          # non-interactive backend — safe for all environments
import matplotlib.pyplot as plt
import matplotlib.patches as mpatches
import numpy as np

# ── Optional dependencies (graceful degradation) ──────────────────────────────
try:
    from scipy.stats import gaussian_kde as _gaussian_kde
    from scipy import stats as _scipy_stats
    HAS_SCIPY = True
except ImportError:
    HAS_SCIPY = False

try:
    from statsmodels.nonparametric.smoothers_lowess import lowess as _lowess
    HAS_STATSMODELS = True
except ImportError:
    HAS_STATSMODELS = False

try:
    import plotly.graph_objects as go
    HAS_PLOTLY = True
except ImportError:
    HAS_PLOTLY = False


# ── Design system ─────────────────────────────────────────────────────────────

CONDITION_ORDER  = ["Congruent", "Incongruent", "AudioOnly"]
CONDITION_LABELS = {"Congruent": "Congruent", "Incongruent": "Incongruent", "AudioOnly": "Audio-only"}

# Colour-blind–friendly palette; also distinguishable in greyscale print
CONDITION_COLORS  = {"Congruent": "#4878CF", "Incongruent": "#D65F5F", "AudioOnly": "#59A14F"}
CONDITION_MARKERS = {"Congruent": "o",       "Incongruent": "s",       "AudioOnly": "^"}

# IEEE column widths  (inches)
COL_SINGLE = 3.5
COL_DOUBLE = 7.16
HEIGHT_STD = 4.0

DPI    = 300          # raster export resolution
SMALL  = 7           # annotation font size
BASE   = 8           # tick / legend font size
LABEL  = 8           # axis-label font size
TITLE  = 9           # axes-title font size


# ── Style helpers ─────────────────────────────────────────────────────────────

def _setup_style() -> None:
    """Apply a consistent, publication-ready rcParams baseline."""
    plt.rcParams.update({
        "font.family":        "serif",
        "font.size":          BASE,
        "axes.titlesize":     TITLE,
        "axes.labelsize":     LABEL,
        "xtick.labelsize":    BASE,
        "ytick.labelsize":    BASE,
        "axes.spines.top":    False,
        "axes.spines.right":  False,
        "axes.grid":          True,
        "axes.grid.axis":     "y",
        "grid.alpha":         0.3,
        "grid.linewidth":     0.6,
        "legend.fontsize":    BASE,
        "legend.framealpha":  0.5,
        "figure.dpi":         DPI,
        "savefig.dpi":        DPI,
        "savefig.bbox":       "tight",
        "savefig.pad_inches": 0.05,
    })


def _save(fig: plt.Figure, output_dir: Path, stem: str) -> None:
    """Save *fig* as PDF + PNG, then close it."""
    output_dir.mkdir(parents=True, exist_ok=True)
    for ext in ("pdf", "png"):
        fig.savefig(output_dir / f"{stem}.{ext}")
    plt.close(fig)
    print(f"    Saved: {stem}.pdf / .png")


def _clabel(cond: str) -> str:
    return CONDITION_LABELS.get(cond, cond)


# ── Data helpers ──────────────────────────────────────────────────────────────

def _floats(rows: list[dict], key: str) -> list[float]:
    """Extract finite float values for *key* from *rows*."""
    out: list[float] = []
    for r in rows:
        v = r.get(key)
        if v is None or v == "":
            continue
        try:
            f = float(v)
        except (TypeError, ValueError):
            continue
        if math.isfinite(f):
            out.append(f)
    return out


def _cond_rows(rows: list[dict], condition: str) -> list[dict]:
    return [r for r in rows if r.get("condition") == condition]


def _retained(trial_rows: list[dict]) -> list[dict]:
    """Trials that passed all exclusion criteria."""
    return [
        r for r in trial_rows
        if not r.get("is_practice", False)
        and r.get("retain_for_main_analysis") in (True, "True")
        and not r.get("participant_excluded", False)
    ]


def _safe_float(value: Any) -> float | None:
    try:
        if value in (None, ""):
            return None
        result = float(value)
        return result if math.isfinite(result) else None
    except (TypeError, ValueError):
        return None


def _as_bool(value: Any) -> bool:
    if isinstance(value, bool):
        return value
    if isinstance(value, (int, float)):
        return value != 0
    if isinstance(value, str):
        return value.strip().lower() in {"1", "true", "yes"}
    return bool(value)


def _load_inferential_results(output_dir: Path) -> list[dict[str, Any]]:
    path = output_dir / "inferential_results.csv"
    if not path.exists():
        return []
    rows: list[dict[str, Any]] = []
    with path.open(newline="", encoding="utf-8") as handle:
        for row in csv.DictReader(handle):
            for key in ("n", "statistic", "df_num", "df_den", "p_value", "p_value_adjusted", "estimate", "ci_low", "ci_high", "effect_size"):
                row[key] = _safe_float(row.get(key))
            rows.append(row)
    return rows


def _result_rows(results: list[dict[str, Any]], family: str, test_name: str | None = None) -> list[dict[str, Any]]:
    rows = [row for row in results if row.get("family") == family]
    if test_name is not None:
        rows = [row for row in rows if row.get("test_name") == test_name]
    return rows


def _find_result(
    results: list[dict[str, Any]],
    family: str,
    *,
    test_name: str | None = None,
    contrast: str | None = None,
) -> dict[str, Any] | None:
    rows = _result_rows(results, family, test_name)
    if contrast is not None:
        rows = [row for row in rows if row.get("contrast") == contrast]
    return rows[0] if rows else None


def _format_stat(value: float | None, precision: int = 2) -> str:
    if value is None:
        return "N/A"
    return f"{value:.{precision}f}"


def _format_p_value(value: float | None) -> str:
    if value is None:
        return "N/A"
    if value < 0.001:
        return "<0.001"
    return f"{value:.3f}"


def _add_stats_box(ax: plt.Axes, lines: list[str], *, loc: tuple[float, float] = (0.02, 0.98), fontsize: int = SMALL) -> None:
    if not lines:
        return
    ax.text(
        loc[0],
        loc[1],
        "\n".join(lines),
        transform=ax.transAxes,
        ha="left",
        va="top",
        fontsize=fontsize,
        bbox=dict(boxstyle="round,pad=0.35", facecolor="white", edgecolor="0.8", alpha=0.88),
    )


# ── Shared violin + box + strip builder ───────────────────────────────────────

def _violin_box_strip(
    ax: plt.Axes,
    data_by_cond: dict[str, list[float]],
    rng: np.random.Generator,
    jitter_width: float = 0.07,
    strip_size: float = 18,
) -> None:
    """Draw a violin + embedded box + jitter strip for each condition."""
    positions = list(range(len(CONDITION_ORDER)))
    datasets  = [data_by_cond.get(c, []) for c in CONDITION_ORDER]

    # violin
    parts = ax.violinplot(
        datasets, positions=positions,
        showmedians=False, showextrema=False, widths=0.6,
    )
    for body, cond in zip(parts["bodies"], CONDITION_ORDER):
        body.set_facecolor(CONDITION_COLORS[cond])
        body.set_edgecolor(CONDITION_COLORS[cond])
        body.set_alpha(0.30)

    # box
    bp = ax.boxplot(
        datasets, positions=positions, widths=0.18, patch_artist=True,
        medianprops=dict(color="black", linewidth=1.8),
        whiskerprops=dict(linewidth=1.0),
        capprops=dict(linewidth=1.0),
        flierprops=dict(marker="x", markersize=3, linestyle="none", alpha=0.5),
        showfliers=True,
    )
    for patch, cond in zip(bp["boxes"], CONDITION_ORDER):
        patch.set_facecolor(CONDITION_COLORS[cond])
        patch.set_alpha(0.70)

    # jitter strip
    for i, cond in enumerate(CONDITION_ORDER):
        vals = data_by_cond.get(cond, [])
        if not vals:
            continue
        jitter = rng.uniform(-jitter_width, jitter_width, size=len(vals))
        ax.scatter(
            [i + j for j in jitter], vals,
            color=CONDITION_COLORS[cond], s=strip_size, alpha=0.85, zorder=5,
            marker=CONDITION_MARKERS[cond], linewidths=0.4, edgecolors="white",
        )

    ax.set_xticks(positions)
    ax.set_xticklabels([_clabel(c) for c in CONDITION_ORDER])


# ═══════════════════════════════════════════════════════════════════════════════
# B1 — Angular Error by Condition
# ═══════════════════════════════════════════════════════════════════════════════

def plot_b1_angular_error(analysis_rows: list[dict], output_dir: Path, inferential_results: list[dict[str, Any]] | None = None) -> None:
    """B1: Violin + box + strip of first-attempt angular error (Δσ) by condition."""
    _setup_style()
    rng = np.random.default_rng(42)
    data = {c: _floats(_cond_rows(analysis_rows, c), "first_angular_error_deg") for c in CONDITION_ORDER}

    fig, ax = plt.subplots(figsize=(COL_DOUBLE, HEIGHT_STD))
    _violin_box_strip(ax, data, rng)

    # 60° reference — the target–decoy separation embedded in the design
    ax.axhline(60, color="dimgray", linestyle="--", linewidth=0.9,
               label="60° target–decoy offset", alpha=0.75)
    ax.set_ylabel("Angular Localization Error (°)")
    ax.set_title("First-attempt Angular Localization Error by Condition")

    ax.legend(loc="upper right")
    _save(fig, output_dir, "1_angular_error_by_condition")


# ═══════════════════════════════════════════════════════════════════════════════
# B2 — VBI Distribution (Incongruent only)
# ═══════════════════════════════════════════════════════════════════════════════

def plot_b2_vbi_distribution(analysis_rows: list[dict], output_dir: Path) -> None:
    """B2: Histogram + KDE of Visual Bias Index for Incongruent trials.  (H1)"""
    vbis = _floats(_cond_rows(analysis_rows, "Incongruent"), "first_vbi")
    if not vbis:
        print("    B2: no VBI data — skipping.")
        return

    _setup_style()
    fig, ax = plt.subplots(figsize=(COL_SINGLE, HEIGHT_STD))
    color = CONDITION_COLORS["Incongruent"]

    ax.hist(vbis, bins=12, color=color, alpha=0.45, edgecolor="white",
            density=True, label="Trial VBI")

    if HAS_SCIPY and len(vbis) >= 3:
        x_kde = np.linspace(min(vbis) - 0.15, max(vbis) + 0.15, 300)
        kde_y = _gaussian_kde(vbis, bw_method="scott")(x_kde)
        ax.plot(x_kde, kde_y, color=color, linewidth=1.8)

    med = float(np.median(vbis))
    ax.axvline(0,   color="black",  linewidth=1.2, linestyle="--", label="VBI = 0 (no bias)", zorder=1)
    ax.axvline(1.0, color="dimgray",linewidth=0.9, linestyle=":",  label="VBI = 1.0 (full capture)", zorder=1)
    ax.axvline(med, color=color,    linewidth=1.6, linestyle="-",  label=f"Median = {med:.3f}", zorder=1)

    ax.set_xlabel("Visual Bias Index")
    ax.set_ylabel("Density")
    ax.set_title("VBI Distribution\n(Incongruent trials)")
    ax.set_xlim(-0.25, 1.15)
    leg = ax.legend(fontsize=SMALL, framealpha=1.0, facecolor="white", edgecolor="0.8")
    leg.set_zorder(10)
    leg.get_frame().set_zorder(9)
    _save(fig, output_dir, "2_vbi_distribution")


# ═══════════════════════════════════════════════════════════════════════════════
# B3 — Response Time by Condition
# ═══════════════════════════════════════════════════════════════════════════════

def plot_b3_response_time(analysis_rows: list[dict], output_dir: Path, inferential_results: list[dict[str, Any]] | None = None) -> None:
    """B3: Violin + box + strip of first-attempt response time (converted to s) by condition."""
    _setup_style()
    rng = np.random.default_rng(42)
    # Convert ms → s for a more readable axis
    data = {
        c: [v / 1000 for v in _floats(_cond_rows(analysis_rows, c), "first_response_time_ms")]
        for c in CONDITION_ORDER
    }

    fig, ax = plt.subplots(figsize=(COL_DOUBLE, HEIGHT_STD))
    _violin_box_strip(ax, data, rng)
    ax.set_ylabel("Response Time (s)")
    ax.set_title("First-attempt Response Time by Condition")

    _save(fig, output_dir, "3_response_time_by_condition")


# ═══════════════════════════════════════════════════════════════════════════════
# B4 — Front-Back Confusion Rate by Condition
# ═══════════════════════════════════════════════════════════════════════════════

def _wilson_ci(k: int, n: int, z: float = 1.96) -> tuple[float, float]:
    """Return (lower, upper) Wilson score 95 % CI for proportion k/n."""
    if n == 0:
        return 0.0, 0.0
    p_hat  = k / n
    center = (k + z**2 / 2) / (n + z**2)
    margin = z * math.sqrt(k * (n - k) / n + z**2 / 4) / (n + z**2)
    return max(0.0, center - margin), min(1.0, center + margin)


def plot_b4_fbc_rate(analysis_rows: list[dict], output_dir: Path, inferential_results: list[dict[str, Any]] | None = None) -> None:
    """B4: Bar chart of first-attempt FBC rate per condition with Wilson 95 % CI."""
    _setup_style()
    fig, ax = plt.subplots(figsize=(COL_SINGLE, HEIGHT_STD))

    rates, err_lo, err_hi = [], [], []
    for cond in CONDITION_ORDER:
        rows  = _cond_rows(analysis_rows, cond)
        fbc_v = [r["first_is_fbc"] for r in rows if r.get("first_is_fbc") not in (None, "")]
        n     = len(fbc_v)
        k     = sum(1 for v in fbc_v if _as_bool(v))
        rate  = k / n if n else 0.0
        lo, hi = _wilson_ci(k, n)
        rates.append(rate * 100)
        err_lo.append((rate - lo) * 100)
        err_hi.append((hi - rate) * 100)

    positions = list(range(len(CONDITION_ORDER)))
    bars = ax.bar(
        positions, rates,
        color=[CONDITION_COLORS[c] for c in CONDITION_ORDER],
        alpha=0.75, edgecolor="white", width=0.55,
        yerr=[err_lo, err_hi],
        error_kw=dict(elinewidth=1.2, capsize=4, ecolor="dimgray"),
    )
    for bar, rate in zip(bars, rates):
        ax.text(
            bar.get_x() + bar.get_width() / 2, rate + max(err_hi) * 0.15,
            f"{rate:.1f}%", ha="center", va="bottom", fontsize=SMALL,
        )

    ax.set_xticks(positions)
    ax.set_xticklabels([_clabel(c) for c in CONDITION_ORDER])
    ax.set_ylabel("Front-Back Confusion Rate (%)")
    ax.set_ylim(0, max(rates) * 1.45 + 3)
    ax.set_title("Front-Back Confusion Rate\nby Condition (95 % Wilson CI)")

    _save(fig, output_dir, "Z1_fbc_rate_by_condition")


# ═══════════════════════════════════════════════════════════════════════════════
# B5 — Head–Hand Dissociation
# ═══════════════════════════════════════════════════════════════════════════════

def plot_b5_dissociation(
    analysis_rows: list[dict],
    summary_rows: list[dict],
    output_dir: Path,
    inferential_results: list[dict[str, Any]] | None = None,
) -> None:
    """B5: Violin + box + strip of first-attempt head–hand dissociation."""
    _setup_style()
    rng  = np.random.default_rng(42)
    data = {c: _floats(_cond_rows(analysis_rows, c), "first_head_hand_dissociation_deg")
            for c in CONDITION_ORDER}

    fig, ax = plt.subplots(figsize=(COL_DOUBLE, HEIGHT_STD))
    _violin_box_strip(ax, data, rng, jitter_width=0.06, strip_size=16)

    # Per-participant median connector lines (Congruent ↔ Incongruent)
    participants = sorted({r["analysis_participant_id"] for r in summary_rows})
    ci, ii = CONDITION_ORDER.index("Congruent"), CONDITION_ORDER.index("Incongruent")
    for pid in participants:
        pid_map = {r["condition"]: r for r in summary_rows
                   if r["analysis_participant_id"] == pid}
        try:
            y_c = float(pid_map["Congruent"]["median_first_head_hand_dissociation_deg"])
            y_i = float(pid_map["Incongruent"]["median_first_head_hand_dissociation_deg"])
            ax.plot([ci, ii], [y_c, y_i], color="dimgray",
                    linewidth=0.8, alpha=0.55, zorder=3)
        except (KeyError, TypeError, ValueError):
            pass

    ax.set_ylabel("Head–Hand Dissociation (°)")
    ax.set_title("First-attempt Head–Hand Dissociation by Condition")

    _save(fig, output_dir, "4_head_hand_dissociation")


# ═══════════════════════════════════════════════════════════════════════════════
# B6 — Incongruent Diagnostic Split
# ═══════════════════════════════════════════════════════════════════════════════

def plot_b6_incongruent_bimodal(
    trial_rows: list[dict],
    output_dir: Path,
    inferential_results: list[dict[str, Any]] | None = None,
) -> None:
    """B6: Diagnostic split of incongruent trials by first-attempt VBI sign."""
    inc_unfiltered = [
        r for r in trial_rows
        if r.get("condition") == "Incongruent"
        and not r.get("is_practice", False)
        and r.get("retain_for_unfiltered_analysis") in (True, "True")
    ]
    if not inc_unfiltered:
        print("    B6: no unfiltered Incongruent data — skipping.")
        return

    capture = []
    override = []
    for r in inc_unfiltered:
        vbi_val = r.get("first_vbi")
        if vbi_val in (None, ""):
            continue
        try:
            v_val = float(vbi_val)
        except (ValueError, TypeError):
            continue
        if v_val > 0:
            capture.append(r)
        else:
            override.append(r)

    data_map = {
        "Visual Capture\n(VBI > 0)": _floats(capture, "first_angular_error_deg"),
        "Auditory Override\n(VBI ≤ 0)": _floats(override, "first_angular_error_deg"),
    }

    groups = ["Visual Capture\n(VBI > 0)", "Auditory Override\n(VBI ≤ 0)"]
    colors = {
        "Visual Capture\n(VBI > 0)": "#D65F5F",
        "Auditory Override\n(VBI ≤ 0)": "#59A14F",
    }
    markers = {"Visual Capture\n(VBI > 0)": "s", "Auditory Override\n(VBI ≤ 0)": "^"}

    _setup_style()
    rng = np.random.default_rng(42)
    fig, ax = plt.subplots(figsize=(COL_SINGLE * 1.2, HEIGHT_STD))

    positions = list(range(len(groups)))
    datasets = [data_map[g] for g in groups]

    if any(datasets):
        parts = ax.violinplot(datasets, positions=positions, showmedians=False, showextrema=False, widths=0.6)
        for body, g in zip(parts["bodies"], groups):
            body.set_facecolor(colors[g])
            body.set_edgecolor(colors[g])
            body.set_alpha(0.30)

        bp = ax.boxplot(
            datasets,
            positions=positions,
            widths=0.18,
            patch_artist=True,
            medianprops=dict(color="black", linewidth=1.8),
            whiskerprops=dict(linewidth=1.0),
            capprops=dict(linewidth=1.0),
            flierprops=dict(marker="x", markersize=3, linestyle="none", alpha=0.5),
            showfliers=True,
        )
        for patch, g in zip(bp["boxes"], groups):
            patch.set_facecolor(colors[g])
            patch.set_alpha(0.70)

        for i, g in enumerate(groups):
            vals = datasets[i]
            if not vals:
                continue
            jitter = rng.uniform(-0.07, 0.07, size=len(vals))
            ax.scatter(
                [i + j for j in jitter],
                vals,
                color=colors[g],
                s=18,
                alpha=0.85,
                zorder=5,
                marker=markers[g],
                linewidths=0.4,
                edgecolors="white",
            )

    ax.axhline(60, color="dimgray", linestyle="--", linewidth=0.9, label="60° target–decoy offset", alpha=0.75)
    ax.axhline(0, color="black", linestyle="--", linewidth=0.9, alpha=0.5)


    ax.set_xticks(positions)
    ax.set_xticklabels([f"{g}\n(n={len(data_map[g])})" for g in groups])
    ax.set_ylabel("Angular Localization Error (°)")
    ax.set_title("Incongruent Condition:\nDiagnostic Split by First-attempt VBI Sign")
    ax.legend(loc="upper right", fontsize=SMALL)
    _save(fig, output_dir, "Z2_incongruent_bimodal_error")


# ═══════════════════════════════════════════════════════════════════════════════
# C1 — Polar Response Plot (Plotly)
# ═══════════════════════════════════════════════════════════════════════════════

def plot_c1_polar_responses(trial_rows: list[dict], output_dir: Path) -> None:
    """C1: Polar scatter of hand-response azimuths coloured by condition (Plotly).

    Each dot represents one retained trial.  Theta = hand azimuth mapped to
    the Plotly polar convention (0° = North, clockwise); radius = fixed at 1
    so all responses lie on the unit circle for easy spatial comparison.
    Target positions are overlaid as larger symbols at r = 1.05.
    """
    if not HAS_PLOTLY:
        print("    C1: plotly not installed — skipping.")
        return

    valid = _retained(trial_rows)
    if not valid:
        print("    C1: no retained trial data — skipping.")
        return

    def _az_to_polar(az: float) -> float:
        """Convert study azimuth (0 = forward / +Z, +X = positive CW) to
        Plotly polar angle (0 = North, clockwise)."""
        return (90.0 - az) % 360.0

    fig = go.Figure()

    # ── Response azimuths (hand) ──
    for cond in CONDITION_ORDER:
        rows = _cond_rows(valid, cond)
        hand_az     = _floats(rows, "first_hand_azimuth_deg")
        target_az   = _floats(rows, "target_azimuth_deg")
        n = min(len(hand_az), len(target_az))
        if n == 0:
            continue
        fig.add_trace(go.Scatterpolar(
            r     = [1.0] * n,
            theta = [_az_to_polar(a) for a in hand_az[:n]],
            mode  = "markers",
            name  = f"{_clabel(cond)} — response",
            marker=dict(
                color  = CONDITION_COLORS[cond],
                size   = 9,
                opacity= 0.75,
                symbol = {"Congruent": "circle", "Incongruent": "square",
                          "AudioOnly": "triangle-up"}[cond],
                line   = dict(width=1, color="white"),
            ),
        ))

    # ── Target positions (all conditions share the same pool, plotted once) ──
    target_az_all = _floats(valid, "target_azimuth_deg")
    if target_az_all:
        fig.add_trace(go.Scatterpolar(
            r     = [1.12] * len(target_az_all),
            theta = [_az_to_polar(a) for a in target_az_all],
            mode  = "markers",
            name  = "Target (sound source)",
            marker=dict(color="black", size=6, opacity=0.40, symbol="star"),
        ))

    fig.update_layout(
        title=dict(text="C1 · Response Azimuth Distribution by Condition",
                   font=dict(size=13)),
        polar=dict(
            radialaxis=dict(
                visible      = False,
                range        = [0, 1.25],
            ),
            angularaxis=dict(
                direction    = "clockwise",
                rotation     = 90,           # 0° = top (North / forward)
                tickmode     = "array",
                tickvals     = [0, 45, 90, 135, 180, 225, 270, 315],
                ticktext     = ["0°\n(Front)", "45°", "90°\n(Right)",
                                "135°", "180°\n(Back)", "225°",
                                "270°\n(Left)", "315°"],
                tickfont     = dict(size=9),
            ),
            bgcolor = "rgba(245,245,245,0.5)",
        ),
        legend=dict(orientation="h", yanchor="bottom", y=-0.18, x=0.5,
                    xanchor="center", font=dict(size=9)),
        width=600, height=620,
        margin=dict(l=60, r=60, t=70, b=100),
    )

    output_dir.mkdir(parents=True, exist_ok=True)
    html_path = output_dir / "Z3_polar_responses.html"
    fig.write_html(str(html_path))
    print(f"    Saved: C1_polar_responses.html")

    try:
        fig.write_image(str(output_dir / "Z3_polar_responses.pdf"))
        fig.write_image(str(output_dir / "Z3_polar_responses.png"), scale=3)
        print(f"    Saved: C1_polar_responses.pdf / .png")
    except Exception as exc:
        print(f"    C1 static export skipped ({exc}). "
              f"Install kaleido ≥ 0.2 for PDF/PNG output.")


# ═══════════════════════════════════════════════════════════════════════════════
# C2 — Azimuth vs. Elevation Error (2-D scatter)
# ═══════════════════════════════════════════════════════════════════════════════

def plot_c2_az_el_error(trial_rows: list[dict], output_dir: Path) -> None:
    """C2: 2-D scatter of azimuth error vs. elevation error by condition."""
    _setup_style()
    kept = _retained(trial_rows)

    fig, axes = plt.subplots(
        1, 3,
        figsize=(COL_DOUBLE * 1.05, HEIGHT_STD),
        sharey=True, sharex=False,
    )
    fig.suptitle("C2 · Azimuth vs. Elevation Error by Condition", fontsize=TITLE)

    for ax, cond in zip(axes, CONDITION_ORDER):
        rows   = _cond_rows(kept, cond)
        az_err = _floats(rows, "first_azimuth_error_deg")
        el_err = _floats(rows, "first_elevation_error_deg")
        n      = min(len(az_err), len(el_err))
        if n:
            ax.scatter(az_err[:n], el_err[:n],
                       color=CONDITION_COLORS[cond], alpha=0.70, s=22,
                       marker=CONDITION_MARKERS[cond],
                       linewidths=0.4, edgecolors="white")
        ax.axhline(0, color="dimgray", linewidth=0.8, linestyle="--")
        ax.axvline(0, color="dimgray", linewidth=0.8, linestyle="--")
        ax.set_title(_clabel(cond), fontsize=LABEL)
        ax.set_xlabel("Azimuth Error (°)")

    axes[0].set_ylabel("Elevation Error (°)")
    plt.tight_layout()
    _save(fig, output_dir, "Z4_azimuth_vs_elevation_error")


# ═══════════════════════════════════════════════════════════════════════════════
# C3 — VBI vs. Response Time (exploratory scatter)
# ═══════════════════════════════════════════════════════════════════════════════

def plot_c3_vbi_vs_rt(summary_rows: list[dict], output_dir: Path, inferential_results: list[dict[str, Any]] | None = None) -> None:
    """C3: Participant-level median VBI vs. RT for Incongruent trials.

    This figure matches the exploratory participant-level regression reported in
    the inferential results table.
    """
    pairs = [
        (float(r["median_first_response_time_ms"]) / 1000, float(r["median_first_vbi"]))
        for r in summary_rows
        if r.get("condition") == "Incongruent"
        and r.get("median_first_response_time_ms") not in (None, "")
        and r.get("median_first_vbi") not in (None, "")
    ]
    if len(pairs) < 3:
        print("    C3: insufficient data — skipping.")
        return

    _setup_style()
    rts, vbis = map(np.array, zip(*pairs))
    color = CONDITION_COLORS["Incongruent"]

    fig, ax = plt.subplots(figsize=(COL_SINGLE, HEIGHT_STD))
    ax.scatter(rts, vbis, color=color, alpha=0.80, s=28,
               marker="s", linewidths=0.4, edgecolors="white", zorder=5)

    # OLS line
    coeffs = np.polyfit(rts, vbis, 1)
    x_fit  = np.linspace(rts.min(), rts.max(), 200)
    ax.plot(x_fit, np.polyval(coeffs, x_fit),
            color=color, linewidth=1.6, linestyle="-", alpha=0.85)


    ax.axhline(0, color="dimgray", linewidth=0.7, linestyle="--")
    ax.set_xlabel("Response Time (s)")
    ax.set_ylabel("Visual Bias Index (VBI)")
    ax.set_title("C3 · Participant-level VBI vs. Response Time\n(Incongruent — exploratory)")

    _save(fig, output_dir, "Z5_vbi_vs_rt")


# ═══════════════════════════════════════════════════════════════════════════════
# C4 — Angular Error Over Trial Order
# ═══════════════════════════════════════════════════════════════════════════════

def _smooth(x: np.ndarray, y: np.ndarray, frac: float = 0.45) -> tuple[np.ndarray, np.ndarray]:
    """Return (x_s, y_s) LOESS-smoothed arrays, falling back to a rolling mean."""
    if HAS_STATSMODELS and len(y) >= 6:
        smoothed = _lowess(y, x, frac=frac, it=1, return_sorted=True)
        return smoothed[:, 0], smoothed[:, 1]
    # Rolling mean fallback
    window = max(3, len(y) // 4)
    y_s = np.convolve(y, np.ones(window) / window, mode="valid")
    x_s = x[window // 2: window // 2 + len(y_s)]
    return x_s, y_s


def plot_c4_angular_error_trial_order(analysis_rows: list[dict], output_dir: Path) -> None:
    """C4: Angular error over trial order with LOESS smoother per condition."""
    _setup_style()
    fig, ax = plt.subplots(figsize=(COL_DOUBLE, HEIGHT_STD))

    for cond in CONDITION_ORDER:
        rows = sorted(
            [r for r in _cond_rows(analysis_rows, cond)
             if r.get("trial_order_idx") not in (None, "")
             and r.get("first_angular_error_deg") not in (None, "")],
            key=lambda r: float(r["trial_order_idx"]),
        )
        if not rows:
            continue
        x = np.array([float(r["trial_order_idx"]) for r in rows])
        y = np.array([float(r["first_angular_error_deg"]) for r in rows])
        ax.scatter(x, y, color=CONDITION_COLORS[cond], alpha=0.35, s=14,
                   marker=CONDITION_MARKERS[cond], zorder=3)
        x_s, y_s = _smooth(x, y)
        ax.plot(x_s, y_s, color=CONDITION_COLORS[cond], linewidth=1.8,
                label=_clabel(cond))

    ax.set_xlabel("Trial Order Index")
    ax.set_ylabel("Angular Error, Δσ (°)")
    ax.set_title("C4 · Angular Error Over Trial Order")
    ax.legend()
    _save(fig, output_dir, "Z6_angular_error_trial_order")


# ═══════════════════════════════════════════════════════════════════════════════
# C5 — Response Time Over Trial Order
# ═══════════════════════════════════════════════════════════════════════════════

def plot_c5_rt_trial_order(analysis_rows: list[dict], output_dir: Path) -> None:
    """C5: Response time (s) over trial order with LOESS smoother per condition."""
    _setup_style()
    fig, ax = plt.subplots(figsize=(COL_DOUBLE, HEIGHT_STD))

    for cond in CONDITION_ORDER:
        rows = sorted(
            [r for r in _cond_rows(analysis_rows, cond)
             if r.get("trial_order_idx") not in (None, "")
             and r.get("first_response_time_ms") not in (None, "")],
            key=lambda r: float(r["trial_order_idx"]),
        )
        if not rows:
            continue
        x = np.array([float(r["trial_order_idx"]) for r in rows])
        y = np.array([float(r["first_response_time_ms"]) / 1000 for r in rows])
        ax.scatter(x, y, color=CONDITION_COLORS[cond], alpha=0.35, s=14,
                   marker=CONDITION_MARKERS[cond], zorder=3)
        x_s, y_s = _smooth(x, y)
        ax.plot(x_s, y_s, color=CONDITION_COLORS[cond], linewidth=1.8,
                label=_clabel(cond))

    ax.set_xlabel("Trial Order Index")
    ax.set_ylabel("Response Time (s)")
    ax.set_title("C5 · Response Time Over Trial Order")
    ax.legend()
    _save(fig, output_dir, "Z7_rt_trial_order")


# ═══════════════════════════════════════════════════════════════════════════════
# C6 — Head–Decoy Distance Distribution (Incongruent only)
# ═══════════════════════════════════════════════════════════════════════════════

def plot_c6_head_decoy_distance(trial_rows: list[dict], output_dir: Path) -> None:
    """C6: Diagnostic histogram of head–decoy distance for Incongruent trials."""
    inc_rows = [
        r for r in trial_rows
        if r.get("condition") == "Incongruent"
        and not r.get("is_practice", False)
        and r.get("first_head_decoy_distance_deg") not in (None, "")
    ]
    if not inc_rows:
        print("    C6: no Incongruent trial data — skipping.")
        return

    _setup_style()
    distances = [float(r["first_head_decoy_distance_deg"]) for r in inc_rows]
    threshold = 30.0

    fig, ax = plt.subplots(figsize=(COL_SINGLE, HEIGHT_STD))
    bins = np.linspace(0, max(distances) + 5, 22)
    ax.hist(distances, bins=bins, color=CONDITION_COLORS["Incongruent"],
            alpha=0.65, edgecolor="white", label=f"Incongruent trials (n = {len(distances)})")
    ax.axvline(threshold, color="black", linewidth=1.3, linestyle="--",
               label=f"{int(threshold)}° historical reference")


    ax.set_xlabel("Head–Decoy Distance (°)")
    ax.set_ylabel("Trial Count")
    ax.set_title("C6 · Head–Decoy Distance\n(Incongruent trials; diagnostic)")
    ax.legend(fontsize=SMALL)
    _save(fig, output_dir, "Z8_head_decoy_distance")


# ═══════════════════════════════════════════════════════════════════════════════
# C7 — First vs. Final Angular Error by Condition
# ═══════════════════════════════════════════════════════════════════════════════

def plot_c7_first_vs_final(summary_rows: list[dict], output_dir: Path) -> None:
    """C7: Participant-level paired first-vs-final angular error by condition."""
    _setup_style()
    fig, axes = plt.subplots(1, 3, figsize=(COL_DOUBLE, HEIGHT_STD), sharey=True)
    fig.suptitle("First-vs-Final Angular Error by Condition", fontsize=TITLE)

    y_values: list[float] = []
    for row in summary_rows:
        first_val = _safe_float(row.get("median_first_angular_error_deg"))
        final_val = _safe_float(row.get("median_final_angular_error_deg"))
        if first_val is not None:
            y_values.append(first_val)
        if final_val is not None:
            y_values.append(final_val)

    y_max = max(y_values) if y_values else 1.0
    y_upper = max(10.0, y_max * 1.12)

    x_positions = [0, 1]
    x_labels = ["First", "Final"]

    for ax, cond in zip(axes, CONDITION_ORDER):
        cond_rows = [row for row in summary_rows if row.get("condition") == cond]
        paired: list[tuple[float, float]] = []
        for row in cond_rows:
            first_val = _safe_float(row.get("median_first_angular_error_deg"))
            final_val = _safe_float(row.get("median_final_angular_error_deg"))
            if first_val is None or final_val is None:
                continue
            paired.append((first_val, final_val))

        if paired:
            first_values = [pair[0] for pair in paired]
            final_values = [pair[1] for pair in paired]
            for first_val, final_val in paired:
                line_color = CONDITION_COLORS[cond] if final_val <= first_val else "dimgray"
                ax.plot(x_positions, [first_val, final_val], color=line_color, alpha=0.20, linewidth=0.8, zorder=2)

            ax.scatter(
                [x_positions[0]] * len(first_values),
                first_values,
                color=CONDITION_COLORS[cond],
                marker=CONDITION_MARKERS[cond],
                s=16,
                alpha=0.50,
                linewidths=0.4,
                edgecolors="white",
                zorder=4,
            )
            ax.scatter(
                [x_positions[1]] * len(final_values),
                final_values,
                color=CONDITION_COLORS[cond],
                marker=CONDITION_MARKERS[cond],
                s=16,
                alpha=0.50,
                linewidths=0.4,
                edgecolors="white",
                zorder=4,
            )

            median_first = float(np.median(first_values))
            median_final = float(np.median(final_values))
            ax.plot(x_positions, [median_first, median_final], color="black", linewidth=2.8, zorder=10)
            ax.scatter(x_positions, [median_first, median_final], color="black", s=36, zorder=11)

            stats_lines = [
                f"n = {len(paired)}",
                f"median: {median_first:.2f}° → {median_final:.2f}°",
            ]
            if HAS_SCIPY and len(paired) >= 2:
                t_result = _scipy_stats.ttest_rel(first_values, final_values)
                stats_lines.append(f"p = {_format_p_value(float(t_result.pvalue))}")
            _add_stats_box(ax, stats_lines, loc=(0.04, 0.96))

        ax.set_title(_clabel(cond), fontsize=LABEL)
        ax.set_xticks(x_positions)
        ax.set_xticklabels(x_labels)
        ax.set_xlim(-0.25, 1.25)
        ax.set_ylim(0, y_upper)
        ax.grid(axis="y", alpha=0.3)

    axes[0].set_ylabel("Participant-level Median Angular Error, Δσ (°)")
    plt.tight_layout()
    _save(fig, output_dir, "5_first_vs_final_angular_error")


# ═══════════════════════════════════════════════════════════════════════════════
# Orchestrator
# ═══════════════════════════════════════════════════════════════════════════════

def generate_all_figures(
    trial_rows:   list[dict[str, Any]],
    analysis_rows: list[dict[str, Any]],
    summary_rows: list[dict[str, Any]],
    output_dir:   Path,
) -> None:
    """Generate all publication figures.  Called from analyze_data.main()."""
    figures_dir = output_dir / "figures"
    figures_dir.mkdir(parents=True, exist_ok=True)

    bar = "=" * 62
    inferential_results = _load_inferential_results(output_dir)
    
    
    print(f"\n{bar}")
    print(f"{'GENERATING FIGURES':^62}")
    print(f"{bar}")
    print(f"  Output → {figures_dir}\n")

    steps: list[tuple[str, str, Any]] = [
        ("B1", "Angular Error by Condition",
            lambda: plot_b1_angular_error(analysis_rows, figures_dir, inferential_results)),
        ("B2", "VBI Distribution (Incongruent)",
            lambda: plot_b2_vbi_distribution(analysis_rows, figures_dir)),
        ("B3", "Response Time by Condition",
            lambda: plot_b3_response_time(analysis_rows, figures_dir, inferential_results)),
        ("B4", "Front-Back Confusion Rate",
            lambda: plot_b4_fbc_rate(analysis_rows, figures_dir, inferential_results)),
        ("B5", "Head–Hand Dissociation",
            lambda: plot_b5_dissociation(analysis_rows, summary_rows, figures_dir, inferential_results)),
        ("B6", "Incongruent Diagnostic Split",
         lambda: plot_b6_incongruent_bimodal(trial_rows, figures_dir, inferential_results)),
        ("C1", "Polar Response Plot (Plotly)",
         lambda: plot_c1_polar_responses(trial_rows, figures_dir)),
        ("C2", "Azimuth vs. Elevation Error",
         lambda: plot_c2_az_el_error(trial_rows, figures_dir)),
        ("C3", "VBI vs. RT — Exploratory",
            lambda: plot_c3_vbi_vs_rt(summary_rows, figures_dir, inferential_results)),
        ("C4", "Angular Error Over Trial Order",
            lambda: plot_c4_angular_error_trial_order(analysis_rows, figures_dir)),
        ("C5", "RT Over Trial Order",
            lambda: plot_c5_rt_trial_order(analysis_rows, figures_dir)),
        ("C6", "Head–Decoy Distance Diagnostic",
         lambda: plot_c6_head_decoy_distance(trial_rows, figures_dir)),
        ("C7", "First vs Final Angular Error",
         lambda: plot_c7_first_vs_final(summary_rows, figures_dir)),
    ]

    for fig_id, desc, fn in steps:
        print(f"  [{fig_id}] {desc} …")
        try:
            fn()
        except Exception as exc:
            print(f"    ⚠  {fig_id} failed: {exc}")

    print(f"\n{bar}")
    print(f"  Figure generation complete.")
    print(f"{bar}\n")


# ═══════════════════════════════════════════════════════════════════════════════
# Standalone entry point (reads from CSV files produced by analyze_data.py)
# ═══════════════════════════════════════════════════════════════════════════════

def _read_csv(path: Path) -> list[dict]:
    with path.open(newline="", encoding="utf-8") as fh:
        return list(csv.DictReader(fh))


def _parse_args() -> argparse.Namespace:
    p = argparse.ArgumentParser(
        description="Generate publication figures from analyze_data.py CSV outputs."
    )
    p.add_argument("--analysis-csv", "--lmm-csv", dest="analysis_csv", default="analysis_outputs/lmm_trial_data.csv")
    p.add_argument("--trial-csv",   default="analysis_outputs/trial_level_processed.csv")
    p.add_argument("--summary-csv", default="analysis_outputs/participant_condition_summary.csv")
    p.add_argument("--output-dir",  default="analysis_outputs")
    return p.parse_args()


if __name__ == "__main__":
    args       = _parse_args()
    analysis_rows = _read_csv(Path(args.analysis_csv))
    trial_rows = _read_csv(Path(args.trial_csv))
    summary    = _read_csv(Path(args.summary_csv))

    for row in analysis_rows:
        for key in ("trial_success", "hit_on_first_attempt", "first_is_fbc", "final_is_fbc"):
            if key in row:
                row[key] = _as_bool(row.get(key))

    # When reading from CSV, booleans arrive as strings — normalise them.
    for row in trial_rows:
        for key in ("is_practice", "retain_for_main_analysis", "retain_for_unfiltered_analysis",
                    "participant_excluded", "missing_data",
                    "rt_too_fast", "rt_slow_outlier",
                    "exclude_for_rt", "exclude_for_alignment"):
            row[key] = _as_bool(row.get(key))

    generate_all_figures(trial_rows, analysis_rows, summary, Path(args.output_dir))
