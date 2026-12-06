# M15 C05 T2 RED — Freeze the binary wire consumer and exact acquisition controls (RS649)

RS648 delivered at `1c1cd51431936a43584328add799d3f7e72784c4`, attempt 001, first-pass success, executor 0.1.82. Actual NUGET_LOCAL observation matched three historical archives (42,302 bytes), three net10 DLL hashes, three dependency edges and absence of all new wire types; current net11 source has three corresponding package IDs and three project edges. T2 and RED remain in progress.

## Independent candidate consumer contract

Freeze [M15WireBinaryConsumer.cs](../../engineering/fixtures/M15WireBinaryConsumer.cs) and reuse the unchanged [RS640 oracle](../evidence/m15-minimal-wire-oracles-rs640.json). No new oracle corpus, no copied codec implementation, no test-framework dependency. The future isolated net11/C#15 executable must have only an exact Standard PackageReference, a complete three-package exact lock, and no ProjectReference or sibling checkout dependency. Its four arguments are the exact oracle file and the independently inspected core, Expression and Standard DLL SHA-256 values, in that order. It must compare all three actually loaded binary identities, run the 12 positive literal vectors as encode/decode/replay in three cultures, all 35 invalid vectors and four byte vectors in both codecs, six selected invalid encode cases, and exact Expression arithmetic. Actual counts must be emitted by the compiled consumer, not inferred from source qualification. The fixture obtains expected values from the independent expected-only JSON, not from either production encoder.

The frozen fixture is not compiled against current source in RED. It will be compiled and executed against the actual candidate packages in GREEN and independently replayed during VERIFY. RS649 records fixture and oracle SHA-256; those exact inputs must be retained for later runs.

## Actual RED acquisition controls

Reuse the retained RS637 recipient packet's exact historical archive identities and lock bytes, already qualified by Tools RS551/RS552. Copy only the three named exact archives into a disposable isolated flat feed, checking archive bytes and SHA-256 against the retained evidence. Never mutate the shared feed. Use a fresh project per case, one exact historical Standard PackageReference, SDK 11.0.100, net11, C#15, warnings as errors, isolated package/HTTP cache, locked restore, and NuGet Audit all with nuget.org only as an audit source. Restore from the explicit disposable feed only.

1. Complete historical graph: locked restore succeeds; original lock bytes, three restored archive/DLL SHA-256 identities and exact locked package closure match. Compile a minimal sentinel using all three new wire type names; require compiler refusal identifying those types (CS0246), not a restore or unrelated compiler failure.
2. Missing exact core transitive package: use a distinct snapshot without core, fresh project/cache and original lock; require NU1101 or NU1102 for core, no fallback and unchanged lock.
3. Changed lock content hash: alter only the core contentHash in a disposable copy of the exact lock; require NU1403 with the complete feed, and preserve the altered lock on refusal.
4. Recovery: restore the original lock and all three exact archives in a distinct fresh cache; verify the exact archive/DLL identities and unchanged lock. This is same-identity recovery, not installed-product rollback.

Recheck the three original shared-feed archive hashes. Record exit codes, diagnostic markers, lock and fixture/oracle hashes, and actual outcome. No new candidate, version selection, publication, consumer cutover or provider qualification. This uses the historical cohort for negative controls only; no claim that old binaries implement wire. After actual delivery, reconcile RED evidence and ready GREEN only if all controls succeeded. EXT-MATH-WIRE remains HOLD; M13 remains blocked.
