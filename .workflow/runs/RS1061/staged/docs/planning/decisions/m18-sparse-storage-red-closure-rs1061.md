# RS1061 — Close bounded M18 sparse storage RED

## Durable evidence and lifecycle

Baseline ce7ce87d658ecec3937d1facf77d508e28b2db9f. RS1060 attempt 1 succeeded on its first invocation, executor 0.1.85; the six preparation validations and two focused validations passed with no boundary violation. The focused run reports 25/25 tests: eight M18 RED witnesses and 17 retained M3 matrix tests. All four candidate operations are absent in the compiled type; independent literal, exhaustive 682-mask, finite-bit, maximum shape and 58 refusal witnesses and retained coordinate observations passed. These witnesses specify the future operations; they do not prove an unimplemented import/export or its ownership and refusal behavior.

Close only M18-W01-C03-T1-R in both plans. C03 and T1 remain in progress. T1-G/T1-V, T2-T5, C02, C04, C05 and all external HOLDs remain unchanged. Preserve requirements, M3 references and the frozen test source. No production, dependency, Discovery, capacity or public API admission.

## Bounded traversal decision for the separate GREEN gate

Retain the RS1058 exact signatures, finite-value and shape validation policy, immutable coordinate representation and canonical compressed ordering. Let r and c be positive dimensions, n the nonzero count. r*c <= 4096, n <= r*c, major+1 <= 4097. Validate shape and all array lengths before entry scans; validate offsets, bounds, strictly increasing minor indices and finite nonzero values before materializing any successful matrix. Refuse without result; no dense storage, provider, normalization or widening.

- CSR import: validate offsets and entries in row-major segments; append the admitted coordinates in that already canonical order. Reuse retained finite shape/value authority; no redundant coordinate sort is needed if the private construction path already guarantees the same invariants.
- CSC import: validate column segments and count row occupancies; prefix counts and scatter by row while visiting columns in increasing order. Row-major output is canonical, with increasing columns per row. Bound scratch by row count plus one; no dense matrix or unbounded sort.
- CSR export: count row occupancies, prefix offsets and fill arrays in retained row-major order. CSC export: count column occupancies, prefix offsets and scatter while visiting rows in increasing order. Each compressed export uses fresh immutable snapshots. Keep cursors separate from published offsets.
- For each direction account for at most a constant number of full entry or coordinate scans and major/minor prefix/cursor scans. Before GREEN admission, instrument the candidate to record explicit phase counts (offset checks, entries checked, counts, prefix steps, scatter writes, copies). No sort, hidden repeated per-entry searches, or r*c scan. Derive and check exact per-phase ceilings; total linear work O(r+c+n), independent of coefficient magnitude. Refusal checks must not traverse over-cap arrays.
- The conservative compressed payload ceiling remains 65540 logical bytes: 4*4097 + 12*4096; it is not managed allocation. ImmutableArray materialization, object headers, coordinate records and scratch have separate costs.

## Separate pre-GREEN observation

Prepare a bounded test-only candidate observation, not a production implementation or new API. Keep the independent RED fixtures unchanged. Reuse the retained coordinate authority and compare candidate arrays/coordinates to the frozen independent witnesses. Locally observe all four candidate directions, including empty and full 1x4096 and 4096x1, 64x64 and literal 3x4; exercise malformed and over-cap refusal. Warm up before synchronous per-thread GC.GetAllocatedBytesForCurrentThread sampling (input creation outside measured sections, consume result, report at least five samples per case and observed min/max), and count actual phase visits for maximum-size cases. Record observed SDK/runtime/architecture, scope and sample counts; distinguish prototype costs from retained production and future GREEN costs. Compare the retained coordinate Create and explicit ToDense only as context, not as evidence of absent operations. No wall-clock threshold or universal claim. Derive a justified finite allocation ceiling from measured candidate costs and explicit logical/scratch budgets, including any immutable-copy overhead; rerun on actual GREEN and fail closed or refine if exceeded. A separate durable disposition is required before GREEN readiness. No candidate measurements have been executed or asserted by this closure.

## Local closure checks

Require RS1060 durable success, exact one-leaf transition, full native/product semantic parity, regenerated planning, historical stationarity including all source and tests, retained focused fixture and unchanged M13 source delta. No full-suite or external work.
