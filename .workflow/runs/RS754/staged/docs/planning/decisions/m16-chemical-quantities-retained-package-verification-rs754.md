# M16 W02 C01 — Independent retained chemical diagnostic package verification (RS754)

RS753 delivered at `75909aa30692fab09b9a1f2f37288e19da3138ea`, attempt 001, first-pass success, executor 0.1.82. Actual .NET SDK 11.0.101 under stable latestPatch, two isolated diagnostic archives, six fresh audited caches, exact one-edge package graph and package-only consumer over 55 in-scope frozen reference/refusal identities. Four structural checks and zero boundary violations.

## Exact retained identities

| Package | Diagnostic version | Archive bytes | Archive SHA-256 | net11 DLL SHA-256 |
| --- | --- | ---: | --- | --- |
| dw.quantities | 20260.20261209.1001-rs753 | 32948 | `896ac4c3427a97a326a6a32ab2ac6894f388b951b0e4339dce579c6f9265c60b` | `1d1ccccd5124f49b7af4a7d8c2cf1445bb0e856b9f06963f96fd3164672a9856` |
| dw.tools.math.scientific | 20260.20261209.1002-rs753 | 63131 | `80a80f3bd19190eb0f595326d2f8a18c8c0ac37a2972e8e898979bca2dbafb3f` | `e7f88978428b83cfaf4d7ec496a812dcb99c656ccb758b111b50210a5a4fecf3` |

Total original archive bytes: 96079. Scientific pins Quantities exactly. The consumer references Scientific directly; Quantities is transitive.

| Lock owner | Package count | SHA-256 |
| --- | ---: | --- |
| dw.quantities | 0 | `cede08d375a6b412b026cd3a06c711daa6808045098246abac7657674971ecb9` |
| dw.tools.math.scientific | 1 | `df84454deec45f25a5bffe720e6d58aaa584cd31701a53e1ebbd9f425fc1a389` |
| consumer | 2 | `f30e9e9d5c1758c58f4a87ba53afef45e654ab08a684c57daaa0d637c26f944c` |

Original workspace: `build/artifacts/m16-rs753-1d8388cd063344c09ffd60d51e26050b`. Retained manifest: candidate-identities.json, 20621 bytes, SHA-256 `05fee41ff3b14242c7e3ee68c4b8912c935f30497f3011f629476406d05145c5`. These identities are transcribed from the durable RS753 stdout receipt; the ignored files themselves have not been remotely inspected.

Actual RS753 aggregate marker:

`M16-C01-BINARY|assemblies=2|exact=12|finite=21|refusals=22|rows=55|nominalBridges=7|historical=3|budget=true|PASS`

## Independent physical and lock evidence

Adapt the previously qualified RS739 retained-byte verification protocol. Reopen only the exact pinned original workspace. Check the original manifest, archive lengths/hashes, actual nuspec and exact dependency pin, embedded net11 DLLs, original two-package lock closure, all three original transformed project/lock pairs, source input hashes and original consumer copies. Preserve the two frozen corpora RS742 and RS746, including exact Git blob IDs recorded in the manifest and file digests. Four Standard catalogue rows remain outside the binary scope, as qualified in RS752.

Use four fresh isolated package-only workspaces and complete/missing private feed snapshots, net11/C#15, exact Scientific direct reference only, locked restore with NuGet Audit all and nuget.org audit-only. Preserve producer SDK 11.0.101 as historical identity; resolve actual replay SDK in stable 11.0.1xx without reinstalling a superseded patch. Baseline restore and binary replay must match both exact archive/DLL/content hashes and the RS753 aggregate marker. Missing exact transitive Quantities must refuse NU1101 or NU1102; an altered Quantities lock content hash must refuse NU1403. Require refusal locks unchanged. Recover using original lock and complete snapshot in the fourth fresh cache; verify identical package identities and replay all 55 in-scope reference/refusal rows.

Rehash original archives, snapshots, manifest, transformed projects, original locks, protected source inputs, fixture and two oracles after execution. Keep selected shared feed archive roster and hashes unchanged; diagnostic identities must remain absent. No producer rebuild, reservation, new package identity, publication, provider or capability enrollment, sibling mutation, general ABI, AOT or broader platform claim. Two replays, two refusals and one same-identity recovery remain prospective until local evidence exists. VERIFY stays in progress pending durable reconciliation and bounded C01 closure. M13 and M15 stay blocked. Roadmap revision 0.1.433.

Retained verification: dotnet run --file docs/engineering/VerifyM16ChemicalQuantitiesPackageCandidates.cs -- --check
