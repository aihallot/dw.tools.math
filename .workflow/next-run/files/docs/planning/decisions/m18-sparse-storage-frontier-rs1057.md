# RS1057 — Refine the bounded M18 sparse storage frontier

## Evidence and scope

Baseline `2fe413fd55535a47b80e606acb199cf89194f474`: RS1056 succeeded on attempt 1, all seven validations, no mutation-boundary violations. Both plans agree on C03's completed C01/M3 prerequisites and C05's explicit C02 gate. C03 and its leaves remain planned/not-ready. Source and documentary evidence reviewed at that baseline:

- `src/projects/dw.tools.math.numerics/NumericalMatrices.cs` — `9eef2736d55b3aacbaa0faa2b4c8bde14b83850d`
- `src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs` — `27b51509757a72bc06cbd413191e6b88d931fe99`
- `tests/projects/dw.tools.math.numerics.tests/M3W01C02Tests.cs` — `14ec7aa1cec3d788283803eb7d080b3d3f92a5d3`
- `tests/projects/dw.tools.math.numerics.tests/M3W01C03T2Tests.cs` — `c2e10fd918bcabee87f93298a91b0ad85f1e37f0`
- `src/projects/dw.tools.math.statistics/RegressionStatistics64.cs` — `1c33252d160961edee86f8d578ff8d44f1fa5b49`
- `src/projects/dw.tools.math.statistics/FiniteMarkovChain64.cs` — `82d6f8695bbdf08445952d410587012bee8acaaa`
- `docs/planning/decisions/m3-w01-c03-svd-scope.md` — `9b38959d19dbf1f24ae0ef4cc0cba35558ec4364`
- `docs/coordination/requests/MATH-XR-003-mcdm.md` — `e42c9d61fdd6f3cc91982dd197692a636a1baebb`
- `docs/distribution/m7-tensor-shape-deferral.md` — `050fa1b9280a42f147ad43df0f364124b37a5cbc`
- `docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md`; `.aura/workflow/reports/RS1056/attempt-001.json`; `.workflow/runs/RS1056/preparation-proof.json`.

## Consumer and gap disposition

| Named candidate | Reviewed boundary | Disposition |
|---|---|---|
| Statistics `RegressionStatistics64` | Actual QR/solve caller; rows and resulting columns at most 16; existing refusal and tests intentionally encode that limit | Retain. No accepted operation beyond current dimension cap identified. |
| Statistics `FiniteMarkovChain64` | Exact integer-weight propagation and sampling, bounded separate contract | Retain; approximate sparse storage or solve is not an exact Markov substitute. |
| Indicative MCDM `SquareMatrix.cs` | Unsent MATH-XR-003 draft, unverified recipient revision and acceptance | Hold; not an accepted consumer. No external outreach or adoption. |
| Math `SparseMatrix64.Create/Entries/ToDense` | Existing sorted unique nonzero coordinate representation, positive shape with at most 4096 cells and at most 4096 entries; no public CSR/CSC representation or importer/exporter observed | Select the smallest candidate for the explicit accepted M18-W01-C03-R1 CSR/CSC deliverable. This is a Math-owned interchange operation, not evidence that a downstream product requires it. |

No independent downstream request for larger matrices, general SVD, eigenvalues, condition estimates or sparse solves is established by these sources. The retained M3 review trigger is not waived. C03's accepted broader capabilities remain planned; no artificial consumer is invented. The selection relies on the explicit product roadmap obligation for CSR/CSC rather than a purported new external need.

## Candidate bounded slice: canonical compressed storage interchange

Reuse SparseMatrix64 as the admitted coordinate authority; consider a narrowly scoped immutable compressed representation and explicitly named import/export operations only. The physical direction must be explicit, not inferred from arrays. Both formats are zero-based, with offsets including the final count. CSR segments rows and uses column indices; CSC segments columns and uses row indices. Require strictly increasing minor indices in each segment, no duplicates, no zero or nonfinite values, and no canonicalization of malformed compressed input by merging or sorting it. Preserve all nonzero finite binary64 value bits. Empty segments use repeated offsets, empty matrices have a zero-filled offset array and no values/indices. Null, missing/extra lengths, nonmonotone/negative/out-of-range offsets, incompatible shapes and index/rank errors fail closed before any result. Existing coordinate creation still accepts its historical unsorted input; its semantics are not tightened.

Retain the M3 shape cap (positive dimensions, product <= 4096) and entry cap (<=4096); major dimension <=4096, offset length <=4097. Validate lengths and budget before copying, no implicit densification or provider selection. Maximum logical compressed array payload with 32-bit offsets/indices and binary64 values is 4*4097 + 12*4096 = 65540 bytes, excluding object headers, coordinate copies and temporaries; this is a bound on logical size, not actual allocation measurement. Record actual allocated bytes/work and finite traversal/refusal bounds before GREEN; no general sparse complexity or widened capacity claim. Preserve defensive ownership and reject partial output. Prefer existing coordinate validation rather than duplicating an algebra engine. A future design must state exact source paths, public API disposition, allocation/cancellation and malformed-input failure mapping; no new dependencies.

## Independent candidate RED witnesses

For a 3x4 matrix with nonzero entries (0,1)=2, (0,3)=-3, (2,0)=5, (2,3)=7:

- CSR offsets [0,2,2,4], indices [1,3,0,3], values [2,-3,5,7].
- CSC offsets [0,1,2,2,4], indices [2,0,0,2], values [5,2,-3,7].
- Both import to the identical ordered coordinates and independent dense literal [0,2,0,-3, 0,0,0,0, 5,0,0,7]; export and reimport compare coordinate identities and exact value bits, not just self-round-trip.
- Empty 2x3: CSR [0,0,0], CSC [0,0,0,0]; singleton and both 1x4096/4096x1 shape boundaries; over-cap 1x4097 refuses; include finite subnormal and maximum finite nonzero witnesses.
- Negative cases include first/final offset mismatch, decreasing offset, invalid minor range, duplicate/unordered minor index, both signed zeros, nonfinite value, mismatched lengths and input alias mutation. Refusal must not return partial data.

Candidate production owner: `src/projects/dw.tools.math.numerics` (reuse existing `NumericalMatrices.cs`); candidate new fixture `tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs`. These future paths are not staged or claimed to exist. Exact command target: `dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter FullyQualifiedName~M18SparseStorageRedTests -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror`. Final fixture and signatures require separate controlled admission. Retain the actual M3 storage/refusal suite.

## Next controlled action

Decompose C03's broad accepted task into bounded traceable storage and remaining linear-algebra responsibilities without erasing any existing requirement, acceptance, identity or HOLD. Before opening the first RED, freeze the exact bounded storage contract and independent references, pin executable tests and validate native/product parity; no status change here. Do not treat successful CSR/CSC interchange as completed C03 or a general sparse algebra solver. No interval API, provider, package, Discovery admission or new production code.
