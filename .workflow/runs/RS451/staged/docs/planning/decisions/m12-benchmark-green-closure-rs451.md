# M12 — Benchmark laboratory GREEN closure (RS451)

RS450 succeeded in attempt 002 under DWF 0.1.82 after one allocated validation failure, with ten preparation validations, one focused validation and no boundary violations. [Result](https://github.com/aihallot/dw.tools.math/commit/f6dd19cef9ecf9ad3480470e11dde78aa32b84c9), [durable report](https://github.com/aihallot/dw.tools.math/blob/f6dd19cef9ecf9ad3480470e11dde78aa32b84c9/.aura/workflow/reports/RS450/attempt-002.json), [original failure](https://github.com/aihallot/dw.tools.math/commit/a9cb774f4dc01d316f7bf68dec70598567f4c2f4), [exact coverage evidence](../../engineering/m12-benchmark-coverage-evidence-rs450.json). Preserve RS449's distinct preselection failure and RS450's allocated correction lineage.

## Measured GREEN boundary

- RS447/448: three numerical oracles and five negative controls, pinned source/binary identity and collector package content identity.
- RS449: 63 repeated samples over three workloads and three fresh measurement launches, three startup observations, process memory and allocation evidence; retained report 21520 bytes, SHA256 f8f7692b3432e8729f4a9fa6bc2b91a154c98c970a8125c876bae766d81de2c5. No performance improvement claimed.
- RS450: exact measurement rehash and recomputation, no benchmark replay, 35 selected tests passed under locked audit-enabled restore. The observed Cobertura correction identifies two identical physical copies and one logical report for each assembly, with one TRX attachment link each. The original attempt remains failed.

| Assembly | Selected tests passed | Lines covered/valid | Branches covered/valid |
| --- | ---: | ---: | ---: |
| dw.quantities | 9 | 70/365 | 20/204 |
| dw.tools.math.statistics | 26 | 185/522 | 129/306 |

These are actual collector-reported counts for two independently filtered assembly reports, not full-suite coverage or mathematical correctness. Do not combine them into an asserted solution-wide metric or set a performance/coverage threshold after observing the results. Preserve the raw report digests and all source, assembly, PDB, TRX and settings identities. The complete API accounting remains deferred to M13-W01-C02. MATH-XR-007 and MATH-XR-008 remain independent unresolved requests.

RS451 targets native GREEN closure and Verification readiness only. Canonical version 0.1.214 records the evidence projection; canonical closure/readiness reconciliation awaits the durable RS451 result.

## Independent Verification entry

The next focused run must independently read the exact retained RS449 and RS450 reports, verify their hashes, source/lock/tool/assembly identity and complete sample/attachment rosters, recompute all raw measurement summaries and the actual coverage root counts, cross-check covered/valid lines and branches against the available source/class line records and report scope without double-counting nested method/class line entries. Verify the TRX exact test/class roster and collector attachment identities, including duplicate-copy rules. Refuse drift, missing/ambiguous evidence, inconsistent counts or unsupported report shape; use bounded independent negative controls on in-memory or isolated copies (altered sample, digest, missing/duplicate report, changed count or source association). Do not modify original artifacts. Reconcile historical API/Discovery identity and the M13 gate against pinned source, existing historical qualification and the exact admitted new engineering paths. No new optimization, product changes, package publication or automatic replay of timings/tests. If the collector does not expose sufficient independent line/branch detail, record the limitation and do not invent a reconstructed denominator. Complete C02 only after actual Verification success.
