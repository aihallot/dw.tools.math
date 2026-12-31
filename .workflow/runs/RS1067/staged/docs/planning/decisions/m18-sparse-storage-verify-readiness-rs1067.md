# RS1067 — Ready bounded M18 sparse storage VERIFY

## Authority and transition

RS1066 attempt 1 succeeded first-pass (executor 0.1.85), result `c37d6a0aa02e166f726f2cf15d022fc2bc3e1382`. Retain `.aura/workflow/reports/RS1066/attempt-001.json` and `.workflow/runs/RS1066/preparation-proof.json`. All 31 focused tests passed again; all 164 candidate/production observation rows reproduce RS1065, including 160 production-direction allocation samples and the exact 32 production-work rows. The RS1063 ceilings and RS1065 source continuity (877 files, one authorized historical modification, three authorized fixture extensions) remain binding.

Admit only M18-W01-C03-T1-V: not-ready -> ready (product planned -> ready). RED and GREEN remain done; W01, C03 and T1 remain in progress. T2–T5, C02, C04, C05, external gates and all HOLDs remain unchanged. No production or test mutation, API qualification, VERIFY activation or closure in this readiness run.

## Independent qualification recipe for the later VERIFY activation

The exact new test fixture is `tests/projects/dw.tools.math.numerics.tests/M18SparseStorageVerifyTests.cs` in the existing numerics test project. Retain the frozen RED, GREEN, candidate and entire M3W01C02Tests fixture; only the historical compiled-absence test is excluded after implementation. No reuse of candidate/production conversion logic as an expected-value oracle.

- Literal 5x7 matrix with coordinates (0,6)=2, (2,1)=-3, (2,4)=5, (4,0)=-7, (4,6)=11. CSR offsets [0,1,1,3,3,5], indices [6,1,4,0,6], values [2,-3,5,-7,11]; CSC offsets [0,1,2,2,2,3,3,5], indices [4,2,2,0,4], values [-7,-3,5,2,11]. Compare independent dense literal and ordered coordinates; both import/export and cross-format paths, not just self-round-trip.
- Enumerate all 4096 occupancy masks of 3x4 and their 4x3 transposes. For each occupied cell assign finite distinct signed integer values using its original row-major index + 1 and parity. Derive expected CSR/CSC by independent dense grid scans and compare exact bits, shape, ordered entries and arrays. Bound checks to these two small shapes; no random dependency or provider.
- Independently check empty leading/interior/trailing segments, 1x4096 and 4096x1 empty/full, 64x64 empty/full and bit-exact finite extrema and positive/negative minimum subnormal. Preserve 4096 cells/entries and 4097 offsets, reject over-cap/overflow shapes and arrays before scans. Assert the existing exact single-defect refusal classes on both formats, including null, lengths, offsets, indices, duplicate/order, both signed zeros, nonfinite values. Verify input array mutation after import, immutable exports and deterministic replay. No concurrency promise.
- Replay production allocation/work fixture and retained M3. The four maximum byte ceilings remain CSR import 164864, CSR export 66568, CSC import 181272, CSC export 82976, with per-shape limits and phase formulas from RS1063; do not infer unbounded performance or an elapsed-time claim.

## Actual compiled API inventory and Discovery disposition

Source owner `src/projects/dw.tools.math.numerics/NumericalMatrices.cs`, Git blob `cb9c1a6a2cb8ecabb18e885f67ce7f7d2daa2096`, assembly dw.tools.math.numerics, existing type Dw.Tools.Math.Numerics.SparseMatrix64. Future VERIFY must independently inspect actual compiled public declared-only CLR metadata: exactly one method for each named operation, exact static/instance status, parameter order, names and CLR types, return type, and TupleElementNamesAttribute on both exports. No new public type or overload is admitted.

| Member | Kind | Parameters in order | Return |
| --- | --- | --- | --- |
| FromCsr | static | int rows, int columns, int[] rowOffsets, int[] columnIndices, double[] values | SparseMatrix64 |
| FromCsc | static | int rows, int columns, int[] columnOffsets, int[] rowIndices, double[] values | SparseMatrix64 |
| ToCsr | instance | none | (ImmutableArray&lt;int&gt; RowOffsets, ImmutableArray&lt;int&gt; ColumnIndices, ImmutableArray&lt;double&gt; Values) |
| ToCsc | instance | none | (ImmutableArray&lt;int&gt; ColumnOffsets, ImmutableArray&lt;int&gt; RowIndices, ImmutableArray&lt;double&gt; Values) |

A later bounded VERIFY run may stage `docs/discovery/qualification/m18-sparse-storage-api-disposition.json` with these four member-level entries, the source blob and evidence, all Documented only, agentCallable=false and brokerReady=false. Require the reflection fixture to match the actual compiled members to that disposition. The existing public type is not a new type; no inferred agent capability from CLR metadata. Preserve the existing source manifest, selected CLR bindings, skill and candidate seed (SparseMatrix64.Create is explicitly not selected), all registry and external admission gates. No Discovery runtime or package promotion.

## Exact validation and mutation boundary

This run is documentation/planning only. Use existing direct focused 31-test suite, the source continuity validator from RS1065, exact native/product delta, cost disposition and parity/render checks. In the later activation, declare only the new independent fixture, exact disposition and bounded planning/evidence paths; the production source and existing fixtures are immutable. Extend the source-continuity check by exactly the one named test extension (877 -> 878), with no other source changes.

Future focused command (filter is one argument):
    dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter "(FullyQualifiedName~M18SparseStorageRedTests&FullyQualifiedName!~CompiledSparseMatrixLacksAllFourCandidateOperations)|FullyQualifiedName~M18SparseStorageGreenTests|FullyQualifiedName~M18SparseStorageCandidateObservationTests|FullyQualifiedName~M18SparseStorageVerifyTests|FullyQualifiedName~M3W01C02Tests" --logger "console;verbosity=detailed" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror

After durable readiness, separately activate VERIFY and execute the exact admitted fixture locally. A subsequent closure requires durable independent qualification and an explicit Documented-only disposition. No other C03 task or phase closure is implied.
