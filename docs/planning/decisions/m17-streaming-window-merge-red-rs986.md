# M17 W01 C04 — Count windows and merge RED refinement (RS986)

RS985 delivered 394 focused tests first pass at 586e058d2e1181f5a13e20db2ac1ebb4a2800743. Preserve RS984 and RS985 references.

## Count windows
Select an explicit fixed width 1..4096 and observation budget width..1,000,000. A window is the last width admitted observations in arrival order, with no timestamps, padding or implicit missingness. No result until full. Reuse DescriptiveStatistics64.Analyze on an ordered candidate window; retain a bounded ring and recompute rather than introduce unstable inverse moment updates. Validate finite input and candidate aggregates before committing; arithmetic or budget refusal leaves the prior window and count unchanged. Return immutable existing FiniteDescriptiveStatistics64 results, including absent singleton sample variance. Cost O(width) per full update, storage O(width); no constant-time or performance claim. Preserve temporal window contracts.

## Merge
RS513 rejected the separate sequential merge performance candidate. Preserve StreamingMoments64 ordered Add and snapshot v1 unchanged; no public merge on that type, no parallel speed claim. Candidate separate pure combination of finite moment results for disjoint caller-asserted partitions, not a replay checkpoint. Explicit combined count budget 1..1,000,000; empty identity; count-weighted mean and centered second moment using population variance times count and between-partition correction. Require finite nonnegative variances, coherent nullable shape and finite intermediates; refuse overflow, inconsistent singleton or empty shape and exceeded budget without partial output. No proof of disjointness or bitwise equivalence across partition order. Exact rational small-sample oracle and existing descriptive kernel observations precede API admission. This is a new bounded correctness-only candidate, not reversal of RS513 performance disposition. Public API shape and finite error tolerances remain RED work.

Next refine finite Markov process and replay, then reconcile precise API and refusal contracts before GREEN. No production mutation or HOLD lift.
