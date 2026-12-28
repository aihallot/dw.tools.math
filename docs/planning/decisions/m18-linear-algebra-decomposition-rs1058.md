# RS1058 — Decompose bounded M18 linear algebra and bind sparse storage RED acceptance

## Authority and unchanged scope

At 402d4b6d5083c706af01af387eb96914b7b255bb, RS1057 succeeded on attempt 1; its report and preparation proof are retained. The accepted M18-W01-C03-R1 requirement, C03 deliverables, acceptance and boundary acceptance remain verbatim in the canonical backlog. No dependency, external gate, HOLD or existing lifecycle state changes. C03 remains planned/not-ready and C05 retains C02 as an explicit integrated prerequisite. The existing T1/R/G/V identities are retained; their responsibility is narrowed to storage, with the remaining obligations explicitly redistributed. Both plans gain four tasks and twelve subtasks, all planned/not-ready.

| Stable task | Responsibility | Deferred admission guard |
| --- | --- | --- |
| M18-W01-C03-T1 | Canonical CSR/CSC storage interchange | Only selected candidate; separate RED readiness after this durable run. |
| M18-W01-C03-T2 | Bounded larger matrices and norms | Named bounded need, independent references, exact work limits and retained M3 gate before readiness. |
| M18-W01-C03-T3 | Bounded dense and sparse linear solves | Named bounded need, independent references, exact work limits and retained M3 gate before readiness. |
| M18-W01-C03-T4 | Bounded eigenvalue contracts | Named bounded need, independent references, exact work limits and retained M3 gate before readiness. |
| M18-W01-C03-T5 | Bounded singular value decomposition contracts | Named bounded need, independent references, exact work limits and retained M3 gate before readiness. |

The original C03 acceptance remains the integrated exit condition: analytic matrices and independent provider/reference comparison, rank deficiency, ill-conditioning, residual and convergence oracles; no universal solver guarantee. Each task carries the relevant subset, not an exemption from integrated acceptance. Existing M3 dimension/QR/SVD gates remain intact; no accepted downstream demand beyond the explicit Math storage obligation was found in RS1057.

## T1 candidate exact interface and admission boundary

Production owner: existing `src/projects/dw.tools.math.numerics/NumericalMatrices.cs`, namespace `Dw.Tools.Math.Numerics`, existing `SparseMatrix64`. Proposed exact public methods on that class (not implemented or approved for exposure by this run):

- Static `SparseMatrix64 FromCsr(int rows, int columns, int[] rowOffsets, int[] columnIndices, double[] values)`.
- Static `SparseMatrix64 FromCsc(int rows, int columns, int[] columnOffsets, int[] rowIndices, double[] values)`.
- Instance `(ImmutableArray<int> RowOffsets, ImmutableArray<int> ColumnIndices, ImmutableArray<double> Values) ToCsr()`.
- Instance `(ImmutableArray<int> ColumnOffsets, ImmutableArray<int> RowIndices, ImmutableArray<double> Values) ToCsc()`.

Use the existing finite coordinate authority; no new public type, provider, dependency, algebra engine or implicit densification. The tuples are immutable array snapshots; callers may mutate their source arrays after a successful import without affecting the matrix. Retained Create/Entries/ToDense semantics remain unchanged (including unsorted-coordinate admission). No alias to mutable source or internal arrays. No concurrent mutation of input during calls is supported. No cancellation token is added to bounded synchronous methods. Checked positive dimensions and product <=4096, count <=4096, major+1 <=4097. Validate shape and all input lengths before reading/copying entries. All offsets are zero-based, first zero, final count, nondecreasing and within [0,count]; indices strictly increasing per segment and within minor dimension. No merging, sorting or silent repair of invalid compressed inputs; nonzero finite values only, bits unchanged including subnormals. Repeated offsets represent empty segments. Import constructs no partial result. Export is deterministic and does not widen existing shapes.

Refusal mapping: null array -> ArgumentNullException; invalid shape or over-cap array lengths -> ArgumentOutOfRangeException; otherwise malformed lengths, offsets, indices, duplicates, unordered indices or signed zero -> ArgumentException; nonfinite values -> ArithmeticException (retained finite-input policy). For single-defect tests assert exact exception class; multiple defects need only fail closed within those classes. Validate structural constraints before materialization, bound scans by input caps. No implicit normalization or provider fallback. An over-cap request refuses without scanning arrays. Logical compressed payload <=65540 bytes (4*4097 + 12*4096; conservative, excludes headers/temporaries, not measured allocation). Before GREEN readiness specify measured allocated bytes, explicit bounded work/traversal for each direction and maximum-budget observations, with no universal performance claim; existing coordinate sorting is bounded by the retained entry cap.

## Independent RED acceptance (future executable fixture)

Fixture: `tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs`. Use existing test framework and reflection/signature observation to demonstrate missing operations without staging uncompilable calls in RED. Pin member names, static/instance, exact parameter/return types including ImmutableArray component types, and independent reference witnesses; once GREEN is admitted use real calls and independently verify results. Keep candidate and historical observation distinct; missing compiled operations are not a successful implementation.

| Witness | Expected result |
| --- | --- |
| 3x4 literal coordinates (0,1)=2, (0,3)=-3, (2,0)=5, (2,3)=7 | CSR offsets [0,2,2,4], indices [1,3,0,3], values [2,-3,5,7]; CSC offsets [0,1,2,2,4], indices [2,0,0,2], values [5,2,-3,7]. Independent ordered coordinates and dense row-major literal [0,2,0,-3,0,0,0,0,5,0,0,7]. |
| Empty 2x3 and empty leading/trailing segments | CSR [0,0,0], CSC [0,0,0,0]; zero entries, repeat offsets; retain exact shape. |
| Singleton 1x1, 1x4096 and 4096x1 (full and empty) | Exact offsets/indices from independent index formula, count 4096 full, 4097 offsets at maximum major dimension; 1x4097, 4097x1, zero/negative and overflow-shaped dimensions refuse. |
| Positive/negative minimum subnormal, max finite and negative max finite | Compare BitConverter.DoubleToInt64Bits to independently constructed input literals; no arithmetic or rounding. |
| Each direction: mismatched offset length, values/index length, first nonzero, last mismatch, negative/decreasing/out-of-range offsets | Exact refusal class under single-defect policy; no result. |
| Each direction: invalid minor index, duplicate or descending minor index within one segment, +0, -0, NaN and both infinities, null arrays | Exact refusal class under single-defect policy; no result. Include over-cap index/value/offset arrays. |
| Caller arrays mutated after import | Matrix entries and exports unchanged; two exports independently compare same bits; immutable results do not expose mutable input aliases. |
| Repeated execution and exhaustive small shapes | Enumerate all occupancy masks for 1x1 through 3x3 with independently assigned signed values, independent per-major offset count and per-minor ordering; compare exact coordinates and arrays, not solely self-roundtrip. |

Retain entire M3W01C02Tests fixture (coordinate sorting, duplicate/zero refusal, empty, matrix shape, finite arithmetic and ownership). No production source/test edits now. Future exact test command: `dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter FullyQualifiedName~M18SparseStorageRedTests|FullyQualifiedName~M3W01C02Tests -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror` (filter is one argument). No claim that this fixture exists or has run.

## Exit and next action

RS1058 only changes planning and durable contract evidence; independent exact delta validation and existing plan/parity checks run locally. After durable RS1058, separately admit T1 RED against the named fixture, exact mutation paths and bounded commands, preserving all other work as not-ready. No source, tests, package, provider, Discovery, owner gate or external repository mutation in this run.
