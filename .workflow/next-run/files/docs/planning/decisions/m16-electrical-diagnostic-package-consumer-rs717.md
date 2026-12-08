# M16 C03 — Isolated diagnostic electrical package consumer (RS717)

RS716 delivered at `2870d054f54db20e2101df91c300a2e6ed183173`, attempt 001, first-pass success, executor 0.1.82. Actual 62/62 Core and 91/91 Scientific tests, ten rehearsed structural checks including six read-only Discovery checks, no mutation-boundary violations. Both frozen corpora have exactly 94 row attributions and eight GREEN receipts were reconciled including RS709 first-pass failure history. Historical compiled rosters: 61 Core, 18 Standard, 86 Scientific. No pending run; VERIFY remains in progress.

## Same-run preselection correction

The first invocation, `run-next-20261208T194015Z-9aee144b661c6fb0`, failed at the exact preparation authority `6a072fd47209d3c1f81d4912370f227643ab6db1`. Durable [failure evidence](https://github.com/aihallot/dw.tools.math/commit/d047ea3d34b6ede9f6faf98be6111c14898949c0) reports a payload-compilation preflight refusal because the operator host lacked SDK 11.0.100 and exposed SDK 11.0.101 instead. No attempt was allocated, no payload ran and no source mutation occurred. Subsequent owner-provided diagnostics confirm a clean Math checkout at that same commit, its synchronized upstream and the presence of the committed request. The unchanged failed authority is not executable again under ordinary DWF selection.

Reissue this same RS717 request with explicit exact SDK preconditions and a fresh committed authority. Restore the required SDK 11.0.100 on the operator host before invoking run next. Keep `global.json`, the product graph, historical package identities and all numerical acceptance criteria unchanged. No SDK migration, roll-forward change, new successor, or installation is authorized by this preparation. The locally selected SDK remains subject to DWF compilation preflight and the probe's exact version checks. The dispatcher repair in the separate workflow repository (RS1406, `2f7426d087d44787e1b9aa6d347bfac9ddab563b`) does not override Math's SDK authority. Retain the failed invocation as first-pass failure history; the first allocated execution remains attempt 001 if admitted.

## Isolated diagnostic package graph

Adapt the previously qualified [RS698 mechanics probe](../../engineering/ProbeM16MechanicsPackageCandidates.cs) to the same existing graph: Quantities has no package dependency, Scientific has a single exact Quantities dependency. The package-only consumer references Scientific directly and resolves Quantities transitively. The copied producers and consumer use the existing pinned .NET 11.0.100/net11/C#15 and fresh ignored `build/artifacts/m16-rs717-*` workspace. Collision-checked diagnostic creation-date versions end in `-rs717`, not release reservations. NUGET_LOCAL is read only for collision and before/after archive hash checks. No publication.

The [probe](../../engineering/ProbeM16ElectricalPackageCandidates.cs) preserves the established exact nuspec pins, locked audited restores, NuGet content hash, producer/packed/cached/loaded DLL SHA-256 and manifest checks. Two fresh caches for each producer and the consumer; nuget.org audit-only. Record both frozen corpus hashes, all actual archive and DLL identities, exact graph, original consumer lock and protected input hashes. No historical archive rebuild or substitution.

## Package-only scientific fixture

The [consumer](../../engineering/fixtures/M16ElectricalBinaryConsumer.cs) reads both unchanged frozen corpora: [RS702](../evidence/m16-electrical-reference-oracles-rs702.json) blob `88559ef801c1ae0c5b46a39598b245a03b9d1eb5`, [RS710](../evidence/m16-critical-overdamped-rlc-oracles-rs710.json) blob `10e77a869da78ea5d12acebd71c96b569924e0b4`. Compare both loaded DLL hashes, 61/86 exported rosters, 26 relation tuples in admitted directions including zero inverse refusal, 13 additional exact rows, four AC rows, 18 finite comparisons (all four models) and 33 frozen refusal rows. Exercise four contrast kinds, exact 4096-bit and finite conversion/resource refusal, plus three historical mechanics controls. A corpus row is not a unit-test count; 94 distinct rows are required.

Expected aggregate marker:

`M16-ELECTRICAL-BINARY|assemblies=2|relations=26|additionalExact=13|ac=4|finite=18|refusals=33|contrastKinds=4|historical=3|budget=true|PASS`

Actual local archive and consumer evidence remain pending until execution. Independent retained-archive readback, acquisition refusals and same-identity recovery without producer rebuild remain separate prerequisites before closure. M13 and M15 stay blocked. No package promotion, broader platform or AOT claim, provider admission, capability enrollment or sibling mutation. Canonical roadmap revision 0.1.396.
