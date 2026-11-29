# M12 — Measured modernization RED readiness (RS477)

[RS476 delivered result](https://github.com/aihallot/dw.tools.math/commit/346f9f1ad1cb25e6d3a6d2fcaa5c84eec0282271) closed native M12-W01 on its first allocated attempt after one preselection identifier correction. Preserve that failure lineage. RS477 reconciles the work package receipt and targets native readiness of M12-W02, C01, its task and RED only. Canonical W02 remains planned until the readiness receipt is delivered.

## First bounded RED responsibility

Reuse the actual integrated [RS343 span parsing delta](m8-w02-c02-exact-rational-span-integration-rs343.md) and inspect `src/projects/dw.quantities/ExactRational.cs` (arithmetic, comparison, ParseInvariant and ParseInvariantDecimal) and `ExactRationalBudget.cs` (raw-intermediate Add/Multiply and scaling). Do not repeat the already integrated span concatenation or weaken raw-intermediate budgets. The historical `docs/engineering/ProbeM8W02ExactRationalSpanModernization.cs` is a two-SDK Windows historical qualification, not an automatically reusable current recipe.

The first active RED slice must establish an independent BCL BigInteger exact oracle and round-trip/refusal fixtures against the actual current source, before changes. Reuse the existing isolated net11 laboratory and retained input identities where applicable. Start with a small bounded operand corpus and explicit long-operand cases; report current allocation and timing measurements separately, with warmup, multiple process observations, exact SDK, host and measurement limits. Refine the exact executable command and paths before the next measured slice. Do not alter production code, rebuild a published candidate, or claim an optimization from the historical results. Stop if the baseline or oracle fails; no broadened acceptance or full-suite repetition.

M12-W02-C01 acceptance continues to require pathological length/allocation evidence, independent rational and round-trip checks, exact legacy error/replay equality and justified changes only. All other modernization phases remain not-ready. M13 full API accounting and M11 publication remain separate.
