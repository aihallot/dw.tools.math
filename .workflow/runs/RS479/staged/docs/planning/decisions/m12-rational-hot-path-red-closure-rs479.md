# M12 — Rational hot-path RED closure and candidate decision (RS479)

[RS478 result](https://github.com/aihallot/dw.tools.math/commit/d40470daa9df75a15d857ea0864e95d2971aab06) succeeded first-pass under DWF 0.1.82. The [ledger](../../engineering/m12-rational-hot-path-evidence-rs478.json) projects its actual focused result. Independently verify the retained raw report, its input and binary identities, all eight workload summaries and startup observations without a new measurement or production change. Reject altered sample and report-digest controls. RED closure and GREEN readiness depend on this verification.

| Workload | Median ns/op | Median allocated bytes/op |
| --- | ---: | ---: |
| rational-product-small | 95.60 | 0 |
| rational-product-cross-cancel | 3517.19 | 1152 |
| rational-product-long | 39526.56 | 3296 |
| rational-compare-long | 36085.16 | 1664 |
| rational-parse-small | 1039.84 | 72 |
| rational-parse-decimal-long | 73473.44 | 4352 |
| rational-parse-fraction-long | 56334.38 | 3080 |
| rational-parse-mixed-long | 53534.38 | 4512 |

These are observations of one host and protocol, not general performance guarantees. Small multiplication has zero measured allocation and must retain a fast path. First test cross-cancellation of numerator/other denominator before multiplication for unbudgeted ExactRational only; the long reciprocal case allocates 1152 bytes/op. Preserve the exact normalized result, default zero, signs, divide/comparison/parsing behavior and all explicit raw-intermediate budget rules. Do not modify ExactRationalBudget or infer faster ordinary long multiplication: additional GCD work may regress it.

Compare isolated baseline and candidate on the same current SDK/host and fixed protocol, with independent exact and refusal oracles, including ordinary non-cancelling and small cases. Before implementation, choose and document a bounded material-gain and non-regression rule accounting for measurement dispersion. Discard an unjustified candidate. Other parsing, comparison and conversion opportunities remain to be evaluated or explicitly disposed; the RS343 span concatenation is already integrated. No full acceptance, optimization, production build change, package publication or new API claim.
