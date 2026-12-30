# RS1064 — Admit bounded M18 CSR/CSC GREEN readiness

## Authority and decision

Base 1dcde3b03dce699b860b6bbd1258e4c8701ea0c4. RS1063 attempt 1 succeeded on executor 0.1.85 without correction, lifecycle transition or boundary violation. Its durable report replays 28/28 tests (8 RED, 17 retained M3, 3 candidate observations), 82 observation rows, 240 allocation samples and the exact historical continuity (874 + 2 = 876 scoped files). RS1061 RED is done; RS1062 is test-only evidence, and RS1063 cost disposition is binding, not a production performance claim.

Admit only M18-W01-C03-T1-G from planned/not-ready to ready. The parent phase and task remain in progress. T1-R stays done, T1-V, T2-T5 and their leaves, C02, C04, C05 and all other HOLDs remain unchanged. Preserve M18-W01-C03-R1, original integrated deliverables/acceptance, RS1056 dependencies and explicit C02 integrated gate. No production or test modification, API exposure, package/provider/Discovery admission, external demand or broader capacity in RS1064.

## Exact production recipe for the separate GREEN run

Follow RS1058 verbatim. Existing owner: `src/projects/dw.tools.math.numerics/NumericalMatrices.cs`, existing `SparseMatrix64` in Dw.Tools.Math.Numerics. Add exactly four public methods:

- static `SparseMatrix64 FromCsr(int rows, int columns, int[] rowOffsets, int[] columnIndices, double[] values)`
- static `SparseMatrix64 FromCsc(int rows, int columns, int[] columnOffsets, int[] rowIndices, double[] values)`
- instance `(ImmutableArray<int> RowOffsets, ImmutableArray<int> ColumnIndices, ImmutableArray<double> Values) ToCsr()`
- instance `(ImmutableArray<int> ColumnOffsets, ImmutableArray<int> RowIndices, ImmutableArray<double> Values) ToCsc()`

Reuse existing FiniteMatrix64.ValidateShape, RequireFinite and immutable coordinate authority where applicable. Existing SparseMatrix64 private constructor accepts already validated immutable canonical coordinates. Preserve Create, Entries, ToDense and other existing semantics verbatim. Use a private shared import/export core with explicit direction and no new public type, provider, dependency, sorting, dense intermediate or implicit conversion. Validate arrays, checked positive shape, 4096 cells/entries and 4097 offsets before scans; check exact lengths, zero/terminal offsets, nondecreasing bounded offsets, strict per-segment order, bounds, finite nonzero values before materializing any result. Keep binary64 bits, including signed subnormal values, exact. Repeated offsets are empty segments. Concurrent input mutation is unsupported. Return immutable snapshots without input aliases; use exact-capacity builders and MoveToImmutable or equivalent private ownership transfer without a duplicate copy pass.

CSR import validates offsets and entries then appends canonical row-major coordinates directly. CSC import validates, counts rows, computes row prefixes/cursors and writes stable row-major coordinates by increasing column, without sort. CSR export counts rows, prefixes offsets, and emits canonical entries directly. CSC export counts columns, prefixes offsets, initializes cursors, and scatters entries by increasing row. Refuse null arrays with ArgumentNullException; invalid shapes and over-cap array lengths with ArgumentOutOfRangeException; malformed lengths/offsets/indices/order/duplicates/signed zeros with ArgumentException; nonfinite values with ArithmeticException. Exact class for single-defect inputs; fail closed for mixed defects within these classes. No result or result writes for malformed import; cap requests refuse before scans. No exception-byte ceiling. Logical compressed payload stays <=65540 bytes, distinct from managed allocation.

## Binding cost acceptance

Let r,c > 0, n <= r*c <= 4096, m = r (CSR) or c (CSC), A(x)=8*ceil(x/8). For successful directions, retain the RS1063 exact traversal disposition (loop visits, not CPU instructions):

| Direction | Offsets | Segments | Checks | Counts | Prefix | Cursors | Writes | Explicit copies |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| CSR import | m+1 | 2m | n | 0 | 0 | 0 | n | 0 |
| CSC import | m+1 | 2m | n | n | r | n | n | 0 |
| CSR export | 0 | 0 | 0 | n | m | 0 | n | 0 |
| CSC export | 0 | 0 | 0 | n | m | m+n | n | 0 |

| Direction | Per-case managed byte ceiling | Global ceiling |
| --- | --- | ---: |
| CSR import | 1024+40n | 164864 |
| CSC import | 1024+40n+A(24+4r) | 181272 |
| CSR export | 1024+A(4(m+1))+A(4n)+8n | 66568 |
| CSC export | 1024+A(4(m+1))+A(4n)+8n+A(24+4m) | 82976 |

Observe actual public methods on the eight RS1062 shapes (literal, extreme, empty/full 1x4096, 4096x1 and 64x64), all four directions. Five synchronous per-thread allocation samples after at least three warmups; no input/oracle/formatting allocations inside measurement. Record full samples, min/max, runtime, architecture and host context. All samples must satisfy the per-case formula, not just global maxima. Use the same real production core for traversal observation; a private/internal observer may be used without expanding public surface or introducing a duplicate algorithm; keep observation overhead outside allocation measurements. Verify actual phase visits, including early refusal, rather than reporting counts computed solely from dimensions. If traversal differs or runtime/architecture/measurement boundary changes, independently dispose the changed model before qualification. No universal allocation guarantee.

## Exact future test and source boundary

New production fixture `tests/projects/dw.tools.math.numerics.tests/M18SparseStorageGreenTests.cs`: direct typed calls and compiled signature/tuple checks; independent RS1058 literal, empty segments, singleton/max shape, bit witnesses, 682 exhaustive occupancies, 58 refusal cases, ownership and replay; test the four directions independently, not only self-roundtrip. Keep both historical test files unchanged. Their missing-signature observation is a durable RED observation: after adding the methods exclude only `M18SparseStorageRedTests.CompiledSparseMatrixLacksAllFourCandidateOperations` from live GREEN reruns, not the other seven RED witnesses. Retain the candidate fixture as comparison/context evidence and all 17 M3W01C02Tests. Use the Release locked restore, full NuGet audit (low) and warnings-as-errors as in RS1063. Future filter (one argument): `(FullyQualifiedName~M18SparseStorageRedTests&FullyQualifiedName!~CompiledSparseMatrixLacksAllFourCandidateOperations)|FullyQualifiedName~M18SparseStorageGreenTests|FullyQualifiedName~M18SparseStorageCandidateObservationTests|FullyQualifiedName~M3W01C02Tests`.

The future implementation run must separately declare the exact source changes (only NumericalMatrices.cs for the four operations and new GREEN fixture; other required changes need explicit independently justified authorization). Preserve all historical M13 tree and delta rows; prove the exact authorized production file delta against the pinned 876-file source baseline, untouched RED/candidate fixture blobs and exact added green fixture. Do not edit historical validators or weaken source continuity to admit broader changes. Classify API and Discovery obligations against retained Math rules before implementation; no AgentCallable/BrokerReady/provider admission is inferred. VERIFY remains separately gated, including independent qualification and any applicable API/Discovery disposition.

## Completion and stop

RS1064 checks exact semantic product/native plan delta, RS1063 cost validation, retained dependency graph, native parity, generated planning, unchanged source and prior evidence, focused 28-test replay and exact 876-file continuity locally. No new code is executed remotely. After durable RS1064, separately activate only T1 GREEN and implement the bounded recipe, then close GREEN only after actual measured evidence; keep VERIFY and every other HOLD deferred.
