# M16 W02 C02 — Independent retained stoichiometry diagnostic package verification (RS768)

RS767 delivered at `5a882f463e2a530f3c4ab7bc87759c65d08f8250`, attempt 001, first-pass success, executor 0.1.82. Actual .NET SDK 11.0.101 under stable latestPatch, two isolated diagnostic archives, six fresh audited caches, exact one-edge package graph and package-only consumer over 43 categorized reference/refusal records. Four structural checks and zero boundary violations.

## Exact retained identities

| Package | Diagnostic version | Archive bytes | Archive SHA-256 | net11 DLL SHA-256 |
| --- | --- | ---: | --- | --- |
| dw.quantities | 20260.20261209.1001-rs767 | 32956 | `bfe78daeb547b99c1ea738cf3b522705d80e1b8f5e86208fc574ece247d431ce` | `4b4d1c7414521602082b40a6e531b3d258146abda044ca740f16d6f12b54fd91` |
| dw.tools.math.scientific | 20260.20261209.1002-rs767 | 69669 | `33f582a9e0b1e88cd6c5eb33ed927ba296019bfc5373a9f3f64e55168a8f8731` | `49b0fe77e59fc0958f973d11cc07b875d34e8416d56bc9e229c6dba7ef6b6e3d` |

Total original archive bytes: 102625. Scientific pins Quantities exactly. The consumer references Scientific directly; Quantities is transitive.

| Lock owner | Package count | SHA-256 |
| --- | ---: | --- |
| dw.quantities | 0 | `cede08d375a6b412b026cd3a06c711daa6808045098246abac7657674971ecb9` |
| dw.tools.math.scientific | 1 | `0f4d08885154f85bc590ff693c5f76086ce280ca0b2b07d79b9ab11197b3336e` |
| consumer | 2 | `fea4364186442c81c50f607e10c622ce4410c4590da7174cd89d0bfe5e2dbd98` |

Original workspace: `build/artifacts/m16-rs767-46578275643c4510980f36b8a4dfcd3f`. Retained manifest: candidate-identities.json, 21731 bytes, SHA-256 `ee5ef7d73697116792565fe2f722cd986f8ae4fa4d8482993de46bd271728a05`. Identities are transcribed from durable RS767 stdout; ignored local files have not been remotely inspected.

Actual RS767 aggregate marker:

`M16-C02-BINARY|assemblies=2|declarations=6|rankCertificates=6|residualRows=8|extentRows=5|refusals=18|records=43|historical=3|budget=true|PASS`

## Independent physical and lock evidence

Adapt the qualified RS754 retained-byte verification protocol. Reopen only the exact pinned original workspace. Check original manifest, archive lengths/hashes, actual nuspec and exact dependency pin, embedded net11 DLLs, original two-package lock closure, all three original transformed project/lock pairs, source input hashes and original consumer copies. Preserve the frozen RS757 oracle and RS763 disposition, including Git blob identities recorded in the manifest and file digests.

Use four fresh isolated package-only workspaces and complete/missing private feed snapshots, net11/C#15, exact Scientific direct reference only, locked restore with NuGet Audit all and nuget.org audit-only. Preserve producer SDK 11.0.101 as historical identity; resolve actual replay SDK in stable 11.0.1xx without reinstalling a superseded patch. Baseline restore and binary replay must match exact archive/DLL/content hashes and the RS767 aggregate marker. Missing exact transitive Quantities must refuse NU1101 or NU1102; an altered Quantities lock content hash must refuse NU1403. Require refusal locks unchanged. Recover using original lock and complete snapshot in the fourth fresh cache; verify identical package identities and replay all 43 categorized records. Public oversized admission remains distinct from the internal zero-product witness qualified at RS765; negative amount is a nominal constructor refusal.

Rehash original archives, snapshots, manifest, transformed projects, original locks, protected source inputs, fixture, oracle and disposition after execution. Keep selected shared feed archive roster and hashes unchanged; diagnostic identities must remain absent. No producer rebuild, reservation, new package identity, publication, provider or capability enrollment, sibling mutation, general ABI, AOT or broader platform claim. Two replays, two refusals and one same-identity recovery remain prospective until local evidence exists. VERIFY stays in progress pending durable final reconciliation and bounded C02 closure. M13 and M15 stay blocked. Roadmap revision 0.1.447.

Retained verification: dotnet run --file docs/engineering/VerifyM16StoichiometryPackageCandidates.cs -- --check
