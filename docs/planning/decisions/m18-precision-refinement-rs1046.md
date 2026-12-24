# RS1046 — M18 bounded precision research refinement

Authority ff349bde1f78becbad7b0e27137695f3bb3badc0. M15-W01-C03 and M17-W02-C02 done. M17-W02-C03 not-ready; M13 remains blocked. No second active hierarchy or provider admission.

## Retained research

- M7-W01-C01: M7-W01-C01 research spike complete by a documented provider-deferral decision with three review triggers, not by delivery of an arbitrary-precision or interval engine. Existing Math exact and binary64 contracts remain admitted; M7-W01-C02 remains planned.
  Evidence: docs/planning/decisions/m7-w01-c01.md, docs/planning/decisions/m7-w01-c01-provider-screen.md, docs/planning/ValidateM7PrecisionAdmission.cs, docs/planning/evidence/M7-W01-C01-T1-qualified.json, docs/planning/decisions/m7-w01-c01-t2.md, docs/distribution/m7-precision-interval-deferral.md, docs/planning/ValidateM7PrecisionBoundary.cs, docs/planning/evidence/M7-W01-C01-T2-qualified.json
- M7-W01-C02: C02 research spike complete through explicit tensor-provider deferral and three owner-gated review triggers. Current Math matrix/array contracts remain; next size-L DAG/PlotModel C03 needs splitting before readiness.
  Evidence: docs/planning/decisions/m7-w01-c02.md, docs/planning/decisions/m7-w01-c02-provider-screen.md, docs/planning/ValidateM7TensorAdmission.cs, docs/planning/evidence/M7-W01-C02-T1-qualified.json, docs/planning/decisions/m7-w01-c02-t2.md, docs/distribution/m7-tensor-shape-deferral.md, docs/planning/ValidateM7TensorBoundary.cs, docs/planning/evidence/M7-W01-C02-T2-qualified.json

## Existing source candidates (Git blob pins)

- `src/projects/dw.quantities/ExactDecimalFormatter.cs` — `c059fecef9dc088d3fed0f3c4c17c65d16172b3a`
- `src/projects/dw.quantities/ExactRational.cs` — `fc9161f534bef09e8796c6fb1ae49e1a8c3b4b7c`
- `src/projects/dw.quantities/ExactRationalBudget.cs` — `8cf5af610b4bc17ad2491de2d17a47085f4cbbb1`
- `src/projects/dw.quantities/ExactRationalWireCodec.cs` — `6cb3e23efd2cead9ff9671dca06eb42f25e65658`
- `src/projects/dw.quantities/TemperatureInterval.cs` — `02c2b34a576a06a44fb16ed65ca5c1a3077cead5`
- `src/projects/dw.tools.math.ir/IrMatrix.cs` — `04fd7787abe4f9bd29597c2f7f091cc6370c24a0`
- `src/projects/dw.tools.math.numerics/RationalBinary64Conversion.cs` — `bf6a99ba6dab823cd3370a517c9d965ba04cc826`
- `src/projects/dw.tools.math.statistics/ConfidenceIntervalStatistics64.cs` — `1a57bcbf84afe233d23c403579561e8a72b25bff`
- `src/projects/dw.tools.math.symbolics/SymbolicRationalCancellationBridge.cs` — `8a0ee0c78656693c65669371c4124a517f38e2b8`
- `src/projects/dw.tools.math.temporal/InstantInterval.cs` — `8d585673f008b14d78a46c888c15414f9ab5d374`

## Bounded question and observation design

BCL-first: compare BigInteger exact rational arithmetic, decimal finite scale and binary64/Complex approximation; inspect generic math constraints and actual SDK 11.0.1xx availability. Independent literal oracles: 1/3 nonrepresentable at finite decimal scale; 1/8 exact; decimal maximum plus one overflow; complex (3+4i)(3-4i)=25; binary64 0.1+0.2 differs from exact 3/10; interval enclosure must not be claimed without directed rounding proof. Bound integer operands to 256 bits, at most 32 cases, no external package installation, tensor/provider implementation or publication. Observation successor must pin exact source/test paths and executable C# command, SDK, license/rights and cost; retain all M7 deferrals until owner disposition. No claim of actual runtime availability from this document. MATH-XR-010 remains ready for owner relay, no transmission observed.
