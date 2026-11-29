# MATH-XR-008 — Shared public API metadata accounting

Status: draft. Recipient: dw.tools.nuget owning agent in aihallot/dw.tools. Transmission: none from Math. Requested review, not authority to edit or publish another repository.

## Source and evidence

Math M12-W01-C01-T1-B Observation requires a bounded, source-free inventory of externally visible declared API shapes, with explicit dispositions for missing or unsupported metadata and a stable assembly-scoped identity. [Protocol](../../engineering/m12-source-api-inventory-protocol-rs436.json). The exact released package dw.tools.nuget 20260.20261026.1010, archive SHA-256 60836cc1feb3b468f8e9c991059458d79f3f575789da5a7a81042327427972bf, embedded/loaded DLL SHA-256 b16d2e96f45862fbb0feb11d85b58d4a3a452555cd06444e3d6d53285de9bb61, was independently consumed on SDK 11.0.100/net11.0/win-x64 with six locked dependencies and NuGet Audit enabled in Math RS438, attempt 001, first-pass, DWF 0.1.82. [Exact result](https://github.com/aihallot/dw.tools.math/commit/b21b3f786b3225a0f87e84a432ac19f269a1ad3b), [durable report](https://github.com/aihallot/dw.tools.math/blob/b21b3f786b3225a0f87e84a432ac19f269a1ad3b/.aura/workflow/reports/RS438/attempt-001.json), [fixture](../../engineering/fixtures/M12MetadataProviderFixture.cs), [consumer](../../engineering/fixtures/M12MetadataProviderConsumer.cs), [evidence projection](../../engineering/m12-nuget-metadata-provider-evidence-rs438.json). The package was available in explicit NUGET_LOCAL at that run. No new release or complete Math inventory is claimed.

## Review and requested capability

First inspect the present package/API, tests, and owner roadmap. The released reader already passes bounded identity, overload, public visibility, nested type, generic arity, field/property, malformed input, budget and cancellation controls. Preserve these contracts and reuse the existing PEReader/MetadataReader implementation, not a second parallel parser. Observed: event accessors are present (2), but the explicit event declaration is not represented. Generic constraints are not exposed by the reviewed contract; protected members are excluded; forwarded types were not tested. The present result is useful, but not sufficient to claim complete externally visible API accounting.

Please decide whether the existing generic NuGet inspection contract can be extended or composed to expose, or explicitly account for, the following without loading or invoking inspected code:

- Event declarations and accessor association, including visibility.
- Generic type/method parameter identities, variance and constraints, with canonical identity where possible.
- Public nested declaring-type identity and the externally visible protected surface (with explicit access-kind policy, not a silent change to the existing public-only method).
- Declared vs inherited disposition, base/interface relationships, overrides and type forwarders; no claim of resolving external dependencies without explicit bounded metadata authority.
- Explicit unsupported/malformed/refusal dispositions and row accounting sufficient to prove that a requested inventory has not silently dropped public shapes. Keep raw signatures and metadata tokens distinct from stable assembly-scoped signature keys; do not promise cross-build stability for token-dependent identities.

Indicative sources: dw.tools.nuget/src/dw.tools.nuget/inspection/DotNetAssemblyMetadataReader.cs, DotNetPublicMethodMetadataReader.cs, DotNetPublicMemberMetadataReader.cs, DotNetAssemblyInspectionPolicy.cs and owner tests. Read the current versions rather than treating the historical source checkpoint as live authority.

## Acceptance / limits

Provide independent fixtures for explicit events, constrained generics, protected/nested visibility, inherited/declared ownership, forwarders, overload collisions, malformed/unsupported input, output/resource ceilings and cancellation. Preserve existing public contracts or document additive/versioned options, with backward compatibility evidenced. No inspected assembly loading, source execution, sibling repository writes, Math production dependency, AURA admission, or M11 publication. Keep NuGet Audit enabled. Qualification must distinguish actual source, exact distributed binary and independent consumer evidence. If a broader scope is infeasible, provide a precise supported subset and explicit gaps; Math may continue evaluated project and bounded evidence work while waiting. Do not infer coverage from accessors alone.

Expected response: ACCEPTED / REJECTED / NEEDS_CHANGE (or existing supported route); reason, owning authority and reviewed revision, exact public contract, independent test commands/results/limits, result commit and version/hash if released, package availability and consumer compatibility (net11.0), and any necessary owner authorizations. No release or migration is implied. Math will not modify your repository or manufacture a response.
