# M16 C02 — Independent retained mechanics diagnostic package verification (RS699)

RS698 delivered at `b43f6b92ca4b70c2c3b21ada3154c4c24e1c86d2`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS698/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS698/preparation-proof.json) attest two isolated diagnostic archives, six fresh audited caches, an exact one-edge package graph, a package-only consumer, four structural checks and no mutation-boundary violations.

## Exact retained identities

| Package | Diagnostic version | Archive bytes | Archive SHA-256 | net11 DLL SHA-256 |
| --- | --- | ---: | --- | --- |
| dw.quantities | 20260.20261208.1001-rs698 | 24343 | `e086e31e325f019eedb61f66b895f618dccedaeac1b8584880c1073ecf1aa7d2` | `f2870fde065711e3c5e540fa84472a1ac21716ca38358c3af8ced5e0cc84e5b0` |
| dw.tools.math.scientific | 20260.20261208.1002-rs698 | 49639 | `57a0044cf4b6a61add7ea560ce7c50961439c07bb9c7eeca29840fb25b472ea2` | `bdbf69a908d2f3953294e6ab8fa66358aaf49eb45e001c801528aff157c59fcf` |

Total original archive bytes: 73982. Scientific pins Quantities exactly. The consumer references Scientific directly; Quantities is transitive.

| Lock owner | Package count | SHA-256 |
| --- | ---: | --- |
| dw.quantities | 0 | `cede08d375a6b412b026cd3a06c711daa6808045098246abac7657674971ecb9` |
| dw.tools.math.scientific | 1 | `4830f0eb934760e5d37b809b40b3fb2adf66009f0575f58f93b6cc37382a3175` |
| consumer | 2 | `db492ec30e9d5a758494580368bbc1bf8c5fb32b61475129c8da15510d66e806` |

Original workspace: `build/artifacts/m16-rs698-9c25ddba5a4c443ab73c57cfc64a1572`. Retained manifest: `candidate-identities.json`, 13094 bytes, SHA-256 `fd1df924a9dbb9c5cc7c42f96afca0a96dfc5ac7da349ee63e8097a5672bd27d`. These identities are transcribed from the actual RS698 receipt, not a remote read of the ignored files.

Actual RS698 consumer marker:

`M16-MECHANICS-BINARY|assemblies=2|relations=24|kinetic=4|plate=1|refusals=19|contrastKinds=3|historical=3|budget=true|PASS`

## Independent physical and lock evidence

Adapt the previously qualified RS686 retained-package verification recipe, not its historical package identities. The [verification probe](../../engineering/VerifyM16MechanicsPackageCandidates.cs) reopens only the exact original manifest, archives, transformed projects and original locks from the pinned workspace. Verify archive length, SHA-256, actual nuspec identity and exact dependency pin, embedded net11 DLL, original two-package lock closure, project and lock hashes, and original source inputs. The immutable [fixture](../../engineering/fixtures/M16MechanicsBinaryConsumer.cs) and [oracle](../evidence/m16-mechanics-reference-oracles-rs689.json) have Git blobs `6a2b1f170ef14674dc6c2b98864d6b7e94ed323c` and `667219faf85a0d78a4dafe8b141955e995ad5d0a`; verify their byte digests against the pinned manifest.

Use four fresh isolated package-only workspaces and complete/missing private feed snapshots, SDK 11.0.100/net11/C#15, exact Scientific direct reference only, locked restore with NuGet Audit all and nuget.org audit-only. Baseline restore and binary replay must match both exact archive/DLL/content hashes and the RS698 oracle marker. Missing transitive Quantities must refuse NU1101 or NU1102; an altered Quantities content hash must refuse NU1403. Require both refusal locks unchanged. Recover using the original lock and complete snapshot in a fourth fresh cache; verify identical package identities and replay the unchanged fixture.

Rehash the original archives, snapshots, manifest, transformed projects, original locks, fixture and oracle after execution. Keep selected shared feed archive roster and hashes unchanged; both diagnostic identities must remain absent. No producer rebuild, new package identity, reservation, publication, provider or capability enrollment, sibling mutation, installed rollback, general ABI, AOT or broader platform claim. Two replays, two refusals and one same-identity recovery remain prospective until local evidence exists. VERIFY stays in progress pending durable reconciliation and bounded C02 closure. M13 and M15 stay blocked. Canonical roadmap revision 0.1.378.
