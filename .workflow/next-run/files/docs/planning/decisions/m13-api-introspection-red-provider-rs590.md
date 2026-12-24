# M13 C02 — RED activation and current metadata provider baseline (RS590)

RS589 durably closed C01 and readied native C02/T1/RED, first-pass under DWF 0.1.82. Reconcile canonical C01 using the exact receipt, activate C02/T1/RED, and qualify the first bounded current-provider observation. GREEN and VERIFY remain not-ready.

## Reuse and current owner identity

Reuse the existing RS438 engineering harness, fixture and independent oracle. The additive `--m13-current-provider` mode preserves the historical `--check` route and its archived RS438 evidence. It does not add a competing metadata parser or Math production dependency.

At dw.tools owner commit e29a024f31aa273d0f15daa656f801ccbc5b6ecb, the delivered RS493 qualified owner handoff records the RS492 independently verified physical private package: [handoff](https://github.com/aihallot/dw.tools/blob/e29a024f31aa273d0f15daa656f801ccbc5b6ecb/docs/planning/data-transition/coordination/responses/math-xr-007/SHARED-COOPERATIVE-WRITER-QUALIFIED-HANDOFF.md), [RS492 report](https://github.com/aihallot/dw.tools/blob/f9073a97942abb48f81a5eda75bd8e21137371c1/.aura/workflow/reports/RS492/attempt-001.json). Handoff Git blob 1ef0be42820100d14d6e7c3d6aec9e6599da4278. Owner RS492 observed 31 controls on each net10/net11 with exact physical acquisition, not a Math-specific metadata qualification.

- Package: dw.tools.nuget 20260.20261202.1001, archive bytes 213854, SHA-256 a42c1f654bb34c4a1978312a1fd746120668c3e1f8be722d09bec3d86d52d2b6.
- Loaded net10 DLL SHA-256 9d88ba82326dc891e5fb51d577b4bc45b33f044e6795392f26b6b4493aa4cbef.
- As-built source 3dfecb5abe927cf54dcafeb11622a53016baa451, tree 253526033c29242acd4fd1679a5afd892f86a3f8.
- Compared at the as-built and current source pins: the four reader/policy blobs observed in RS589 are identical (1ac2b14a737f674544e4cf4d404a2f01afcf4348, f93c60baf5de2195ecf0d72912eedbda11e74432, 9a5a7d4c57e17448c56039a7bb59be30b5f6c8af, f42b02c17e66c6a46ad698a9c195eda1dac730cc). This source comparison is not proof of the current package behavior.

## Executable RED slice

    dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-current-provider

Use the explicit NUGET_LOCAL hierarchical version directory only; verify exact archive size/hash, nuspec and embedded DLL before restore. Use isolated net11/C#15 engineering fixture and consumer, private caches, exact package source mapping, generated then locked restore, retained NuGet Audit, and independent verification of all six package identities and all five dependency archive hashes against the owner handoff. No copied core archive or mixed-root fallback in current mode. Rehash original archive and lock after the probe; compare restored and loaded DLL identities.

The unchanged RS438 oracle checks overload identity, public visibility, nested declaration ownership, generic arity, field/property rows, malformed-image and budget refusals, cancellation, and independently verifies an actual event and constrained generic in the fixture. Current mode requires the explicit missing-event disposition with two event accessors and the retained oracle markers. Generic constraints remain not exposed by the reviewed contract; protected members are excluded by the current public-only route; forwarders remain untested. The historical oracle labels remain RS438; the fresh run has separate RS590 lock/archive/final markers. A changed disposition, missing or different package, dependency, lock or oracle is a refusal requiring review, not a reason to silently substitute a version or claim coverage.

This is only the first RED slice. Full externally visible metadata accounting, event/accessor association, generic constraints and identities, protected/nested visibility, inherited/override relationships, forwarders, unsupported shapes, completeness controls, and source/binary roster reobservation remain required by C02 and MATH-XR-008. No GREEN transition, new capability, host authorization, feed mutation, sibling write, provider publication or execution of the inspected assembly.
