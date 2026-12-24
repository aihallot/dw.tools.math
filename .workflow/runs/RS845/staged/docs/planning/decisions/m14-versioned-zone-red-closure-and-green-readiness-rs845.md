# M14 C04 — Bounded versioned-zone RED closure and first GREEN readiness (RS845)

RS844 delivered at `0647d63a89c19e0e21386e62e575922a078c0b59`, attempt 002, executor 0.1.82, after one allocated failure corrected in the same run. The [durable receipt](../../../.aura/workflow/reports/RS844/attempt-002.json) records all three retained locked candidate probes executed in default WSL Linux, Ubuntu 24.04.5 LTS, x64, SDK 11.0.100/runtime 11.0.0, with the exact recovered archive, matching Windows semantic markers, 33 reference identities and zero product oracles. The Windows observations used SDK 11.0.101/runtime 11.0.1. No boundary violations. Attempt 001 stopped after the 15 RS839 rows passed because the wrapper confused the distribution description with the kernel name; the corrected run verified the actual platform and completed all 33 rows. Preserve the failure lineage.

## Reconciled RED authority

- [RS836](../../../.aura/workflow/reports/RS836/attempt-001.json), [preparation proof](../../../.workflow/runs/RS836/preparation-proof.json): test: freeze independent versioned zone oracles and observe source boundaries.
- [RS837](../../../.aura/workflow/reports/RS837/attempt-001.json), [preparation proof](../../../.workflow/runs/RS837/preparation-proof.json): docs: bind bounded versioned zone authority and local mapping contracts.
- [RS838](../../../.aura/workflow/reports/RS838/attempt-001.json), [preparation proof](../../../.workflow/runs/RS838/preparation-proof.json): test: observe actual versioned zone compiler gaps and retained contracts.
- [RS839](../../../.aura/workflow/reports/RS839/attempt-001.json), [preparation proof](../../../.workflow/runs/RS839/preparation-proof.json): test: observe exact candidate zone data and Windows mapping identity.
- [RS840](../../../.aura/workflow/reports/RS840/attempt-001.json), [preparation proof](../../../.workflow/runs/RS840/preparation-proof.json): docs: bind verified versioned zone source and mapping contracts.
- [RS841](../../../.aura/workflow/reports/RS841/attempt-001.json), [preparation proof](../../../.workflow/runs/RS841/preparation-proof.json): test: observe exact candidate zone bridge precision and range boundaries.
- [RS842](../../../.aura/workflow/reports/RS842/attempt-001.json), [preparation proof](../../../.workflow/runs/RS842/preparation-proof.json): test: observe versioned zone replay and unavailable authority refusal.
- [RS843](../../../.aura/workflow/reports/RS843/attempt-001.json), [preparation proof](../../../.workflow/runs/RS843/preparation-proof.json): test: observe exact candidate reacquisition and isolated replay recovery.
- [RS844](../../../.aura/workflow/reports/RS844/attempt-002.json), [preparation proof](../../../.workflow/runs/RS844/preparation-proof.json): test: observe locked Linux WSL candidate zone parity.

The original 71 and supplemental 18 frozen proposed references remain unchanged. RS836 established the pinned inventory and independent 71-row reference ledger; RS837 bound identity, exact bridge and local mapping contracts plus 18 supplemental references, with retained core tests. RS838 observed six real positive controls, four retained compiler refusals and five probes sharing the absent future zone namespace. This is not a qualification of five future individual member contracts. RS839–RS842 attest exact candidate data/mapping identity, finite bridge hypotheses and synthetic A/B replay/refusal, with 15 + 11 + 7 existing candidate reference identities. RS843 attests exact signed reacquisition and locked replay in an isolated replacement workspace on the same host, not independent backup or host-loss recovery. RS844 observes Linux/Windows candidate parity only; no claim about native Linux hosts, arbitrary platforms or actual Math zone execution.

Retain exact NodaTime 3.3.7 archive, selected net8.0 DLL, RS790 lock and content hash; NZD 2026f, Windows projection 49 and mapping-origin TZDB 2021a are distinct pinned authorities. RS840 is the source/mapping contract, not production admission. The bounded RED question has now been answered: the separate provider-neutral product boundary is absent, its contracts and independent acceptance/refusal references are bound, and the isolated candidate route has finite observed evidence. Close only RED; ready GREEN, do not complete it.

## First GREEN slice — provider-neutral values and local mapping

Activate only `M14-W01-C04-T1-G`. The first implementation run must follow RS837/RS838: create the separate net11/C#15 zone project and matching MSTest project, using the existing temporal project as its only direct project dependency unless an actual direct quantities use requires an explicit edge. Register both in dw.tools.math.slnx; create locally generated audited locks. Reuse existing temporal and rational contracts. Production candidate package reference is excluded from this first slice.

Exact intended paths (all new paths must be checked before implementation):

- src/projects/dw.tools.math.temporal.zones/dw.tools.math.temporal.zones.csproj
- src/projects/dw.tools.math.temporal.zones/ZoneRulesetIdentity.cs
- src/projects/dw.tools.math.temporal.zones/VersionedZoneId.cs
- src/projects/dw.tools.math.temporal.zones/ZonedTemporalValue.cs
- src/projects/dw.tools.math.temporal.zones/ZoneLocalResolutionPolicy.cs
- src/projects/dw.tools.math.temporal.zones/ZoneLocalMapping.cs
- src/projects/dw.tools.math.temporal.zones/packages.lock.json
- tests/projects/dw.tools.math.temporal.zones.tests/dw.tools.math.temporal.zones.tests.csproj
- tests/projects/dw.tools.math.temporal.zones.tests/M14VersionedZoneValueTests.cs
- tests/projects/dw.tools.math.temporal.zones.tests/packages.lock.json
- dw.tools.math.slnx

If friend access or an internal shared helper is required, explicitly declare and review its exact file in the next run before preparing it. Internal test access must not create a public fabrication API. The first run should validate only the new focused tests with actual locked audited restore/build, warnings as errors, and retained exact core controls. Do not select a provider or grow the public API beyond the five types. A subsequent actual-binary compiler gate must independently cover inaccessible constructors, no implicit conversion, signatures and record synthesis; not merely the old missing-namespace RED.

Preserve syntax-only identities with ordinal equality, distinct version/digest and alias identities, non-public construction for named-zone values/mappings, exact explicit uniform projection and the admitted nanosecond/civil/UTC profile. Preserve complete cardinality and instant ordering, explicit Strict/Earlier/Later, gap/fold refusal and no partial mapping. Identity construction and internal invariants are not verified rule-source admission. Use A01–A06, L01–L06 and P01–P07 for the applicable value/mapping policies; V07 and R07–R12 constrain representation and finite result invariants where applicable. Independent provider lookup, actual civil folds/gaps, source and bridge behavior remain subsequent implementation/VERIFY work.

## Remaining acceptance obligations

All 89 rows remain required or explicit refusal/authority controls; no product row is passed by this closure. B01–B14, S01–S14, D01–D04, H01–H08 require actual bounded zone mapping and civil elapsed results; P01–P07 require explicit policy including gap/fold; W01–W07 require exact separate Windows mapping authority and territory/raw candidates; V01–V07 require explicit full identity, replay and unavailable authority refusal, including distinct identities; R01–R12 require exact bridge and finite refusal (R06 retains explicit unsupported-scale refusal); E01–E04 require actual bounded environmental/portability and host-independence controls. A01–A06 and L01–L06 retain all syntax, complete mapping, equality and refusal contracts. Synthetic A/B is a test-only contrast, not a real historical IANA release update. Subsequent GREEN slices may bind the exact candidate package in the separate zone project, implement the verified source and Windows mapping types per RS840 and exact bridge per RS837/RS841. Preserve the original temporal core range and no implicit clock, host zone, current version, rounding, saturation or leap-aware conversion.

Before bounded VERIFY closure, require independent literal product acceptance and refusals, actual compiled product signatures/no provider leakage, exact locked package-only consumer and observed platform evidence, recovery/identity and Discovery disposition. No provider registry entry, distribution or publication is admitted by this run. Roadmap 0.1.512.
