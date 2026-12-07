# M16 C01 — Isolated diagnostic metrology package consumer qualification (RS685)

RS684 delivered at `f181fe83bcd7ae0ad17279c4dd730d9ef0fd67db`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS684/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS684/preparation-proof.json) attest 34/34 core, 79/79 symbolics, 187/187 scientific and 36/36 statistics cases (336 scoped tests), eleven structural checks including six read-only Discovery checks, and no mutation-boundary violations. The actual compiled rosters contain 30 core, 18 Standard and 75 scientific types; all thirteen new metrology/root public type shapes passed. The observed independent signed Gram projection yields variance 180 and null-space zero, and the pairwise-valid indefinite matrix refuses despite a positive selected projection.

The source-built DLL identities reported by RS684 are:

| Assembly | SHA-256 |
| --- | --- |
| dw.quantities | `6ea9dc946edf512fe955c829a88fdd69811a273dc0b200c10e66dc026d10e2ef` |
| dw.tools.math.ir | Not separately reported by RS684 |
| dw.tools.math.symbolics | `a02ee5c5a75ebe14addb3c085fe039b14218a8a906702701b4ebb0ae360eca80` |
| dw.tools.math.scientific | `d9dc1bf284d4095220edf1e958ef801e3a8af3d969ff210f46b405a6873c408b` |

These are source-build observations, not the expected hashes of a new isolated package build. Keep the [RS683 source-pinned API disposition](../../discovery/qualification/m16-metrology-api-disposition-rs683.json) immutable; its scoped compiled shapes are now supported by RS684, not exhaustive metadata accounting.

## Bounded package graph and reuse

Reuse the qualified RS651 isolated producer, exact pin, locked restore, content hash and binary identity recipe, including the RS573 convention of diagnostic prerelease labels. The historical run-specific probes remain immutable; the new metrology probe adapts only the selected graph, diagnostic identity, transitive closure and consumer fixture. Do not construct a second generic publishing platform.

The smallest coherent graph contains four packages and three direct edges: Quantities has none; IR pins Quantities; Symbolics pins IR; Scientific pins Quantities. Symbolics' closure also contains Quantities. The separate package-only consumer references exact Symbolics and Scientific only, with IR and Quantities resolved transitively. No ProjectReference, sibling checkout, ambient feed resolution or historical archive reuse under a new identity. Copy the tracked sources to a fresh ignored build/artifacts workspace, replace project references only inside the producer copies, preserve production projects/locks, and use stable SDK 11.0.100/net11/C#15. Select unused local creation-date diagnostic versions with suffix `-rs685`; these are nonrelease candidate identities, not publication version reservations. Refuse collisions, never overwrite prior archives. NUGET_LOCAL is read only for collision and before/after preservation checks; no shared-feed write.

For each producer and the consumer, generate a fresh lock and replay locked restore in a second isolated cache, with NuGet Audit all and nuget.org audit-only. Verify exact nuspec edges, closed direct/transitive lock graph, NuGet content hash, packed/producer/cached DLL SHA-256 and archive hash, and retain the actual candidate manifest and original consumer lock. The package graph is closed against the new diagnostic identities, not old source preview versions.

## Frozen oracle and package-only consumer

Use the unchanged [RS676 expected oracle](../evidence/m16-metrology-reference-oracles-rs676.json) (Git blob `6f048dca3f2a66819dff392baea7666a047f4f3a`). The fixture [M16MetrologyBinaryConsumer.cs](../../engineering/fixtures/M16MetrologyBinaryConsumer.cs) uses actual public compiled APIs, checks all four loaded DLL identities against the archive hashes, and independently compares literal oracle values: seven exact definitions, three measured estimates, two derived constants; seven accepted and six refused covariance matrices; seven root representations, including exact and irrational electrical presentations; three reporting and three reference error cases. Three exact core controls, three historical symbolic solution-status controls, and one historical exact scientific control complement the ledger. Verify the retained fixture and oracle byte hashes before/after execution and record them in the candidate manifest. Expected aggregate marker:

`M16-METROLOGY-BINARY|assemblies=4|constants=12|varianceAccept=7|varianceRefuse=6|roots=7|reports=3|errors=3|coreControls=3|symbolic=3|historical=1|PASS`

No universal package/ABI, AOT/trimming, platform, public publication or installed-product rollback claim. RS685 builds only new local diagnostic candidate archives and exercises the package-only consumer. Actual archive identities, lock digests and observed results remain pending. Independently re-open exact retained bytes and replay with fresh caches before C01 closure, without rebuilding. M13 and M15 stay blocked; prior exact promotion dossier, archive identity and held publisher boundary remain intact. VERIFY stays in progress. Canonical roadmap revision 0.1.364.
