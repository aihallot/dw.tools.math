# M14 W02 C03 — Independent irregular-series VERIFY (RS915)

RS914 delivered calendar-window verification at `bebcb759d8df7301e82a985f9c256474416a5c13`, attempt 001, first-pass success, executor 0.1.82: 26 identities, 366 independently checked daily windows and 75 passing tests. VERIFY remains in progress.

Stage the 28 distinct frozen identities S01–S08 and IS01–IS20. Distinguish exact timestamp assignment, finite unweighted statistics, absent empty-bucket statistics, observed zero, exclusion and duplicates/nonfinite/order/budget/null refusal. Preserve atomicity and read-only snapshots, explicit replay and the 4096 limits, including unequal DST-derived window lengths without an added zone dependency.

The independent grid covers 108 combinations of rational-coordinate starts, widths, gaps and sample phases, totaling 432 buckets. Expected membership uses integer inequalities on common thirds-of-a-second coordinates, never the product interval membership implementation. Expected count, sum, mean, extrema and population/sample variance use integer moments (n*sum(x²)-sum(x)²), with a small absolute binary64 tolerance on the bounded grid; no production statistics engine is invoked by the oracle. This is bounded evidence, not a universal numerical accuracy theorem.

Retain the historical bridge/API/lock controls and original descriptive statistics tests. Local execution pending. Final compiled API/Discovery disposition and VERIFY closure remain open, with C04 and other HOLDs unchanged. No provider, registry or distribution admission. Roadmap 0.1.582.
