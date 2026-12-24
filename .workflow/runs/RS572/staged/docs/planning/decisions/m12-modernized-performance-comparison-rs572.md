# M12 C04 GREEN — retained modernization performance comparison (RS572)

RS571 delivered the full net11.0 solution regression: 24 projects, 2755 passing tests, no failures or skips, compared with 2722 historical RS419 tests. This is a functional baseline, not a new performance measurement.

The selected admitted workload comparisons below are projected from durable measurement and independent verification receipts. Timing is median paired candidate/baseline, not the ratio of separate medians; allocation is bytes per operation. The four isolated candidate protocols are not cumulative end-to-end measurements; the JSON comparison uses retained integrated binaries. Do not pool ratios, multiply improvements, generalize to other workloads or infer new timing from the regression.

| Workload | Measurement / verification | Timing ratio | Baseline bytes/op | Candidate bytes/op |
| --- | --- | ---: | ---: | ---: |
| binary64-decode-dyadic-long | RS486 / RS487 | 0.682173 | 528 | 456 |
| exact-shuffled-rank | RS506 / RS507 | 0.127360 | 131168 | 131168 |
| exact-shuffled-type7 | RS506 / RS507 | 0.111393 | 131168 | 131168 |
| exact-repeated-type7 | RS506 / RS507 | 0.098516 | 131168 | 131168 |
| exact-long-bits-rank | RS506 / RS507 | 0.269699 | 12250864 | 1993440 |
| numerical-dot-long | RS514 / RS515 | 0.426617 | 0 | 0 |
| numerical-matrix-vector | RS514 / RS515 | 0.546836 | 1144 | 1144 |
| numerical-matrix-product-budget | RS514 / RS515 | 0.558310 | 16512 | 16512 |
| numerical-matrix-add | RS518 / RS519 | 0.380794 | 65664 | 32856 |
| numerical-matrix-vector | RS518 / RS519 | 0.875801 | 1144 | 592 |
| numerical-matrix-product-budget | RS518 / RS519 | 0.670410 | 16512 | 8280 |
| scalar | RS554 / RS555 | 0.644905 | 1072 | 688 |
| historical-corpus | RS554 / RS555 | 0.655590 | 1890.1333333333334 | 1060.8 |

The exact binary64 decoder, exact quantile selection, contiguous numerical access, immutable output allocation and source-generated canonical JSON encoder remain the five admitted improvements. The rejected rational cross-cancellation, span parsing and comparison, finite single-query selection, Generic Math, streaming moments merge, elementwise SIMD and union representation remain unintegrated; grouped quantile queries remain design-only. Preserve ordered numerical semantics, record IR and existing public boundaries. Some non-target workload ratios were above one; admission used the predeclared safety and materiality gates, not universal improvement.

The full historical workload sets, raw samples, failure lineage and independent recomputation remain in their original evidence; this is a selected comparison, not a replacement or independent remeasurement. The benchmark laboratory coverage limitations from RS453 remain unchanged. No production modification, package publication or new compatibility guarantee. Package/source identity, public API and Discovery qualification remain pending; GREEN remains in progress.
