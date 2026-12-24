# M12 — Scoped numerical budget, precision and refusal vocabulary (RS464)

[RS463 result](https://github.com/aihallot/dw.tools.math/commit/f15a495f7a75f99be4192d76743397bbc3ecd7e9) and [report](https://github.com/aihallot/dw.tools.math/blob/f15a495f7a75f99be4192d76743397bbc3ecd7e9/.aura/workflow/reports/RS463/attempt-001.json) establish a first-pass result on DWF 0.1.82. The [exact observation ledger](../../engineering/m12-linear-algebra-budget-evidence-rs463.json) preserves all 17 emitted markers: six solve/LU cases, six QR cases, three 2x2 spectrum cases, the refusal summary and overall summary. Each solve also checks its LU reconstruction. The 294 inputs, two admitted deltas and ten retained artifacts were authenticated; no rebuild or publication occurred.

## Shared vocabulary (documentation, not a new API)

| Term | Meaning and scope |
| --- | --- |
| Exact result | Mathematical value preserved by the admitted operation; independent of representation. Resource refusal can occur even if the reduced answer is small or zero. |
| Rounded / approximate result | Explicitly lossy representation or numerical method; success does not imply mathematical exactness. Preserve existing operation-specific precision and status contracts. |
| Resource budget | Limit on admitted input, intermediate, dimension or observation count, not a numerical error tolerance. |
| Numerical error budget | Operation-specific measured error, metric, scale and acceptance bound on a declared corpus. Distinguish absolute error, normalized component error, reported relative residual, reconstruction and orthogonality. |
| Threshold | Runtime decision policy for pivot/rank admission, distinct from independent qualification error bounds. |
| Typed refusal | Operation-specific rejected result with no admitted partial numeric value on the qualified paths. Preserve reason; distinguish invalid-request exceptions. |
| Atomicity | No partial result or state mutation in the particular refusal contracts qualified by the relevant tests, not a blanket guarantee. |
| Evidence | Independent oracle, inputs, actual observations, pinned identities and durable report; a passing finite corpus is not a universal stability, accuracy or completeness proof. |

## Qualified contract inventory

| Operation | Runtime contract / refusal | Qualification criterion and provenance |
| --- | --- | --- |
| Exact rational Multiply and Add | Check raw intermediate magnitude before reduction; retain conservative preflight and existing exceptions. | [RS456](m12-multiply-budget-green-rs456.md) and [RS458](m12-add-budget-green-rs458.md); each has 7,776 independent bounded comparisons. No epsilon or silent cancellation. |
| StreamingMoments64 | Maximum 1,000,000 observations; empty result has no numeric fields; selected Add refusals atomic. | [RS461](m12-streaming-moments-budget-rs461.md): 9 streams, 27 independent error checks; mean bound scale * 2^-40 (shifted-origin floor 2^-12), variance bound scale^2 * 2^-38; nine checkpoint comparisons. |
| Rational to binary64 | Exact or Rounded on admission, Underflow / Overflow / BudgetExceeded on tested refusals; 4096-bit operand gate. | [RS462](m12-binary64-conversion-budget-rs462.md): nearest ties to even, exact absolute error, 20 finite expected-bit fixtures and nine typed refusals. |
| Matrix conversion | RequireExact versus AllowRounded; rejected matrix exposes neither partial matrix nor final maximum error. | [RS462](m12-binary64-conversion-budget-rs462.md): four controls with explicit rounding count and maximum absolute error when admitted. |
| Solve and LU | 16-dimensional cap; default relative threshold 1e-12 and permitted maximum 1e-6; tested Solve refusals Singular, BudgetExceeded, NonFiniteIntermediate. | [RS463](m12-linear-algebra-budget-rs463.md): six cases each; forward component, independently normalized residual, separately reported residuals and scaled LU reconstruction bound 2^-40. |
| QR | Existing dimension/rank policies; tested refusals RankDeficient and BudgetExceeded. | [RS463](m12-linear-algebra-budget-rs463.md): six cases; scaled reconstruction and orthogonality component bounds 2^-40. |
| 2x2 spectrum | Not a full SVD; tested NonFiniteIntermediate refusal. | [RS463](m12-linear-algebra-budget-rs463.md): three diagonal spectra; normalized singular values and condition ratio absolute error bound 2^-40. |

RS463 uses scales 2^-100, 1 and 2^100. The reported relative residual is not an induced matrix infinity norm. The eight typed refusals, three exceptions and two explicit threshold controls are distinct; lower explicit thresholds do not change the default. No global epsilon, universal error guarantee, additional production API, wider numerical family, new Discovery admission or distribution permission is implied.

This slice reconciles evidence and terminology only. Stable business-facing alias compatibility, admitted Discovery consistency and current operational documentation remain open; GREEN is not closed. Complete API accounting stays at M13-W01-C02 and M11 distribution is independent.
