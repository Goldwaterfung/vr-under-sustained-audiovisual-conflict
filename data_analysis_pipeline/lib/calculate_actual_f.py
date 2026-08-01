import pandas as pd
import numpy as np
from scipy.stats import f
import pingouin as pg


def calculate_anova(csv_path, dv=None):
    print(f"Loading data from {csv_path}...")
    df = pd.read_csv(csv_path)

    # Filter out excluded participants
    df = df[df["participant_excluded"] == False]

    participants = df["analysis_participant_id"].unique()
    num_participants = len(participants)
    print(f"Number of participants included: {num_participants}")

    if num_participants < 2:
        print("Not enough participants to run ANOVA.")
        return

    # Determine Dependent Variable (DV) column to use for ANOVA
    # Prefer final median angular error column if present.
    preferred_dvs = [
        "median_final_angular_error_deg",
        "median_angular_error_deg",
        "median_first_angular_error_deg",
    ]

    if dv is None:
        for cand in preferred_dvs:
            if cand in df.columns:
                dv = cand
                break

    if dv is None:
        # Fall back to any numeric column containing 'median' and 'angular'
        candidates = [c for c in df.columns if "median" in c and "angular" in c]
        if candidates:
            dv = candidates[0]

    if dv is None:
        raise ValueError(
            "No suitable dependent variable found. Provide `dv=` or include a column like 'median_final_angular_error_deg'."
        )

    print(f"Using dependent variable: {dv}")
    # Within-subject Factor: condition
    # Subject: analysis_participant_id

    # Check for missing values
    if df[dv].isnull().any():
        print(f"Warning: Missing values detected in {dv}. Dropping rows with incomplete data.")
        df = df.dropna(subset=[dv])

    try:
        # Using pingouin for RM ANOVA as it provides sphericity corrections (Greenhouse-Geisser)
        res = pg.rm_anova(
            data=df,
            dv=dv,
            within="condition",
            subject="analysis_participant_id",
            detailed=True,
            correction="auto",
        )

        print("\n" + "=" * 60)
        print("ONE-WAY REPEATED MEASURES ANOVA RESULTS (via Pingouin)")
        print("=" * 60)
        print(res.to_string(index=False))

        # Extract values for reporting
        # In Pingouin 0.6.x, underscores are often used instead of hyphens
        cond_row = res[res["Source"] == "condition"].iloc[0]
        error_row = res[res["Source"] == "Error"].iloc[0]

        # Use .get() or check columns to handle both p-unc and p_unc variations
        cols = res.columns
        p_unc_col = "p_unc" if "p_unc" in cols else "p-unc"
        p_gg_col = "p_GGCorr" if "p_GGCorr" in cols else "p-GGCorr"

        f_stat = cond_row["F"]
        p_unc = cond_row[p_unc_col]
        df_num = cond_row["DF"]
        df_den = error_row["DF"]

        # Check if correction was applied
        has_correction = p_gg_col in cond_row and not pd.isna(cond_row[p_gg_col])
        p_val = cond_row[p_gg_col] if has_correction else p_unc
        epsilon = cond_row["eps"] if "eps" in cond_row else 1.0

        print("-" * 60)
        print(f"Degrees of Freedom: F({int(df_num)}, {int(df_den)})")
        print(f"F-statistic: {f_stat:.4f}")
        print(f"p-value (uncorrected): {p_unc:.6f}")

        if has_correction:
            print(f"p-value (GG corrected): {p_val:.6f} (Epsilon: {epsilon:.4f})")
        else:
            print("Sphericity assumed (no GG correction needed or applied).")

        # Calculate dynamic Critical F-value for alpha = 0.05
        alpha = 0.05
        critical_f = f.ppf(1 - alpha, df_num, df_den)
        print(f"Critical F-value (α={alpha}): {critical_f:.4f}")

        if f_stat > critical_f:
            print("\nRESULT: The calculated F-statistic EXCEEDS the critical value.")
            print(
                f"The effect of condition is statistically significant (p < {alpha})."
            )
        else:
            print(
                f"\nRESULT: The calculated F-statistic does NOT reach the critical value (p >= {alpha})."
            )

    except Exception as e:
        print(f"Error calculating ANOVA: {e}")
        import traceback

        traceback.print_exc()


if __name__ == "__main__":
    calculate_anova("analysis_outputs/participant_condition_summary.csv")
