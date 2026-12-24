# M17-W01-C03 — Independent regression and resampling references (RS978)

## Authority and scope

RS977 closed GREEN at 9e52272dc30e09ebe6f0caad51408a08b1bc6837, first allocated attempt, executor 0.1.83, 343 tests passed. Durable result: [attempt](../../../.aura/workflow/reports/RS977/attempt-001.json); [preparation proof](../../../.workflow/runs/RS977/preparation-proof.json). Activate independent VERIFY only. Production source, dependency locks, package publication, Discovery admission and all HOLD states are unchanged.

## Independent fixtures

The test class [M17RegressionResamplingReferenceVerifyTests](../../../tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingReferenceVerifyTests.cs) uses literal designs and analytic or retained exact references rather than another call to the fit or random implementation.

| Fixture | Independent reference |
| --- | --- |
| Nonorthogonal multiple | Coefficients (2, 3, -4), orthogonal residual (1, -1, -1, 1), SSE 4 |
| No-intercept multiple | Coefficients (2, -1), orthogonal residual (3, -1, -1), SSE 11 |
| Cubic | Coefficients (1, -2, 1, 2), fourth-difference residual (1, -4, 6, -4, 1), SSE 70 |
| Symmetric logistic | Three groups with success proportions 1/4, 1/2, 3/4; coefficients (0, ln 3) |
| Two-predictor logistic | Four groups with probabilities 1/4, 1/2, 1/2, 3/4; coefficients (-ln 3, ln 3, ln 3) |
| No-intercept logistic | Predictor 2, success proportion 3/4, coefficient (ln 3)/2 |
| Bootstrap and paired mapping | Retained M9W01C01 seed-zero bound-three residues (1, 0, 1, 1, 1); identical index selection across both columns |
| Nonzero checkpoint | Fourth frozen word f88bb8a8724c81ec modulo five = 4; start position 3, end 4 |
| Two permutations | First seed-zero word odd, second even; descending two-element swaps give (0, 1), (1, 0) |

The regression construction checks design-column orthogonality and literal response reconstruction before comparing coefficients, residuals and SSE. The logistic fixtures use group odds for the analytic optimum, then independently recompute the likelihood and score from returned coefficients. Tolerances are test acceptance thresholds, not certified numerical error bounds. The index checks use frozen words/residues with exact assertions on ordering, provenance and draw accounting.

## Qualification

The run retains the 343 previously selected controls and adds nine tests. The canonical backlog command now also includes the three GREEN statistics classes and the already qualified temporal-statistics consumer command. The source-graph, native-roadmap parity, planning render, pinned authority and whitespace validations remain selected. Local qualification remains pending.

Independent invariants, refusals and replay, current package-only consumer qualification (RS973 predates the fit additions), and API/Discovery disposition remain open. No model selection, causal inference, external policy, elevated admission or release is claimed.
