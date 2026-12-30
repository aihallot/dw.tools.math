# RS1063 — Dispose bounded CSR/CSC candidate cost evidence

Baseline 6bd9fa59c9a853adb2e2ebd47cf5d03c75e49e3a. RS1062 attempt 1 succeeded without correction or boundary violation (executor 0.1.85). Its durable report .aura/workflow/reports/RS1062/attempt-001.json contains the 28 passing tests and all 82 observation lines: one runtime, 48 allocation, 32 work and one summary. Five samples per allocation row give 160 candidate and 80 retained-context samples. All five samples in each row equal its reported minimum and maximum. Exact 682 small occupancies and 58 refusal witnesses passed; no production CSR/CSC operation was admitted.

The report records runtime .NET 11.0.1, X64, test target net11.0, and AppContext.TargetFrameworkName .NETCoreApp,Version=v8.0. The latter is the observed host-context marker, not a claim that the test assembly targets net8.0. The operator's separate SDK observation was 11.0.101; the durable preparation proof lists the structural SDK validation but does not retain its stdout, so that exact SDK value is operator-reported, not independently recovered from the report. Record both runtime and host-context in future measurements; no cross-architecture/runtime allocation guarantee is inferred.

## Work disposition

Let r,c be positive, n <= r*c <= 4096, m be the compressed major dimension (r for CSR, c for CSC). Retain the exact counts from RS1062, checked independently against all 32 work rows. No dense cell traversal, sort, provider, unbounded search, or explicit immutable copy pass is admitted. Matrix coordinate ownership transfer must remain private and preserve every existing invariant. Counts describe loop visits, not CPU instructions; zero initialization, runtime and allocator costs exist independently.

| Direction | Offset checks | Segment visits | Entry checks | Counts | Prefix | Cursors | Result writes |
|---|---:|---:|---:|---:|---:|---:|---:|
| CSR import | m+1 | 2m | n | 0 | 0 | 0 | n |
| CSC import | m+1 | 2m | n | n | r | n | n |
| CSR export | 0 | 0 | 0 | n | m | 0 | n |
| CSC export | 0 | 0 | 0 | n | m | m+n | n |

No result writes on malformed input. Null/over-cap declarations are refused before offset or entry visits. On other malformed input, traversal is bounded by the same domain and stops without a result. The 58 frozen refusal classes and bit-level, shape, ownership and replay witnesses remain required; no new mixed-fault precedence is claimed here.

## Managed allocation disposition

Define A(x) = 8*ceil(x/8). For this observed X64 runtime, the complete 32 candidate rows fit the following integer models exactly:

| Direction | Observed model (bytes) | Observed maximum | Proposed GREEN ceiling (bytes) | Global ceiling |
|---|---|---:|---|---:|
| CSR import | 112 + 40n | 163952 | 1024 + 40n | 164864 |
| CSC import | 112 + 40n + A(24+4r) | 180360 | 1024 + 40n + A(24+4r) | 181272 |
| CSR export | 240 + A(4(m+1)) + A(4n) + 8n | 65784 | 1024 + A(4(m+1)) + A(4n) + 8n | 66568 |
| CSC export | 240 + A(4(m+1)) + A(4n) + 8n + A(24+4m) | 82192 | 1024 + A(4(m+1)) + A(4n) + 8n + A(24+4m) | 82976 |

The import fit is consistent with the allocated coordinate-reference array (8n) and per-coordinate record (32n); CSC adds one row cursor array. Exports fit the three primitive arrays with eight-byte alignment and CSC adds a column cursor array. The fixed fitted terms include observed builder, result, array-header and instrumentation overhead; the interpretation is a cost model, not an independently proven CLR object layout. Replacing the observed fixed term with 1024 bytes allows 912 bytes of extra fixed import cost or 784 bytes of extra fixed export cost, including the actual production result object and bounded implementation overhead. This is a conservative proposed engineering acceptance allowance, not a universal bound on GC or arbitrary implementations. No O(n) duplicate snapshot allowance: actual production must preserve the ownership-transfer design or separately justify and requalify a changed cost model before admission. The original logical compressed payload limit 65540 bytes is distinct from managed allocation and is unchanged.

At actual GREEN, test all four directions at the eight RS1062 cases and replay the 682 small occupancy and 58 refusal/ownership witnesses. Use five synchronous per-thread samples after at least three warmups; input preparation, oracles and formatting must remain outside measurement. Record full samples, observed min/max, runtime, architecture and host context. All actual successful-direction samples must be within the parameterized ceiling, not merely the global maximum. Verify exact bounded phase counts separately (instrumentation must not be a new public API); if actual traversal differs, report its exact visits and refuse or separately review the budget before qualifying. A runtime/architecture or measurement-boundary change requires renewed disposition, not extrapolation. Retained Create (max 470640) and ToDense (max 65664) remain context only, not candidate budget baselines. No refusal-byte ceiling is inferred because exceptions were not allocation-sampled; cap refusal scans and forbid partial results.

## Scope and next decision

The validator independently reconstructs all 82 report rows from case shapes, the fitted allocation models, exact work formulas and frozen retained-context values; it checks the observed maxima and the proposed global maxima. It also retains the historical M13 tree oracle and all 458 delta rows, preserves the 874 original source blobs and admits exactly the two delivered fixture blobs (RS1060 and RS1062), for 876 current scoped files. Historic validators remain unchanged.

This is a numerical cost disposition only. RED remains done, T1/C03 remain in progress, GREEN/VERIFY and all other deferred responsibilities/HOLDs remain not-ready. No source production or API changes, no provider admission, no roadmap state change. After durable RS1063, separately review the bounded GREEN readiness gate with the complete cost disposition and explicit production measurement/refusal recipe.
