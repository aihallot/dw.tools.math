# M15 C05 T2 — Close package RED and ready the coherent net11 candidate (RS650)

RS649 delivered at `96bffd6c21c0ba1b959b49866b14897ed491a91d`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS649/attempt-001.json) records four preparation-safe structural validations and one successful focused acquisition validation, with zero boundary violations. RS648 had independently matched all three historical archives and net10 DLL hashes (42,302 bytes, three exact dependency edges), confirmed absence of the wire types and observed the current three-package net11 source graph.

## Accepted RED evidence

| Observation | Actual result |
| --- | --- |
| Exact historical graph, locked restore | Three archive/DLL pairs matched |
| Historical compile refusal | CS0246 for all three new wire types |
| Missing exact core transitive | NU1101; lock unchanged |
| Altered core lock content hash | NU1403; altered lock unchanged |
| Same-identity recovery | Three exact packages, fresh cache, original lock unchanged |
| Audit and shared feed readback | Audit enabled, four isolated caches, shared archive identities preserved |

Original historical lock SHA-256: `e83143954e22ecf0e04dec7d867a479e62ed5dd5c0da1eb96242ec777f3f19e3`.

Frozen [independent binary consumer](../../engineering/fixtures/M15WireBinaryConsumer.cs) SHA-256: `b115cc2e31ed35b4acb894e8e68bfbdf2c041f7307621a8f63eaaab86404e031`.

Unchanged [RS640 expected-only oracle](../evidence/m15-minimal-wire-oracles-rs640.json) SHA-256: `bf9b116203dad23c82b63e09f270c7a0640a166df9d1d9a748dc93144e5bce47`.

The fixture is frozen, not yet compiled or executed against new binaries. No candidate archive or version exists by virtue of this RED result. The old-API sentinel and negative acquisition controls qualify the bounded historical refusal/recovery boundary, not a production rollback or new candidate compatibility.

RS650 closes M15-W01-C05-T2-R and readies M15-W01-C05-T2-G only. T2 and C05 remain in progress; VERIFY remains not-ready.

## GREEN admission and exit criteria

Reuse the [RS573 isolated net11 projection](m12-modernized-package-candidates-rs573.md) and the existing [RS649 locked acquisition isolation](m15-wire-package-red-consumer-controls-rs649.md). Do not build a parallel generic NuGet platform. Project-specific candidate orchestration must retain existing source project identities and exact historical packages, and use only temporary producer copies with exact PackageReferences replacing ProjectReferences. No production source, project version, lock, shared configuration or sibling mutation.

Build in dependency order: dw.quantities, dw.quantities.expression with an exact new core pin, then dw.quantities.standard with exact new core and Expression pins. Each of the three requires its own coherent new immutable calendar identity. Use the existing creation-date/ordinal policy (20260.YYYYMMDD.1001–1999) and current owner-approved selection rules; inspect existing local candidate and published identities before selection and refuse a collision. Do not select, promise or reserve an unbuilt version in RS650. Preserve all prior exact historical archives and do not use the historical preview or old core dependency in the new graph.

The GREEN run must retain the actual selected versions, local candidate workspace, source and transformed project identity hashes, initial and locked restore evidence, complete exact nuspec graph, net11 DLL/producer and archive hashes, and a candidate manifest for independent reuse without rebuilding. Use SDK 11.0.100, C#15, isolated feed/cache, locked restore and Audit all; official nuget.org is audit-only. Require the exact three-package lock and verify actual cached archive/DLL identities. In a separate package-only consumer with only the exact Standard reference, compile and execute the unchanged frozen fixture and oracle with independently obtained DLL pins. Require 12 positive vectors in three cultures (36 executions), 43 decode refusals, six encode refusals and exact Expression arithmetic, plus all three loaded DLL identities. The counts are expected until observed. Retain the prior archive fingerprints and verify shared-feed preservation.

GREEN will produce candidate bytes only. VERIFY must independently acquire and replay those exact bytes from fresh caches, without rebuilding or changing the frozen fixture. Review shared NuGet publisher compatibility and rights separately; any real private promotion needs explicit owner authorization, exact-byte publication and independent actual-feed readback. Do not claim public rights, recipient adoption, native AOT or general platform support. EXT-MATH-WIRE remains HOLD; EXT-MATH-PACKAGES historical acceptance, M13 block, and final Discovery/M20 gates remain intact.
