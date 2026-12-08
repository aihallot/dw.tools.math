# M16 C03 — Independent retained electrical diagnostic package verification (RS718)

RS717 delivered at `fcd5e9bfb2ac2ffd8c4b9faaf6190bf9088f2f9d`, attempt 001, first-pass failure retained (one preselection SDK refusal, zero failed allocated attempts), executor 0.1.82. Actual .NET SDK 11.0.101 under the owner-authorized stable 11.0.1xx servicing policy. The durable receipt and preparation proof attest two diagnostic archives, six fresh audited caches, exact one-edge package graph, all 94 frozen electrical rows exercised by a package-only consumer, four structural checks and zero mutation-boundary violations.

## Exact retained identities

| Package | Diagnostic version | Archive bytes | Archive SHA-256 | net11 DLL SHA-256 |
| --- | --- | ---: | --- | --- |
| dw.quantities | 20260.20261208.1001-rs717 | 27903 | `43f83c3ca4e36491c7c6ae2bb99d64663e0fb2c1ccc2cc44c2c29a7308c0d153` | `1cd5db389aecc9ad21b63b5bc6752d997aea2bca4eed0b7f625f38ddd0c60e5d` |
| dw.tools.math.scientific | 20260.20261208.1002-rs717 | 55332 | `e8fbedacb8f6a553abe3287d8050838d3683ee61069899e260222d749a6d6469` | `b0ddb5c3579bdf0fa28a2e83906c3cc2bebc28a776f6b03aba1873745fa5b0bf` |

Total original archive bytes: 83235. Scientific pins Quantities exactly. The consumer references Scientific directly; Quantities is transitive.

| Lock owner | Package count | SHA-256 |
| --- | ---: | --- |
| dw.quantities | 0 | `cede08d375a6b412b026cd3a06c711daa6808045098246abac7657674971ecb9` |
| dw.tools.math.scientific | 1 | `bb4734ae1dc09e5002f41756045bac246b822d90f666449155fb1a4b2c27121c` |
| consumer | 2 | `e131a0feeda5cda6077ea44a7e158f284bf89630d74e59db3db43ed7cbee4302` |

Original workspace: `build/artifacts/m16-rs717-4cc4bcdf85054425b397699bdf51eac4`. Retained manifest: `candidate-identities.json`, 15948 bytes, SHA-256 `4df25c522add3573636ac71bf1329435e8722b874eed788bb89cdc21f86e4b71`. These identities are transcribed from the actual RS717 receipt, not a remote read of the ignored files.

Actual RS717 consumer marker:

`M16-ELECTRICAL-BINARY|assemblies=2|relations=26|additionalExact=13|ac=4|finite=18|refusals=33|contrastKinds=4|historical=3|budget=true|PASS`

## Independent physical and lock evidence

Adapt the previously qualified RS699 mechanics verification recipe, not its historical package identities. The [verification probe](../../engineering/VerifyM16ElectricalPackageCandidates.cs) reopens only the exact original manifest, archives, transformed projects and original locks from the pinned workspace. Verify archive length, SHA-256, actual nuspec identity and exact dependency pin, embedded net11 DLL, original two-package lock closure, project and lock hashes, original source inputs and original consumer copies. The immutable [fixture](../../engineering/fixtures/M16ElectricalBinaryConsumer.cs) and both frozen corpora [RS702](../evidence/m16-electrical-reference-oracles-rs702.json) and [RS710](../evidence/m16-critical-overdamped-rlc-oracles-rs710.json) have Git blobs `47bddbe40e3609b8fb49d58cd952234280831138`, `88559ef801c1ae0c5b46a39598b245a03b9d1eb5`, `10e77a869da78ea5d12acebd71c96b569924e0b4`; verify byte digests against the pinned manifest.

Use four fresh isolated package-only workspaces and complete/missing private feed snapshots, net11/C#15, exact Scientific direct reference only, locked restore with NuGet Audit all and nuget.org audit-only. Preserve the actual producer SDK 11.0.101 in the historical manifest. Resolve and record the actual replay SDK under current stable 11.0.1xx servicing policy and require the four workspaces to use that same replay SDK; do not rebuild or require an obsolete patch.

Baseline restore and binary replay must match both exact archive/DLL/content hashes and the RS717 binary marker. Missing transitive Quantities must refuse NU1101 or NU1102; an altered Quantities content hash must refuse NU1403. Require both refusal locks unchanged. Recover using original lock and complete snapshot in a fourth fresh cache; verify identical package identities and replay both unchanged corpora.

Rehash original archives, snapshots, manifest, transformed projects, original locks, fixture and both oracles after execution. Keep selected shared feed archive roster and hashes unchanged; both diagnostic identities must remain absent. No producer rebuild, new package identity, reservation, publication, provider or capability enrollment, sibling mutation, installed rollback, general ABI, AOT or broader platform claim. Two replays, two refusals and one same-identity recovery remain prospective until local evidence exists. VERIFY stays in progress pending durable reconciliation and bounded C03 closure. M13 and M15 stay blocked. Canonical roadmap revision 0.1.397.
