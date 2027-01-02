# RS1096 — Bounded envelope observation admission proposal

Baseline eb2d80906b878e2a9307a959cbbbf9365a20da59. RS1094–1095 established documentary reference fit. This proposal consolidates the next decision; it does not authorize or execute numerical observation.

## Proposed local observation

Reuse existing temporal and numerics assemblies and existing test infrastructure; no production API or provider changes. Compare exact independent rational witnesses with PointResampling64.Linear on the 160-frame/3-knot case and 4096-frame/256-knot case. Use global knots for full and split calls. Check observed/interpolated provenance, bracket endpoints, missing values, exact dyadic values and independently rounded non-dyadic gain. Compare binary64 gain bits across full/split calls. For gain times 0.5 use exact rational output reference; for crossfade use separate exact rational reference and report absolute error, without assuming bitwise equality to exact-rounded output.

Proposed maximum observation corpus: two workloads, each full and split (160: 96/63/1; 4096: sixteen blocks of 256), plus separate invalid controls for 4097 frames, 257 knots, missing endpoints, duplicate/disordered knots, nonfinite/out-of-range gains and empty interval. Distinguish existing API refusals from proposed caller-policy checks; no new caller implementation admitted. Cancellation/reset remain outside the existing synchronous API; do not claim qualification. Measure allocated bytes and elapsed time per full/split invocation after one warm-up, three measured repetitions, report environment and observed maxima only. No latency SLA or tolerance promotion.

## Decision boundary

Request explicit authority for this bounded local observation only, including any temporary C# harness and retained evidence under DWF. No RED/GREEN, package publication, dependency change or production renderer. Acquisition remains a separate consumer gate. If authority is absent, retain documentary fit and do not execute. Preserve all HOLDs, DEFER, T3–T5, C02 and M19. No plan transition.
