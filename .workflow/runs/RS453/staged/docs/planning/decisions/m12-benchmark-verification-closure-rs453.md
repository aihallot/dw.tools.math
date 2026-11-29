# M12 — Bounded benchmark Verification closure (RS453)

RS452 succeeded on its first allocated attempt after one preselection compilation refusal, not first-pass. DWF 0.1.82, ten preparation validations, focused exit 0 and no boundary violation. [Result](https://github.com/aihallot/dw.tools.math/commit/505f92ebea0fb5bccde880a88e7d00717da4cc03), [receipt](https://github.com/aihallot/dw.tools.math/blob/505f92ebea0fb5bccde880a88e7d00717da4cc03/.aura/workflow/reports/RS452/attempt-001.json), [initial refusal](https://github.com/aihallot/dw.tools.math/commit/56f0c85f478449b27f9299c30e849ac2a3e4936a), [verification ledger](../../engineering/m12-benchmark-verification-evidence-rs452.json).

## Accepted bounded evidence

RS447/448 established three independent numerical oracles and five negative controls; RS449 retained 63 measurements across three workloads and three fresh process launches, plus three startup observations, host/memory and allocation data. RS450 ran 35 selected tests with two actual locked audited collector reports. RS452 verified 944 retained source, lock, binary, report and related artifact hashes, recomputed measurement summaries, checked attachment and TRX rosters and passed ten negative controls. No measurement replay or runtime package change.

| Assembly | Line root covered/valid | Unique class source-line covered/valid | Branch root covered/valid | Independent detail |
| --- | ---: | ---: | ---: | --- |
| dw.quantities | 70/365 | 70/365 | 20/204 | Lines reconciled; branch mapping limited |
| dw.tools.math.statistics | 185/522 | 185/521 | 129/306 | Line overlap or method-only limitation; branch mapping limited |

The root counts are exact collector observations verified against their retained report identities. The Statistics source-line projection differs by one denominator; do not treat it as a reconstructed denominator or infer the precise cause beyond the observed overlap/method-only limitation. The branch detail exposes zero reconstructable class branch totals, not zero executed or coverable branches. Neither assembly has independently reconstructed branch denominators. The accepted C02 recipe requires actual branch evidence and reported limitations, not full independent collector reconstruction; the root evidence plus retained artifact checks therefore satisfies the bounded laboratory acceptance. No merged metric, full-solution coverage, performance improvement, new API claim or mutation score. For later coverage comparisons that require full independent line/branch accounting, separately qualify a collector/report format that exposes sufficient detail before claiming it.

RS453 targets completion of Verification, task and C02 only and readiness of C03 RED. Canonical lifecycle closure remains pending its durable receipt. Preserve M13-W01-C02 full public API accounting and the independent M11 publication boundary.

## C03 RED entry

Read existing compatibility and budget contracts, exact golden fingerprints, negative limit/overflow oracles, approximate error budgets, current source and historical public API/Discovery qualification. Identify the existing reusable tests and a bounded independent gap or negative oracle before implementing changes. Do not widen numerical budgets, run a broad certification by default, or modify the production hot paths in RED. Qualify the relevant existing exact/approximate boundary and record the precise limits of historical evidence versus current observations.
