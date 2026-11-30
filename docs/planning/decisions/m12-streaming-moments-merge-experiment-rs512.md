# M12 — Bounded streaming moments merge experiment (RS512)

[RS511](https://github.com/aihallot/dw.tools.math/commit/88c014adac62eac7082a66a7b8c9b33dcd1b1386) independently verified the ordered Generic Math candidate rejection: no material target benefit. Keep the current scalar kernels. Preserve the independently verified exact quantile integration and both pinned reference reports; the 44 benchmark inputs permit only the already admitted exact source delta.

## Separate operation contract

Measure one end-to-end operation over a stable finite array, either the current ordered Add sequence or independently accumulated contiguous partials combined by a private shifted-moment merge. Partition boundaries are floor(i*n/k), k=min(requested partitions,n), 1..8. Partials use actual StreamingMoments64 instances; no forged state or public merge entry point. Use the left origin, compute the relative mean difference from origins and offsets, update the centered mean and add the between-group second moment. Check all arithmetic intermediates for finite values, count budget and nonnegative M2; empty is identity and singleton mean retains signed zero. Cross-term overflow is a conservative refusal, not proof that every mathematically finite result is representable. Inputs and partials remain unchanged. No concurrent execution, no merge into existing Add, no bitwise equivalence claim, no checkpoint interchange or changed algorithm identifier. Existing checkpoints are structural replay state, not merge provenance; derived private summaries are not serialized as them.

Independent corpus: seven lengths (1, 2, 7, 32, 257, 4096, 65536), four deterministic patterns (integer offsets, shifted dyadic offsets, reversed shifted offsets, constant), three partition counts (1, 4, 8): 84 cases and 252 results (ordered, forward merge, reverse merge order). Reference uses integer sufficient statistics, with the RS497 mean tolerances (1e-10 or 0.00025 for shifted), variance abs 1e-15 plus rel 1e-11, exact count and nullable result shape. Preserve each result, reference inputs, digest and counts of differing forward/reverse and forward/ordered result bits. Single partition must agree bitwise. Eight controls cover empty/signed singleton identity, count budget, origin-difference overflow, square overflow, weighted cross-term overflow, partial immutability and existing checkpoint replay. Run the existing moments and quantile self-tests. Separate operation contract permits numerical-order differences; no direct same-order speedup claim.

| Workload | Sample size | Partitions | Operations/batch |
| --- | ---: | ---: | ---: |
| merge-small-four | 32 | 4 | 128 |
| merge-pattern-four | 4096 | 4 | 16 |
| merge-long-eight | 65536 | 8 | 2 |
| merge-shifted-four | 4096 | 4 | 16 |
| merge-shifted-reverse-four | 4096 | 4 | 16 |
| merge-uneven-four | 257 | 4 | 32 |

One isolated locked audited net11 Release binary, two modes in six alternating processes, three warmups and seven measured batches: 252 raw observations. Both modes include accumulation and result creation; candidate includes partial allocation, snapshot and merge, not precomputed summaries. For this separate end-to-end design interest gate, target is merge-long-eight. Require at least 25% median allocation reduction or 20% median paired latency reduction on target, no median allocation increase and ratio at most 1.15 on target and other five workloads. Correct but ineligible is successful; retain order sensitivity and error evidence regardless. Aggregate measurement limit 180 seconds, report limit 1 MiB. Independent retained verification precedes any disposition. No claim about parallel performance, public API, production change or publication.
