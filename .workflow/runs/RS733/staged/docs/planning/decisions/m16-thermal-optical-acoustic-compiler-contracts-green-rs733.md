# M16 C04 — Actual thermal, optical and acoustic compiler contracts (RS733)

RS732 delivered at `41918c0c715db67fd9a331ba995dc3a16379b601`, attempt 001, first-pass success, executor 0.1.82. Actual two Core and three Scientific cases, four structural checks, no boundary violations. Verified 22 exact nominal kind/bridge rows plus one approximate referenced result, six bidirectional tagged Kelvin rows, 27 actual refusal witnesses (five tagged/nominal and 22 law boundaries), 105 reference attributions and nine retained GREEN receipts. The immutable RS732 ledger's pending dispositions are resolved by the RS732 report, not rewritten. Prior corrected RS729 remains first-pass failure. GREEN remains active, VERIFY not ready.

Adapt the established isolated source-built binary consumer protocol of RS712, without editing its historical script (Git blob `19445b7286c680c0be51026fe0b7f2e83a40ccfa`). Build Scientific and its sole Core dependency with the actual stable SDK selected by committed global.json: minimum 11.0.100, latestPatch, no prerelease. Verify the resolved 11.0.1xx SDK rather than requiring the superseded patch, and require the isolated consumer to resolve the same SDK. net11.0/C#15, Release, locked audited restore, warnings as errors, no incremental build. Copy and hash the two actual DLLs; isolate the package-free consumer, lock its restore, verify copied binary identities, and pin both source trees, locks and build policy files. No linked production source, prototype redeclarations, product project mutation or package publication. Standard catalogue conversion remains independently measured in RS732; the compiler consumer deliberately covers Core and Scientific only, including the tagged Kelvin nominal bridge, not a new Standard dependency graph.

One positive consumer exercises all 25 selected exact and three finite named Scientific directions with explicit typed assignments, plus all 22 exact nominal explicit bridges and both tagged Kelvin bridge directions. Thirteen ordered runtime markers cover capacity, sensible heat, calorimetry, first-law balance, reversible isothermal entropy, periodic waves, ordinary medium speed, finite thin lens, acoustic transfer, bounded Snell, referenced sound level, nominal bridges and tagged Kelvin. The two finite result contracts retain statuses, rule/provider identities, approximate values and explicit nonpartial refusals; literal comparisons are bounded comparisons only.

Each of 41 compile-negative programs is compiled separately against the same actual DLLs. Require nonzero exit, only the expected diagnostic at the single offending source location and no unrelated restore/build error. Negative programs are never executed.

| Diagnostic | Cases |
| --- | ---: |
| CS0029 | 23 |
| CS0019 | 5 |
| CS1503 | 9 |
| CS7036 | 2 |
| CS1061 | 2 |

The selected negative cases cover cross-kind conversions, exact/approximate coercions, unsupported operators, incompatible method arguments, missing reversible process/reference declarations, and absent exact-result members. Record actual SDK, two assembly hashes, 13 positive markers, 42 compiler case records and a bounded report hash/path. The report remains a local ignored build artifact; its receipt markers and hash are durable, not a claim of package qualification. One focused compiler validation and four structural checks expected. Preserve prior source, tests, reference corpora and receipts; no unnecessary replay of previously measured numerical suites. Compiler outcome is pending local execution.

After measured compiler qualification, perform scoped additive API/member disposition and stable documentary law-ID mapping before GREEN closure. Independent API/numerical/Discovery and diagnostic exact archive/package consumer and retained-byte qualification remain open. No new capability admission, publication or sibling mutation. M13 and M15 stay blocked. Stable latestPatch policy retained. Roadmap revision 0.1.412.

Compiler: dotnet run --file docs/engineering/VerifyM16ThermalOpticalAcousticCompilerContracts.cs -- --check
