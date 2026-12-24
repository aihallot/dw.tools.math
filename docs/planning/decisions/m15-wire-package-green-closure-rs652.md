# M15 C05 T2 — Close candidate GREEN and ready independent package verification (RS652)

RS651 delivered at `e19459486a52c201b866e7e253b32d2ef13044fa`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS651/attempt-001.json) records four preparation-safe structural validations and the successful focused package construction/consumer validation, with zero boundary violations. Accept the measured evidence below; this closure does not re-open the physical files.

## Exact retained candidate identities

| Package | Version | Archive bytes | Archive SHA-256 | net11 DLL SHA-256 |
| --- | --- | ---: | --- | --- |
| dw.quantities | 20260.20261206.1001 | 16602 | `fd4cda9b1f2e1672ad19cb3858c0597857ef83a38ef1773a144e14b080ca6003` | `9862a7adec2837e25b3041384cb1a96eee84e3eafcdf9e5668570cac73ecb33e` |
| dw.quantities.expression | 20260.20261206.1002 | 13943 | `f3e15eca5e1de2cb869f2bb6fb6bbef4ba0c810deefc231b9b5b5c8c05cd12ab` | `71a2de6a98a000935d73d235e6c451ad138088a67073d911465b37dc914b18e5` |
| dw.quantities.standard | 20260.20261206.1003 | 18869 | `c0445cb2ef831602c49ea91d865f7805bcb8120ef80c7ae5ca9029cbbcd7562c` | `a76fca5ed159282e6a17d198656c180a55bb6d466768e5b12dc324f2566bac29` |

Exact dependency edges: Quantities has none; Expression pins Quantities [20260.20261206.1001]; Standard pins Quantities [20260.20261206.1001] and Expression [20260.20261206.1002]. The actual producer and consumer audited locked restores succeeded with eight isolated caches (two per workspace).

| Lock owner | Package count | SHA-256 |
| --- | ---: | --- |
| dw.quantities | 0 | `cede08d375a6b412b026cd3a06c711daa6808045098246abac7657674971ecb9` |
| dw.quantities.expression | 1 | `9d56dc3d4f276ba949d049ca6a36f51b8fb1a57cbbb54c9764a167aadb478f1b` |
| dw.quantities.standard | 2 | `933633793fe29135197655f5486beafa1a45680abae176f75d2484f0513b7a26` |
| consumer | 3 | `f71fd48ede30d02e85ff6a54a1b55d71baa2fb44f70f918e0c2680004ca57f01` |

Candidate workspace: `build/artifacts/m15-rs651-21aeb616a0314c63bdf17949f57b91ee`. The actual candidate archives are in its `feed` directory. The retained `candidate-identities.json` is 8389 bytes, SHA-256 `3ff1e9ddb70e574ab00e333e792e6bd0681a06864632bd4def7027d2ecf40d42`. It is local and ignored by Git; the measured report is the durable reference, not a reconstruction of manifest contents. Preserve the original bytes and the original consumer lock. Do not pack or rebuild these packages under the selected identities.

The frozen [consumer](../../engineering/fixtures/M15WireBinaryConsumer.cs) and [RS640 oracle](../evidence/m15-minimal-wire-oracles-rs640.json) retained their exact hashes from RS649. The consumer matched all three physically loaded DLL hashes, executed 12 positive vectors in three cultures (36 executions), 43 decode refusals, six encode refusals and exact Expression arithmetic (1/2). Shared-feed preservation and NuGet Audit passed. These are bounded Windows/net11 candidate observations, not actual shared-feed availability, recipient adoption or general platform/AOT qualification.

RS652 closes M15-W01-C05-T2-G and readies M15-W01-C05-T2-V only. T2 and C05 remain in progress.

## Independent VERIFY boundary

Re-open the exact original manifest and three archives from the recorded candidate workspace. Refuse missing, redirected, substituted or changed bytes rather than build replacements. Compare manifest length and SHA-256 to RS651, then independently inspect archive lengths, SHA-256, nuspec identities/exact dependencies and actual embedded net11 DLLs. Reconcile producer/source identity claims as retained evidence, not rebuilt equality.

Use fresh isolated package-only workspaces, copy only the exact candidate archives into a new private snapshot, and use the exact retained consumer lock bytes from the verified manifest. Require a single exact Standard reference, no ProjectReference or ambient resolution, SDK 11.0.100, net11/C#15, NuGet Audit all and explicit isolated feed/cache. Independently validate the locked graph, NuGet content hashes, cached archives/DLLs, unchanged lock and actual loaded DLL identities; execute the unchanged frozen fixture and oracle again. Exercise candidate-specific missing exact core and altered lock-hash refusals and recovery of the original lock, reusing the qualified RS649 negative-control pattern. Preserve the candidate originals and historical RS637 shared-feed cohort. Distinguish same-identity recovery from installed-product rollback. No build of any Math package, no publication, no new version selection or provider/consumer cutover.

Independent candidate verification is a prerequisite, not authorization for publication. Review current shared publisher compatibility and existing scoped rights separately, require explicit owner approval of the exact immutable cohort before real promotion, then perform independent actual-feed readback. EXT-MATH-WIRE remains HOLD until the required package-only availability evidence is accepted. M13 remains blocked and final Discovery/M20 gates remain intact.
