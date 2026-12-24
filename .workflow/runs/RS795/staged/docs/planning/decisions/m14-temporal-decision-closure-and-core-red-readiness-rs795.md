# M14 C01 — Decision closure and core RED readiness (RS795)

RS794 delivered at `add1fd8aa6a3c44ee34102bdc21225069f5c019d`, attempt 001, first-pass success, executor 0.1.82. Its [durable receipt](../../../.aura/workflow/reports/RS794/attempt-001.json) and [four structural rehearsals](../../../.workflow/runs/RS794/preparation-proof.json) attest Decision activation with no mutation-boundary violations. The [ADR](m14-temporal-architecture-decision-rs794.md) and [observation ledger](m14-temporal-observation-closure-rs793.md) complete the bounded C01 documentary acceptance: 108 independent observations and 108 separate regression tests, exact candidate custody, dependency-free audited restore and version-pinned runtime evidence. Close Decision, task and phase; ready C02 phase/task/RED only. Roadmap revision 0.1.468.

The accepted architecture is provider-neutral exact/BCL core. NodaTime 3.3.7 is only a conditional isolated C04 zone-adapter candidate; it is not admitted to production. Preserve physical Duration, explicit financial conventions, precision/refusal and zone-version policies. Unsupported time scales, leap fidelity, clocks, wider calendars, zone matrices and portability remain explicitly unqualified. No provider type in public contracts.

## C02 RED readiness: inspect and reuse before implementing

RS786's pinned inventory covers 687 tracked paths and reports lexical candidates, not semantic absence. Its project roster includes dw.quantities, foundation, numerics, scientific and other existing domain libraries; no temporal project was observed in that roster. Do not equate that observation with proof that no interval or civil primitive can be reused. Inspect the new pinned tree rather than assume a missing API. The actual ExactRational stores canonical zero by default, normalizes sign and denominator, and supplies exact arithmetic/comparison; its unbudgeted operators are not a resource policy. ExactRationalBudget already provides checked Add, Multiply and TryScaleToInt64, with explicit nonintegrality, overflow and resource refusal. Reuse those where applicable; bounded subtraction/comparison or other missing operations must be qualified, not presumed available. Existing nominal bridge and physical Duration remain nonnegative; signed temporal differences require distinct semantics. Dated finance uses DateOnly and explicit day-count conventions and must not be reimplemented as a general temporal engine.

First planned run RS796 adapts the already executed `docs/engineering/ObserveM14TemporalSourceInventory.cs` pattern into `docs/engineering/ObserveM14TemporalValueSurface.cs`; freeze literals separately in `docs/planning/evidence/m14-temporal-core-oracles-rs796.json`. Both paths are proposed for RED, not delivered by RS795. Pin the delivered source tree and use tracked C# and project/lock/config inventory; observe interval/instant/period/calendar/offset/date/time and exact/budget candidates with path, token, line, byte digest, and explicit limitations. Review actual APIs before deciding library placement. Do not create a temporal production project merely to observe a gap. Exact source authority includes:

- `src/projects/dw.quantities/ExactRational.cs`
- `src/projects/dw.quantities/ExactRationalBudget.cs`
- `src/projects/dw.quantities/Duration.cs`
- `src/projects/dw.quantities/DimensionVector.cs`
- `src/projects/dw.quantities/Quantity.cs`
- `src/projects/dw.quantities/NominalQuantityContract.cs`
- `src/projects/dw.quantities/dw.quantities.csproj`
- `src/projects/dw.quantities/packages.lock.json`
- `src/projects/dw.tools.math.scientific/ExactKinematics.cs`
- `src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs`
- `src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs`
- `src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj`
- `src/projects/dw.tools.math.scientific/packages.lock.json`
- `tests/projects/dw.quantities.tests/M14TemporalPhysicalDurationTests.cs`
- `tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs`
- `tests/projects/dw.tools.math.scientific.tests/M16KinematicsGreenTests.cs`
- `tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs`
- `tests/projects/dw.quantities.tests/dw.quantities.tests.csproj`
- `tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj`
- `Directory.Build.props`
- `Directory.Packages.props`
- `NuGet.config`
- `global.json`
- `docs/engineering/ObserveM14TemporalSourceInventory.cs`
- `docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json`

Focused local command: `dotnet run --file docs/engineering/ObserveM14TemporalValueSurface.cs` (planned). Preserve repository sources, tests, provider locks, Discovery and historical evidence, except for the explicitly declared new RED probe and corpus/documentation in its own run. Record actual SDK/runtime, exact pinned Git tree and evidence digest. A successful RED observation reports existing behavior and confirmed missing qualification, not an intentionally broken repository or GREEN claim.

## Independent C02 oracle families to freeze before observation

The following are proposed literal controls for the RED corpus, not yet executed and not a declaration of final public signatures. Refine the exact API/ownership, concrete bit/range limits, compiler refusal diagnostics and locked focused commands from observed source. Freeze all expected values independently of production code; do not generate expected outcomes from the implementation.

| Family | Independent controls / intended boundary |
| --- | --- |
| Exact signed difference | -1 s, +1/3 s, zero; reverse subtraction changes sign; 1/3 + 1/6 = 1/2 s exactly; no coercion to nonnegative physical Duration. |
| Instant / local / offset | Uniform-seconds epoch origin 0, before epoch -1, rational displacement +1/3. Compare only common explicit scale; refuse unknown/mixed scale. 2024-01-01 00:00 +02:00 and 2023-12-31 22:00 +00:00 denote the same instant, distinct local representations. Local without offset/zone does not imply instant. |
| Gregorian / periods | 1900-02-29 invalid; 2000-02-29 valid; 2024-01-31 +1 month under explicit clamp = 2024-02-29; 2023 analogue = 2023-02-28; a calendar month is not a fixed number of seconds. Age for 2000-06-15 at 2024-06-14 = 23, at 2024-06-15 = 24 (completed years). Explicit leap-birthday policy required. |
| ISO weeks | 2020-12-31 = 2020-W53-4; 2021-01-01 = 2020-W53-5; 2021-01-04 = 2021-W01-1. No locale-dependent week convention. |
| Intervals | Proposed initial half-open [a,b) contract on common-scale instants: [0,3) intersection [1,4) = [1,3), union = [0,4), difference = [0,1); [0,4) minus [1,3) = [0,1) and [3,4); [0,1) and [2,3) remain disjoint, not [0,3); touching [0,1) and [1,2) intersection empty; equal endpoints empty; reversed endpoints refuse. Freeze exact rational endpoint controls and explicit boundary convention; no hull substitution. |
| Limits | Civil range candidate 0001-01-01 through 9999-12-31 with outside-day refusal; invalid leap/day/month; fixed-offset range policy must be explicit; oversized operands/intermediates/results refuse under a separately frozen finite bit policy. No implicit month-as-30-days, local-day-as-24h, rounding or provider-driven narrowing of exact values. |

After source/reuse observation, select the minimum coherent production boundary and exact test/compile-negative surface (including default semantics, no implicit kind conversion, no public provider types). Refine exact project references, lock and focused MSTest/consumer commands before GREEN. Preserve all original C02 acceptance criteria; split work if necessary without deleting criteria. C03 representations, C04 versioned zones, W02, package publication and M13/M15/M16 gates remain unchanged.

This is RED readiness, not the executable RED observation or any core implementation. All execution is local through DWF.
