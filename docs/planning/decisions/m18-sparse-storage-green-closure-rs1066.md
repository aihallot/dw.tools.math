# M18 bounded CSR/CSC GREEN closure — RS1066

## Authority and decision

Close only M18-W01-C03-T1-G following durable RS1065 attempt 1 (first-pass success, executor 0.1.85, result commit `080b5c8c299495fc32e235a08b68442a0e8564ae`). RED stays done. T1, C03 and W01 stay in progress. T1 VERIFY remains not-ready; no other state transition is admitted.

Evidence: `.aura/workflow/reports/RS1065/attempt-001.json`, `.workflow/runs/RS1065/preparation-proof.json`, RS1058 exact decomposition, RS1061 RED closure, RS1062 candidate observation, RS1063 cost disposition, RS1064 GREEN readiness and RS1065 GREEN implementation. The exact four compiled public signatures, direct production calls, frozen independent witnesses, malformed/budget refusals, ownership, replay and retained M3 matrix contracts passed. The focused run observed 31/31 tests; the historical compiled-absence test is retained as RED evidence and deliberately not rerun after implementation.

## Production allocation and traversal

The durable evidence contains two exact 82-row observation sequences: candidate and production, each with runtime and summary rows, 32 direction allocation rows, 16 retained context allocation rows and 32 phase-work rows. Five samples per allocation row after three warmups: 160 production-direction samples, 160 candidate-direction samples, 160 context samples in total. Eight shapes cover literal, extreme, empty/full 1x4096, 4096x1 and 64x64. Observed .NET 11.0.1 X64; preserve the host-reported TFM marker separately from the net11.0 project target.

| Direction | Candidate maximum (bytes) | Production maximum (bytes) | RS1063 ceiling (bytes) | Headroom (bytes) |
| --- | ---: | ---: | ---: | ---: |
| CSR import | 163952 | 163928 | 164864 | 936 |
| CSR export | 65784 | 65712 | 66568 | 856 |
| CSC import | 180360 | 180336 | 181272 | 936 |
| CSC export | 82192 | 82120 | 82976 | 856 |

All 160 production samples respect the RS1063 per-shape allocation ceilings. Every import is 24 bytes below its candidate counterpart and every export 72 bytes below. These differences are observed evidence, not revised ceilings or a new general performance promise. Exact phase visits match the accepted recipes for each direction and shape, including zero copies; retain the RS1063 bounds and the no-dense-intermediate/no-sort/no-provider disposition. No elapsed-time, other-runtime or unbounded claim is made.

## Source and gate continuity

The historical 874-file authority, two retained extensions, one authorized production modification and one authorized GREEN test addition yield 877 files; RS1066 introduces no source or test mutation. Reuse the RS1065 exact source validator and the unchanged focused production/candidate/retained M3 suite. The RS1066 structural validator reconciles the durable observation rows and whole native/product planning delta; unchanged original C03 requirements and all HOLDs remain binding.

VERIFY must be separately admitted, with explicit independent verification, actual public metadata inventory and Discovery disposition. No API registry, AgentCallable, BrokerReady, provider, wider capacity, external demand, C02, C04, C05 or T2–T5 admission is implied by GREEN closure.
