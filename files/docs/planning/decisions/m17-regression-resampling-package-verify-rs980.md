# M17-W01-C03 — Current isolated candidate package verification (RS980)

## Authority and scope

RS979 delivered 359 passing tests at allocated attempt 1 (first invocation) on 2080d2fa2369f09430df59efd7d6e8c10b7385cb with executor 0.1.83, five preparation validations, no observed warnings and no mutation boundary violation. See [report](../../../.aura/workflow/reports/RS979/attempt-001.json) and [proof](../../../.workflow/runs/RS979/preparation-proof.json). RED and GREEN remain done; VERIFY and both parent nodes remain in progress. No completion achievement is declared.

## Qualification

Reuse the [RS973 graph validator](../validate-m17-regression-package-graph.cs) with the explicit `--verify-regression` mode. The original no-argument smoke mode remains available; RS973 historical receipts and archived source remain unchanged. The six ephemeral candidate package identities and graph are unchanged from [RS973](m17-regression-package-graph-rs973.md). Build the current source with locked restore and NuGet audit enabled. Observe the actual stable SDK 11.0.1xx and require the same selected SDK in each isolated consumer.

The two package-only consumers use distinct empty package caches and the unique scratch feed. Require the exact net11 package closure, direct/transitive dependency roles, candidate archive SHA-256 identity, lock SHA-512 content hashes and unchanged lock fingerprint after locked restore. In addition to existing smoke behavior:

- Statistics direct consumer: nonorthogonal multiple fit (2, 3, -4; SSE 4), cubic fit (1, -2, 1, 2; SSE 70), intercept-free logistic fit with analytic log odds and observed score, frozen bootstrap indices, serialized checkpoint continuation into permutation, insufficient raw-draw budget refusal.
- Temporal Statistics direct consumer: retain half-open window aggregate; exercise the transitively supplied polynomial fit with coefficients (1, 2).

Numerical tolerances are acceptance tolerances, not rigorous error bounds. Exact replay does not claim cryptographic security. Candidate bytes and the observed SDK are recorded by the local gate; no archive identity is claimed before execution. No private feed publication, release, AgentCallable or BrokerReady admission, source dependency change, package version change or HOLD lift. Preserve the 359 retained focused controls and the five existing structural validations.

## Next bounded step

After local success, classify the delivered API/Discovery surface as appropriate under existing authority; no automatic promotion. VERIFY remains open.
