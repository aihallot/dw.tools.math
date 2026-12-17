# RS973 — Isolated regression dependency package graph gate

## Authority and scope

RS972 succeeded at allocated attempt 2 on b3204cbf637fc5224b436f1cf570701d1a5ff8c9: 313 tests passed, zero boundary violations and zero observed warnings. One preselection refusal and one allocated validation failure are retained. The source reference Statistics → Numerics and five affected locks are reconciled. C03 RED stays done, GREEN remains in progress, VERIFY stays not-ready.

RS973 adds a local qualification gate only; it changes no product source, version, package lock, Discovery disposition, HOLD, historical provider fixture or private feed archive. Existing previews are candidate identities only, not qualified historical archive identities.

## Candidate closure

| Package | Source version | Direct dependencies |
| --- | --- | --- |
| dw.quantities | 0.2.0-preview.1 | none |
| dw.tools.math.ir | 0.3.0-preview.1 | dw.quantities |
| dw.tools.math.numerics | 0.4.0-preview.4 | dw.tools.math.ir |
| dw.tools.math.statistics | 0.4.0-preview.6 | dw.quantities, dw.tools.math.numerics |
| dw.tools.math.temporal | 0.1.0-preview.1 | dw.quantities |
| dw.tools.math.temporal.statistics | 0.1.0-preview.1 | dw.tools.math.temporal, dw.tools.math.statistics |

The validator packs with locked source restore and NuGet audit enabled. Each candidate is inspected for identity, net11 group, dependency edges and assembly presence. SHA-256 fingerprints are recorded in the local DWF validation output.

Two generated net11 package-only consumers use distinct empty package caches and a unique scratch feed below build/artifacts. Their only direct references are the exact Statistics or Temporal Statistics preview, respectively. Their complete direct/transitive lock closures, archived bytes and SHA-512 lock content hashes must match the candidates; locked replay must retain the lock fingerprint. Both executable numerical smoke oracles must pass. Audit remains enabled using the normal nuget.org audit source; no external package source is configured for the consumers.

## Gate

Local execution is required; this staged decision does not claim successful packing, restore, execution or publication. Preserve all prior HOLDs and pinned historical evidence. No GitHub execution, private-feed push, production package promotion, API admission, or regression fit implementation is authorized. After successful local evidence, implement bounded multiple and polynomial regression against the existing qualified QR seam.
