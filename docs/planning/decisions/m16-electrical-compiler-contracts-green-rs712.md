# M16 C03 — Actual electrical compiler contracts (RS712)

RS711 delivered at `81f601699d11813a371d727673ae00e34aa0984c`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS711/attempt-001.json) records 78/78 Scientific and 62/62 Quantities cases, four structural checks and no boundary violations. The selected exact and finite response implementation slices have measured focused evidence; GREEN remains open.

Adapt the established isolated source-built binary consumer protocol of [RS695](m16-mechanics-compiler-contracts-green-rs695.md) in [VerifyM16ElectricalCompilerContracts.cs](../../engineering/VerifyM16ElectricalCompilerContracts.cs), preserving its historical script (Git blob `46a071b80d10ab464910d15d3f11dc9491210705`) and receipt. Build the actual Scientific project and its sole Core dependency using SDK 11.0.100, net11.0/C#15, Release, locked audited restore, no incremental build, warnings as errors. Pin both source trees, locks and four build policy files, copy exact DLL bytes into an isolated ignored build/artifacts workspace, verify consumer/runtime byte identity and the independent package-free consumer lock. No prototype types, linked source, product project edits or publication.

One positive consumer exercises all 48 exact named methods (10 DC, 17 storage, 15 field/flux, six AC), four finite response methods and four retained Ohm operator forms in ten ordered runtime markers. Typed assignments and independently selected literal values demonstrate signed exact power, nonnegative dissipation, constant energy/charge transfer, positive linear storage inverses, field and flux orientation, linked-flux induction, exact impedance pair and rational/nonrational magnitude recognition. The four finite responses compare with representative frozen analytic values using the fixture comparison tolerance only, not a general error guarantee. The explicit bridge/default control observes equal-dimensional but distinct nominal kinds.

Each of the 26 negative programs is compiled separately against the same actual DLLs. Require a nonzero exit, only the expected diagnostic at the single offending source location and no unrelated restore/build error. Negative programs are never executed.

| Diagnostic | Cases |
| --- | ---: |
| CS0029 — disallowed implicit conversions or wrong result | 14 |
| CS0019 — unadmitted arithmetic and cross-kind addition | 5 |
| CS1503 — wrong typed arguments or out type | 6 |
| CS1061 — no scalar impedance BaseValue | 1 |

Retain 140 measured RS711 focused cases by pinning source and test trees rather than automatically replaying broad tests. Record two actual assembly hashes, ten positive markers, 27 compiler case records and a bounded report hash/path. One focused compiler validation plus four structural checks expected. Compiler success has not yet been measured. No new public types, graph, locks, provider, catalogue, wire, registry/Discovery enrollment, package publication or sibling mutations.

After measured compiler qualification, perform complete scoped additive API/member disposition and stable law-ID mapping before GREEN closure and independent verification. M13 and M15 stay blocked. Canonical roadmap revision 0.1.391.
