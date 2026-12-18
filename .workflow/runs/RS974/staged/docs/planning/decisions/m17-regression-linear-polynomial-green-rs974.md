# RS974 — Bounded multiple and polynomial regression GREEN

RS973 succeeded at 5587c407910d5d932e0f9e17a0df39718a2b59c1, first allocated attempt: six local net11 package candidates, two independent package-only consumers, unchanged lock fingerprints, 313 retained tests, no publication, zero warnings and zero boundary violations. Dependency and package qualification preceded the fit implementation.

Implement the RS968 contract with two public Statistics types: RegressionStatistics64 and RegressionFitResult64. Multiple fit has an explicit leading intercept choice; polynomial fit uses ascending ordinary monomials with the intercept and degrees 1 through 3. Accept only 2–16 rows, one or more predictors, at most 16 resulting columns and rows >= columns; finite matching responses and finite relative threshold in (0, 1e-6]. Shape and nonfinite source refusals precede factorization. The result is a sealed immutable class with an internal constructor and ImmutableArray<double> coefficients.

Use the existing Numerics full-Q FactorQr and Solve leading square R, compensated finite projection and residual accumulation reused from DescriptiveStatistics64. No normal equations, duplicated solver or provider. Factor, solve, expansion and nonfinite intermediate refusals throw ArithmeticException without partial result. The reported observed QR threshold derives from the existing factorization. Residual sum of squares is evaluated against the original design. No certified general error, exact rank, inference, weighting or extrapolation claim.

Ten focused product tests cover independent multiple, quadratic, noisy and cubic oracles, intercept-free fit, immutable output, 16-dimensional boundary, duplicate and near-dependent columns, invalid source/shape/threshold and overflow refusals. The three retained C01/C02 compiled roster tests account for exactly 41 public types; historical 29- and 39-type ledgers and all Discovery source pins remain unchanged. The new types receive no Discovery admission from this GREEN run. Retain the prior six-package evidence as a source-graph qualification, not a package qualification of this new implementation. No feed publication or version change.

GREEN remains active; logistic and resampling are still pending. VERIFY remains not-ready. All HOLDs preserved. Local compilation and validation are required before claiming implementation success. Roadmap 0.1.641.

## Same-run correction

Allocated attempt 1 compiled the product and passed all ten new tests; 241 of 242 selected Statistics tests passed. The retained estimation observation still asserted the historical 39-type roster. This correction reconciles that exact count to 41 and explicitly checks both regression types, while retaining all existing assertions. The distribution roster log is corrected to reflect its already-passing 41-type assertion. No product implementation or historical ledger changes; preserve the failed attempt and rerun the same validation scope.
