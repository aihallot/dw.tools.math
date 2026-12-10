# M16 W02 C03 — Independent retained electrochemistry diagnostic package verification (RS781)

RS780 delivered at `99f0ec4d1fe4fe8e83cb110845fca16aba114e17`, attempt 001, first-pass success, executor 0.1.82. Actual SDK 11.0.101, exact graph Scientific -> Core, audited locked restores, 42 categorized records and unchanged shared feed.

| Package | Diagnostic version | Bytes | Archive SHA-256 | DLL SHA-256 |
| --- | --- | ---: | --- | --- |
| dw.quantities | 20260.20261210.1001-rs780 | 32958 | `79ba5b642488cf8dd4ac4191522c313e8fae8bf69d22bb0636922948d0a33edf` | `b313f6d86796d2bb280bba33c5358af82daa0a55600af1a80d87d1ca403b568b` |
| dw.tools.math.scientific | 20260.20261210.1002-rs780 | 71716 | `1b6484fcb0794ef9706c422d44509dfef18dfe4be7939db930942faa7369f9bd` | `aa92cbc48dfb05080bc7a1346fa924be9066408d98f5918bf28bedc49e5f0f44` |

Retained root: `build/artifacts/m16-rs780-39516b1c6fac4b4a90afeddb28d707ac`. Identity manifest: 22422 bytes, SHA-256 `6aee31c367a04924a89c8dae68e841403c979e3e6b90a1d70203fc9861b1129d`. Original consumer lock SHA-256 `6f743c0e54ca36b6f273552513870340f0764b323965a2ee0bb6479b41588cab`; both original producer lock identities are pinned in the independent verifier.

Reuse the delivered RS768 recovery protocol, adapted to the actual measured RS780 identities rather than rebuilding the producers. Reopen exact manifest, two archives, nuspec graph, embedded DLLs, retained projects and locks, original fixture, frozen RS771 oracle and RS776 disposition. Reconstruct only independent package-only consumer workspaces with fresh caches and audited locked restores, using copied immutable bytes. Check baseline and same-identity recovery, missing exact Core refusal (NU1101/NU1102) and altered lock content hash refusal (NU1403); preserve each lock and all original bytes. Replay the 42 categorized records and exact loaded DLL markers in both successful cases; three typed records remain documentary attestations of retained compiler evidence, not new compiler tests.

Expected final marker: `MATH-RS781-VERIFY|sdk=<actual stable 11.0.1xx>|producerSdk=11.0.101|packages=2|edges=1|binaryReplays=2|refusals=2|recoveries=1|freshCaches=4|audit=true|originalsUnchanged=true|sharedFeedUnchanged=true|rebuild=false|publication=false|reservation=false|PASS`.

Local command: `dotnet run --file docs/engineering/VerifyM16ElectrochemistryPackageCandidates.cs -- --check`.

Actual retained recovery evidence remains pending. VERIFY stays active until separate durable reconciliation and bounded C03 closure. No production mutation, shared-feed write, new package reservation, promotion/publication or registry admission. M13/M15 remain blocked. Roadmap target revision 0.1.460.
