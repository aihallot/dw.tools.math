# M12 — Operation-specific streaming moments error budget (RS461)

[RS460 result](https://github.com/aihallot/dw.tools.math/commit/e0e061327652b5ac457bdcbf9a8f0a414b23fbc0) and [report](https://github.com/aihallot/dw.tools.math/blob/e0e061327652b5ac457bdcbf9a8f0a414b23fbc0/.aura/workflow/reports/RS460/attempt-001.json): first-pass, five canonical IR fixtures, ten digests, three IR refusal controls and three exact replay keys in both dependency contexts, no differences. [Ledger](../../engineering/m12-ir-replay-evidence-rs460.json).

## Finite qualification contract

Reuse the existing compatibility verifier, retaining both existing modes. Load the exact retained RS440 Statistics DLL with the repaired RS458 Quantities dependency; all 294 tracked input identities (two explicitly admitted changes) and nine selected retained artifact hashes must hold before and after the observation. No rebuild, restore, production source change or publication. The statistics source has not changed within these pinned inputs.

The admitted corpus comprises nine sequences of 257 observations with origins 0 and +/-2^40, dyadic scales 2^-10, 1 and 2^10, and deterministic deviations (i*37 mod 19)-9. Each input is exactly representable in binary64. Use independent integer sums and sums of squares, and recover the returned binary64 values as exact dyadic fractions from IEEE bits. Compare absolute errors by integer cross multiplication, not a second floating-point Welford implementation.

| Output | Absolute error budget for this corpus |
| --- | --- |
| Mean, zero origin | scale * 2^-40 |
| Mean, shifted origin | max(2^-12, scale * 2^-40) |
| Population variance | scale^2 * 2^-38 |
| Sample variance | scale^2 * 2^-38 |

The mean shifted-origin floor is one binary64 spacing at magnitude 2^40; the variance budget is scale-specific and does not depend on the large offset. These are newly declared bounded qualification thresholds, not universal error guarantees or public runtime tolerance settings. Emit each observed exact absolute error and each budget; require all 27 comparisons to pass. At the 128-observation boundary restore a checkpoint and require identical final state bits and public output bits for identical input order on the same runtime.

Check six atomic Add refusals: NaN, positive infinity, negative infinity, finite centered overflow, finite second-moment overflow, and exhausted observation count. Check two invalid constructor bounds (0 and 1,000,001); do not change the one-million observation cap or existing exception categories. An empty result has no numeric fields. A successful bounded stream must retain its exact count and explicitly approximate precision kind. No assertion about every possible magnitude, ordering, underflow or conditioning scenario. Other numerical operations need their own scoped budgets; no global epsilon, complete API accounting or GREEN closure.
