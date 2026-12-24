# Bounded regression and resampling RED observation (RS967)

RS966 delivered 256 tests first pass at `2ffc7a72f035e314a89ab6b22625c9fdaf7ca945`: 224 Statistics, 14 Scientific, 14 Analysis and four Numerics. Activate C03 RED only.

Freeze eight source and project pins and six analytic/replay reference families in the independent RED ledger. Multiple fit uses an orthogonal intercept/two-predictor design; polynomial fit uses five distinct abscissae and an exact quadratic; logistic fit uses two mixed-outcome groups with analytic log odds and vanishing score; bootstrap and permutation fixtures enumerate all small ordered outcomes; the replay fixture maps the already published seed-zero raw words to modulo-two indices. Five observation tests check these candidates and the existing bounded draw/checkpoint surface. The references do not certify new regression or resampling APIs.

The observed dependency graph is Statistics -> quantities, Numerics -> IR -> quantities, and Analysis independent. Reuse rather than duplicate QR, but decide the dependency or placement explicitly in RED before implementation. Exact fit API shape, separation/rank/iteration refusal, sample/raw budgets and error controls remain open. No production mutation, new provider dependency, publication or Discovery admission. All HOLDs preserved. Roadmap 0.1.634; local qualification pending.
