# M12 — Statistical and numerical kernels RED closure (RS501)

## Verified baseline frontier

| Family | Measured run | Independent verification | Workloads | Raw samples |
| --- | --- | --- | ---: | ---: |
| Quantiles | RS495 | RS496 | 9 | 189 |
| Streaming moments | RS497 | RS498 | 6 | 126 |
| Finite numerical kernels | RS499 | [RS500](https://github.com/aihallot/dw.tools.math/commit/588544a335975d7a223e65fe165eca479f036469) | 6 | 126 |

Each verification is a delivered first-pass result with two negative controls, three startup observations and retained input and binary identity checks. Total: 21 workload definitions and 441 raw observations. They are distinct host/protocol observations, not one pooled comparison. The three historical measurement graphs and checkout scopes remain pinned. No fresh measurements are required for closure.

## Candidate hypotheses and order

1. **Finite single-query quantile selection.** First experiment in GREEN: retain existing materialization, validation order, probability/index and interpolation semantics; compare bounded order-statistic selection against full sorting on the same isolated graph. Preserve the exact existing sort path for small samples and ambiguous mixed signed zeros; use a deterministic bounded partition algorithm with a full-sort fallback on exhausted work. Keep Type7 and NearestRank, exact rational overloads, finite intermediate refusals and caller enumeration/disposal unchanged. Include repeated queries, sorted/reversed data, equal values, mixed zero bits, endpoints, rank boundaries, extreme values and adversarial partition inputs. Do not integrate a candidate in the measurement run.
2. **Repeated queries.** Compare independent calls against one sorted copy plus repeated rank/interpolation evaluation in the benchmark only. This is a distinct operation contract; do not silently introduce a public batch API or reuse mutable caller input across calls. Determine a measured disposition and record whether a separate API design is justified.
3. **Exact quantiles and generic math.** Preserve the exact bit-budgeted rational oracle and refusal order. Evaluate or explicitly dispose of selection for expensive comparisons and shared generic kernels independently; do not equate exact and approximate contracts or introduce generic dispatch without evidence.
4. **Streaming moments merging.** Compare a bounded experimental merge of independent partial summaries against ordered streaming and the integer sufficient-statistics reference. Record order sensitivity, finite intermediate overflow, state/provenance limitations, checkpoint version, error and allocation. A merge is not a replacement for same-order Add or existing checkpoint semantics. No public merge API or altered algorithm ID is authorized by this RED closure.
5. **Numerical access and SIMD.** Investigate direct contiguous indexed/span access and allocation reduction in matrix outputs while preserving immutability and checks. Elementwise SIMD is a separate candidate from reductions: retain scalar accumulation order and finite checks; a reordered SIMD/TensorPrimitives dot or product must not replace the existing ordered contract. Measure and explicitly dispose of these alternatives against the scalar reference, including cancellation, signed zero, overflow, shape and work budgets. Retain the existing independently qualified LU/QR/spectrum boundary unless a specific candidate warrants its own measured qualification.

## Experiment acceptance discipline

For a same-contract candidate, use at least three alternating process pairs, identical SDK, host, workload/corpus and build graph, fixed warmups and measured batches, raw timings, allocations, source/assembly identities and independently checked results. The historical medians are context, not the concurrent control. Before each experiment, pin target and ordinary-case workloads, the exact oracle corpus, resource bounds and decision thresholds. Default bounded threshold follows RS486: at least 25% median allocation reduction or at least 20% median paired latency reduction on a declared target, no allocation increase and latency ratio at most 1.15 on target and declared ordinary same-contract workloads. Retain zero-allocation cases as zero. Non-equivalent operations (batch queries and merge) require separately declared workloads and semantics, not a direct speedup claim. Correct but ineligible is a successful rejected experiment; correctness, identity and resource violations fail. Independently verify the retained experiment before any production integration. No universal performance or new API claim.

Advance only native C02 RED to done and GREEN to ready; canonical lifecycle reconciliation awaits the delivered RS501 receipt. No production or test change, replay, rebuild, package publication, or new Discovery exposure.
