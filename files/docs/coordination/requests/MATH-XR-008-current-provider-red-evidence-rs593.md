# MATH-XR-008 — Current-provider RED evidence supplement

Status: ready_for_owner after durable RS593. Transmission: none from Math. Recipient: owning agent for dw.tools.nuget in aihallot/dw.tools. This supplements the [original request](MATH-XR-008-nuget-public-api-metadata-accounting.md), which remains the historical untransmitted draft. The owner transmits this document and the original request; no receipt or implementation is inferred.

## Current exact consumer evidence

The previously qualified historical provider has been independently re-observed on the owner-qualified private dw.tools.nuget 20260.20261202.1001 archive and net10 DLL, consumed by an isolated net11/C#15 Math engineering project with SDK 11.0.100, exact physical version directory, fresh cache, locked restore, six package identities and NuGet Audit retained.

- Archive SHA-256: a42c1f654bb34c4a1978312a1fd746120668c3e1f8be722d09bec3d86d52d2b6
- Loaded DLL SHA-256: 9d88ba82326dc891e5fb51d577b4bc45b33f044e6795392f26b6b4493aa4cbef
- net11 lock SHA-256: 237d3484a5e2fb698ef0c3fed9dfbbab2feb0a350e5546c2bc005b8565a55022
- Owner source checkpoint: e29a024f31aa273d0f15daa656f801ccbc5b6ecb; actual as-built 3dfecb5abe927cf54dcafeb11622a53016baa451.
- [Consolidated exact receipts and observed markers](../../engineering/m13-metadata-red-frontier-rs593.json).
- RS590 [receipt](https://github.com/aihallot/dw.tools.math/blob/ac9434de63ebc71dc03f63eb4437c07bb3769543/.aura/workflow/reports/RS590/attempt-001.json), RS591 [receipt](https://github.com/aihallot/dw.tools.math/blob/43bedec5cee0aa0581ddfabec8015a876351ba4c/.aura/workflow/reports/RS591/attempt-001.json), RS592 [receipt](https://github.com/aihallot/dw.tools.math/blob/deaa9c6acd2850db4add6f36136e5e37b99f0d28/.aura/workflow/reports/RS592/attempt-001.json). All first-pass, no boundary violations.
- Reproducers: existing ProbeM12NuGetMetadataProvider.cs modes --m13-current-provider, --m13-extended-provider and --m13-signature-provider. See the [RED closure](../../planning/decisions/m13-api-introspection-red-closure-rs593.md).

| Category | Observed disposition |
| --- | --- |
| eventDeclaration | absent; two event accessors present (RS590,RS591) |
| genericConstraints | absent from reviewed output; generic arity and positions represented (RS590,RS591,RS592) |
| protectedVisibility | excluded by the public-only declaration route (RS590,RS591) |
| nestedTypeIdentity | ambiguous in type projection; method declaring identities distinguish nested owners (RS591) |
| baseInterfaceOverride | relationship data absent; declared ownership observed (RS591) |
| optionalDefault | absent despite independently observed optional flags/default (RS592) |
| nullableAnnotations | absent despite independently observed attributes/context (RS592) |
| outDirection | absent despite independent ref/out flag evidence (RS592) |
| forwarders | forwarder absent; assembly reference present (RS592) |

Finite positive/negative controls pass; the 23-method/one-property roster and ten selected signatures are fixture-scoped. Missing/duplicate/drift tests challenge the independent oracle, not the shared reader's own completeness. The actual forwarder row and target identity were independently observed; the reader omits forwarder information. Equal raw signatures do not encode optional defaults or nullable semantics. No full Math inventory, arbitrary external resolution or cross-build stable key guarantee is claimed.

## Requested owner work and acceptance

Review the present shared implementation, original request, exact observations and owning roadmap. Prefer additive/versioned metadata-only accounting in the existing PEReader/MetadataReader implementation, preserving the bounded public-only API. Return explicit policy and per-row dispositions, stable assembly-scoped identities distinguished from metadata tokens and raw signatures, exact coverage and missing/duplicate/drift refusal, deterministic ordering, protected and nested scope, events/accessors, generic identities/variance/constraints, base/interface/override/forwarder relationships, parameter flags/defaults/nullability/direction, and explicit unsupported/refusal handling. Do not silently drop externally visible shapes or load/invoke inspected code. Independent fixtures must cover each accepted shape, including malformed input, resource ceilings and cancellation; external metadata resolution needs explicit bounded authority. See original request for exact response format.

Return ACCEPTED / REJECTED / NEEDS_CHANGE or an already qualified equivalent shared route, with actual source revision, API, tests/results/limits, and exact immutable released archive/DLL/dependencies and net11 consumer evidence if applicable. Publication remains the owning agent's separately authorized responsibility. Math must independently qualify the delivered route, reobserve its own source/binary roster and verify full C02 accounting before admission. No Math production dependency, sibling writes, release, migration, host admission or downstream Discovery expansion is requested by this handoff. No new authority to transmit externally is conferred.
