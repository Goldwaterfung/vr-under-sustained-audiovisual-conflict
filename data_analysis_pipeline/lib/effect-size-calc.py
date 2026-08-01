import numpy as np
from scipy.stats import f, ncf
from scipy.optimize import brentq

# 1. Define the study parameters
alpha = 0.05
power_target = 0.80
N = 20
k = 3 # Number of conditions (Congruent, Incongruent, Audio-only)

# G*Power defaults for repeated measures
corr = 0.5     # Correlation among repeated measures
epsilon = 1.0  # Nonsphericity correction (assumes perfect sphericity)

# 2. Calculate Degrees of Freedom
df_num = k - 1
df_den = (N - 1) * (k - 1)

# 3. Find the critical F-value
# ppf is the Percent Point Function (inverse of CDF)
f_crit = f.ppf(1 - alpha, df_num, df_den)

# 4. Define a function to isolate the Non-Centrality Parameter (lambda)
def power_difference(ncp):
    """
    Calculates the statistical power for a given non-centrality parameter (ncp)
    and returns the difference from our target power (0.80).
    """
    # Power is the probability of exceeding the critical F-value on a non-central F-distribution
    calc_power = 1 - ncf.cdf(f_crit, df_num, df_den, ncp)
    return calc_power - power_target

# Find the root (where the difference is 0) to get the exact NCP needed for 80% power
# We search between 0.001 and 100, which covers standard effect sizes
ncp_solution = brentq(power_difference, 0.001, 100)

# 5. Convert the NCP to Cohen's f
# The G*Power formula for the non-centrality parameter in this specific test is:
# lambda = f^2 * N * (k / (1 - corr)) * epsilon
f_squared = ncp_solution / (N * (k / (1 - corr)) * epsilon)
cohens_f = np.sqrt(f_squared)

# 6. Output the results
print(f"Degrees of Freedom: Numerator = {df_num}, Denominator = {df_den}")
print(f"Critical F-value: {f_crit:.4f}")
print(f"Target Power: {power_target}")
print(f"Non-Centrality Parameter (lambda): {ncp_solution:.4f}")
print("-" * 30)
print(f"Calculated Cohen's f: {cohens_f:.4f}")