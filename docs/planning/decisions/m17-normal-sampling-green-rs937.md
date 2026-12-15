# Bounded normal sampling GREEN (RS937)

RS936 delivered 151 tests first pass under executor 0.1.83. Retain all HOLDs.

Use RS924 Box-Muller with open first uniform (high52+0.5)*2^-52 and half-open second high53 uniform. Two raw words, one transform evaluation, no spare or retry. Separate explicit budgets, preflight before drawing. Counter or projection refusal retains consumed words. No evaluation-domain truncation; finite-grid transform is approximate and runtime-specific replay only. Independent frozen raw-word reference and checkpoint controls staged. No admission. Local qualification pending.
