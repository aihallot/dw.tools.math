# M14 C01 — Bounded temporal Observation closure (RS793)

RS792 delivered at `ec7d2bf9c90a40fcf2bd06c12d786b4b6062bc79`, attempt 001, first-pass success, executor 0.1.82. The exact [Question](m14-temporal-provider-contract-question-rs784.md) and [observation protocol](m14-temporal-observation-protocol-rs785.md) now have a finite evidence set. This closure concerns Observation, not provider admission, implementation, registry, release or distribution. Roadmap revision 0.1.466 closes M14-W01-C01-T1-B and readies M14-W01-C01-T1-C only.

## Durable evidence ledger

| Run | Successful attempt | First pass | Observed boundary |
| --- | ---: | --- | --- |
| [RS786](../../../.aura/workflow/reports/RS786/attempt-002.json) | 2 | failure (allocated) | Lexical inventory of 687 paths (529 C# and 158 authorities); no semantic completeness claim. |
| [RS787](../../../.aura/workflow/reports/RS787/attempt-001.json) | 1 | failure (pre-attempt) | 30 BCL oracle rows, zero mismatches; raw leap-second parsing is informational. |
| [RS788](../../../.aura/workflow/reports/RS788/attempt-001.json) | 1 | success | 6 physical/nominal + 102 retained kinematics/financial tests; explicit -1 and 1/3 second T09 controls. |
| [RS789](../../../.aura/workflow/reports/RS789/attempt-001.json) | 1 | success | Exact signed 810390-byte NodaTime archive, Apache-2.0, candidate assets and signature verification exit 0. |
| [RS790](../../../.aura/workflow/reports/RS790/attempt-002.json) | 2 | failure (allocated) | One direct package, no dependencies, net8.0 selected, two isolated caches, byte-identical locked replay and audit. |
| [RS791](../../../.aura/workflow/reports/RS791/attempt-001.json) | 1 | success | 32 non-zone NodaTime rows, zero mismatches; native nanosecond precision and explicit BCL conversion loss. |
| [RS792](../../../.aura/workflow/reports/RS792/attempt-001.json) | 1 | success | 46 NodaTime zone rows, zero mismatches; synthetic and Brussels 2024, fixed-offset contrast, strict refusal and explicit mapping. |

Exact result commits and preparation proofs:

- RS786: `8d06a0c344cbbcae11ac393ce3b2d534ba435463`; [preparation proof](../../../.workflow/runs/RS786/preparation-proof.json), [scope record](m14-temporal-source-inventory-rs786.md).
- RS787: `5e8d7bcf03b7dbe9dd3f37d6b74ca220db2f6ac7`; [preparation proof](../../../.workflow/runs/RS787/preparation-proof.json), [scope record](m14-bcl-temporal-observation-rs787.md).
- RS788: `f79bcc7c9619ba41a496883bfa1e54ee328131df`; [preparation proof](../../../.workflow/runs/RS788/preparation-proof.json), [scope record](m14-temporal-retained-regressions-rs788.md).
- RS789: `f9f078589c4d190996085e981b6f0c47693540f7`; [preparation proof](../../../.workflow/runs/RS789/preparation-proof.json), [scope record](m14-nodatime-candidate-custody-rs789.md).
- RS790: `33ffcb1130f39fcf2294028ac99feeac6116e454`; [preparation proof](../../../.workflow/runs/RS790/preparation-proof.json), [scope record](m14-nodatime-isolated-restore-rs790.md).
- RS791: `fff0e900696445c6d9401d219e8335567eb0c0fb`; [preparation proof](../../../.workflow/runs/RS791/preparation-proof.json), [scope record](m14-nodatime-runtime-oracles-rs791.md).
- RS792: `ec7d2bf9c90a40fcf2bd06c12d786b4b6062bc79`; [preparation proof](../../../.workflow/runs/RS792/preparation-proof.json), [scope record](m14-nodatime-zone-oracles-rs792.md).

The aggregate is 108 successful literal observations (30 BCL + 32 NodaTime non-zone + 46 NodaTime zone) and a separate 108 retained regression tests. These are row/test execution counts, not 216 distinct mathematical contracts or universal coverage. No mutation-boundary violations in the seven successful reports. Runtime observations used .NET 11.0.1 on Windows X64; SDK 11.0.101.

## Evidence-bound disposition for Decision

| Topic | Evidence and limits |
| --- | --- |
| Physical and financial time (T09) | Existing nonnegative exact physical Duration and typed zero/bridge stay unchanged; signed temporal differences are distinct. DateOnly and explicit financial day-count conventions stay separate. |
| Instants, Gregorian dates, periods, offsets (T01–T04) | BCL and NodaTime both exercised bounded independent rows. A month is not a fixed elapsed interval; offset identity is distinct from instant equality and named-zone identity. |
| Precision (T05) | BCL ticks are 100 ns; NodaTime native precision is 1 ns. A native 1 ns to DateTimeOffset round trip loses 1 ns. No implicit rounding, adapter or Math loss policy admitted. |
| Zone mapping (T06) | BCL synthetic rule observations; NodaTime synthetic and named Europe/Brussels transitions in 2024 only. Strict skip/ambiguity refusal and explicit earlier/later resolution passed; native lenient behavior is observation, not default policy. |
| Ranges (T07) | Candidate-specific date, instant, offset and duration limits observed; no widened public range or overflow conversion contract. |
| Leap/time scale (T08) | Raw parsers refused the tested leap literal on the observed runtime. UTC-like epoch conversion does not establish leap fidelity or TAI; unsupported scales remain deferred/refused by a future explicit contract, not implemented here. |
| Clock, TimeOnly, calendars, portability | No standalone TimeOnly/TimeProvider/clock adapter qualification, broader calendar/zone matrix, OS-rule or cross-platform guarantees. Pure computation must not acquire ambient time/zone. Defer these unqualified scopes explicitly in Decision rather than claim coverage. |

## Candidate identity and next boundary

NodaTime 3.3.7 archive SHA-256 `19a0721939061e86911c01efb044a148d5ad40558fe46fe5fd02bf5baf81d243`, selected net8.0 DLL SHA-256 `65ac20e37ed7c2dcd058588ffa36d50ad26ea22a25eb46c416f7b7a6021867ac`, isolated lock SHA-256 `414be04465c2c633728aa22f2de7e087b853e7d211a7600fe6dc266a48e912b3`; TZDB `2026f` (mapping 49). Exact loaded assembly identity and dependency-free audited restore are supported by RS789–RS792. Archive custody is local ignored storage, not a shared or backed-up distribution and not a production dependency. The signed archive's raw digest and NuGet content hash are distinct; RS790 corrects their independent verification.

Decision must compare BCL/exact-only, isolated NodaTime-backed adapter and deferred admission. It must define provider-neutral ownership, explicit ranges/resolution/loss/refusal and versioned zone authority; retain physical and financial contracts; explicitly defer unsupported time scales, clock acquisition, calendar/zone coverage and portability outside the measured scope. No provider type in a public contract; no source, project/lock, Discovery, publication or M13/M15/M16 gate changes in this run. Any admitted provider integration requires a later independently controlled implementation/qualification, not inference from this closure.
