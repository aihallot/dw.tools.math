# RS1076 — Dispose bounded M18 Frobenius candidate cost evidence

Baseline `fc774f9be8bb1aa720439b7edac5e06fc80b8228`: RS1075 succeeded on its first attempt, executor 0.1.85, without correction, boundary violation or lifecycle movement. Its durable report contains 62/62 passing focused tests, including the three candidate tests and all 59 retained identities from RS1074. The 166 retained CSR/CSC observation rows and both RED markers are unchanged. The two prospective public FrobeniusNorm() signatures remain absent. The candidate matched the 64 masks and 128 independent shape references, literal CSR/CSC, sign/scale and transpose, two overflow refusals and two ownership witnesses. The exact scoped source continuity is 880 files.

## Measured candidate costs and bounded work

All 80 candidate records are checked against the exact runtime header, 38 allocation rows, 38 work rows and three summary/reference/refusal markers. All 190 synchronous per-thread allocation samples on prebuilt immutable matrices are zero bytes (19 cases, dense and sparse, five calls after three warmups). Observed runtime is .NET 11.0.1, X64, AppContext.TargetFrameworkName .NETCoreApp,Version=v8.0 (host-context marker, not the test assembly target). The CLI test target is net11.0. Matrix construction, assertions, formatting, logging and exception paths are excluded from the measurement.

Let N be dense rows*columns or sparse NonZeroCount, with N <= 4096. Exact executed work:

| Scale | Scale visits | Sum visits | Ratio/square/accumulation steps | Sqrt | Final product | Auxiliary collections |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Zero | N | 0 | 0 | 0 | 0 | 0 |
| Positive | N | N | N | 1 | 1 | 0 |

The maximum is 8192 stored-value visits and 4096 ratio-square-accumulation steps, O(1) ancillary scalar storage. Dense traverses its stored zeros; sparse does not visit implicit zeros. Auxiliary collection count is zero by inspection; executed visit counters are not CPU instructions, timings or total hardware resource measurements. The candidate uses dense At with row/column arithmetic; it does not establish costs for the future direct immutable span path.

## Proposed subsequent production acceptance

The successful-call allocation target is now a **proposed zero-byte ceiling per sample** for each of the same 38 direction/case pairs on the observed X64 .NET 11.0.1 runtime, not an already qualified production property or universal runtime guarantee. The scalar two-pass algorithm is expected to require no allocation-bearing adapter, boxing, delegate, collection, copy, materialization, provider or dense conversion. The GREEN readiness review must inspect shared accumulation reuse, choose one compatible scalar responsibility, bind the exact two prospective signatures and preserve the existing constructors, capacity and finite-result policy of RS1072. Actual production calls must independently measure the same 19 cases, three warmups and five samples; check every sample and separately verify phase visits, ownership, replay and frozen numerical/refusal witnesses. If the measured scope, architecture or runtime changes, or any production sample exceeds zero, return for separate disposition rather than silently relaxing the ceiling. No byte ceiling for exception creation; overflow is refused without partial result. No CPU-time, universal precision or enlarged matrix-capacity claim.

## Scope

Documentary disposition only; no source or test mutation, no lifecycle transition, no release, API registration, Discovery or provider admission. T2 remains in progress, RED done, GREEN and VERIFY not-ready, larger-shape obligation and all unrelated HOLDs unchanged. The existing RS1075 source continuity validator is reused; no duplicate source-tree algorithm. Replay the exact retained 62-test gate. Later GREEN-readiness documentation must bind this decision and its durable proof before admission.
