# M14 C02 — Exact half-open instant intervals GREEN (RS804)

RS803 delivered at `fb9b1a79be4633fc4039e8701894708ddcdf3d4f`, attempt 002, executor 0.1.82, after one allocated compilation failure corrected in the staged calendar source. The [durable receipt](../../../.aura/workflow/reports/RS803/attempt-002.json) attests 18 passing tests, no boundary violations and correction source attempt 1. GREEN remains active, roadmap 0.1.473.

Implement the bounded interval contract selected by RS797, without introducing a generic unbounded interval-set engine. InstantInterval is a sealed immutable record with explicit TemporalInstant endpoints, half-open membership, equal endpoints admitted as structural empty labels, and reversed/null endpoints refused. Reuse TemporalInstant.CompareTo, including scale and exact scalar admission; no endpoint subtraction or elapsed duration construction is necessary, even for wide admitted endpoints.

Intersect, Union and Difference return IReadOnlyList<InstantInterval>, with read-only nonempty results and zero-length empty results. This is the selected bounded result shape: at most two ordered nonempty segments, touching union merges, disjoint union is never a hull, empty labels are ignored by set operations. No arbitrary enumeration input, mutable output, implicit conversion, provider or clock.

Six new focused tests cover frozen independent R01–R15, including fractional and half-open membership, reversed/null refusal, equal-label semantics, symmetric intersection/union and difference direction. Additional controls cover wide admitted endpoints and read-only results. Replay the 18 preceding temporal tests unchanged. These are planned tests until local delivery. No project, lock, existing production type, Discovery, plan or registry change.

Next: explicit physical bridge boundary, actual civil/calendar/interval compiler qualification and independent C02 acceptance reconciliation. No C03/C04, publication or other milestone movement.
