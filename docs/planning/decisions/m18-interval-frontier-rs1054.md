# RS1054 — Refine the bounded M18 interval frontier

## Evidence and scope

Baseline `055788ae892cae342996b7a219040633e43c067a`: RS1053 succeeded on its first attempt with zero boundary violations, C01 and C01-T1 done in both plans, zero pending run, and retained 663 passing tests from the six test groups. See `.aura/workflow/reports/RS1053/attempt-001.json`, `.workflow/runs/RS1053/preparation-proof.json` and `docs/planning/decisions/m18-precision-closure-rs1053.md`. This is a source and planning review, not a new numerical qualification or runtime observation.

Reviewed source/authority blobs at the baseline:
- `src/projects/dw.quantities/ExactRational.cs` — `fc9161f534bef09e8796c6fb1ae49e1a8c3b4b7c`
- `src/projects/dw.quantities/ExactRationalBudget.cs` — `8cf5af610b4bc17ad2491de2d17a47085f4cbbb1`
- `src/projects/dw.quantities/ExactBinaryNumber.cs` — `bf69261ea8b612ef4b7d077121f3a6742e31e0b5`
- `src/projects/dw.tools.math.numerics/RationalBinary64Conversion.cs` — `bf6a99ba6dab823cd3370a517c9d965ba04cc826`
- `src/projects/dw.quantities/TemperatureInterval.cs` — `02c2b34a576a06a44fb16ed65ca5c1a3077cead5`
- `src/projects/dw.tools.math.temporal/InstantInterval.cs` — `8d585673f008b14d78a46c888c15414f9ab5d374`
- `src/projects/dw.tools.math.statistics/ConfidenceIntervalStatistics64.cs` — `1a57bcbf84afe233d23c403579561e8a72b25bff`
- `docs/distribution/m7-precision-interval-deferral.md` — `168dddf4dff57246de2d88962104ac811e546992`

## Reuse and remaining gap

| Existing contract | What it provides | What it does not establish |
|---|---|---|
| ExactRational / ExactRationalBudget | Exact normalized ratios and comparisons; bounded Add, Multiply, RoundToInteger and exact Int64 scale conversion | Unbudgeted operators are not a resource policy; the budget helpers do not constitute a complete interval algebra |
| ExactBinaryNumber | Exact finite binary64 decoding, rejects nonfinite inputs | No outward rounding or operation-level enclosure |
| RationalBinary64Conversion | Nearest/ties-even exact-to-binary64 conversion, exact absolute error on accepted results, 4096-bit operand cap; underflow, overflow and budget refusal yield no value | No explicit directed mode; underflow that would round to zero is a refusal, not an enclosure. ExactMatrixBinary64Conversion is atomic and depends on this same scalar conversion |
| TemperatureInterval | Signed temperature difference in kelvin | Not a pair of enclosing endpoints |
| InstantInterval | Exact half-open temporal set operations on compatible scales | Not a closed numeric interval or rounded arithmetic |
| ConfidenceIntervalStatistics64 | Nominal confidence interval for independent normal observations with known variance; bounded finite inputs/evaluations | Not a deterministic inclusion guarantee or physical uncertainty model |

The historical M7 witness that adjacent doubles enclose 1/10 only establishes inclusion for that constant. A candidate for **finite rational endpoint conversion** could reuse exact binary decoding, compare the nearest finite result to the original rational, and select the needed adjacent double where finite. That is a conditional design alternative, not a delivered contract. Nearest-result refusal, especially nonzero underflow to zero or overflow at the largest finite endpoint, cannot be silently reinterpreted as success. Do not copy the existing rounding engine or conflate integer/decimal rounding with binary64 direction.

## Consumer and owner gate disposition

The inspected canonical C02 requirement is a future capability statement, not an identified caller or a measured inability of the current APIs. The retained M7 T2 decision and RS1052/RS1053 C01 decisions provide no accepted distinct consumer of a new interval contract; no such requirement is identified in the inspected canonical interval-related requirements and external dependencies. This is a bounded repository evidence review, not a claim that no external consumer exists. Preserve the existing exact and finite binary64 contracts.

All three M7 review triggers remain necessary: named consuming operation with finite bounds, failure and distinguishable precision objective; qualified candidate provenance, rights, target/runtime, offline reproduction, rollback and resource cost; per-operation independent oracles, explicit outward rounding and refusal plus a source-free consumer. Separate explicit owner acceptance is required before public API or provider admission. No trigger is waived by a BCL-only alternative.

**Disposition: retain deferral.** C02 and its RED/GREEN/Verify stay planned/not-ready. Do not freeze a production test or enlarge the public API without a distinct accepted gap. C03 dependency on C02 is not bypassed. All M13–M17 HOLDs and M7 tensor deferral remain intact.

## Conditional re-entry, not readiness

If a named gap arrives, first consider a single conversion operation with finite rational endpoints and explicit closed containment. Freeze independent BigInteger cross-multiplication references: exact singleton 1/8; positive and negative 1/10 adjacent binary64 bounds; nonzero values around zero/subnormal boundaries; exact maximum finite and out-of-finite-range refusal; reversed endpoints, zero-crossing divisor if division is subsequently admitted, nonfinite source refusal, pre-cancellation and bit/work budgets. Verify endpoint order, containment, no hidden fallback, no partial result, and each rounding direction. Existing exact conversion tests must remain unchanged. No general interval arithmetic, transcendental error, relative error certificate, variable-precision provider, tensor, GPU, measurement covariance or Discovery admission follows.

A future readiness decision must pin the actual test class, source ownership, finite scope and executable C# test command after owner review. The present run validates the unchanged product graph, source stationarity and documentary planning parity only; no new tests or provider packages are claimed.
