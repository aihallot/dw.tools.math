# RS1065 — Implement bounded CSR/CSC sparse storage GREEN

Authority: d4c2d4b31298dd03bcb10877303eef23e7de7815; durable RS1064 attempt 1, executor 0.1.85, first-pass success, 28 tests, no boundary violation. RS1058 exact contract, RS1063 cost disposition and RS1064 readiness are binding. Only M18-W01-C03-T1-G transitions ready -> in-progress; RED stays done; verification and all other HOLDs remain deferred. No completion achievement.

## Implementation boundary

Add only the four admitted methods to existing SparseMatrix64 in src/projects/dw.tools.math.numerics/NumericalMatrices.cs; preserve all existing code outside the insertion, existing private immutable coordinate constructor, shape and finite-value validation, and no new public type, provider, dependency, sort, dense intermediate or copy pass. The private import/export cores execute the bounded row-major/column-major recipe and share their actual loops with a per-call optional private observer. Public calls pass null and allocate no observer. No public instrumentation or global state. Import validates all lengths/offsets/indices/values before materialization; compressed ownership transfers through exact-capacity immutable builders. Refusals follow RS1058 and no result is written for invalid import.

The four methods are ordinary developer-facing CLR APIs (Documented disposition); no AgentCallable, BrokerReady, package publication, external admission, manifest change or broader provider selection. Formal API inventory and Discovery disposition remain part of the separately gated VERIFY. No new dependencies or localization impact.

## Local qualification

New fixture tests/projects/dw.tools.math.numerics.tests/M18SparseStorageGreenTests.cs: direct typed calls and compiled signatures, independent dense oracle, eight measured cases including extreme binary64 values, 682 exhaustive occupancies, 58 frozen refusals in both directions, ownership and replay. Historical RED and candidate fixtures stay byte-identical; only historical missing-operation test is excluded from live qualification after implementation. Retain the other seven RED tests, all 17 M3W01C02 tests, and all three candidate tests. Expected focused total: 31 tests (4 new + 27 retained). Actual result must come from the operator report.

Measurements: five samples per direction after three warmups; no reflection, observer, oracle or formatting inside measured interval. Private reflection observes actual loops in separate calls; checks exact work counts and no result writes on refusals, early no-scan rejection for null and range cases. Per case allocation formulas and runtime/architecture/host-context gates from RS1063 remain binding. Candidate/context rows remain distinguishable from production rows. No exception-byte ceiling. Actual measurements are not predicted results.

Source continuity independently reconstructs all 458 historical delta rows and the exact 876-file pre-GREEN tree; only NumericalMatrices.cs is modified and only the GREEN fixture is added in source scope. Require exact staged-mirror bytes, unchanged retained code outside the insertion, no other tracked/untracked source delta. The historical validators, plans outside the activation/evidence delta, source fixtures, and policy remain unchanged. Preserve existing source graph and generated planning parity.

## Stop

RS1065 is the single bounded GREEN implementation. No GREEN completion or VERIFY readiness is inferred from preparation. After durable success, review actual production allocations, exact traversal, all test outcomes and source evidence, then separately close only GREEN if accepted. Any changed runtime or exceeded per-case budget requires separate evidence-based disposition, not a bypass.
