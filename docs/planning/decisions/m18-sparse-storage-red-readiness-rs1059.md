# RS1059 — Admit bounded M18 CSR/CSC RED

## Authority and scope

Baseline cb8b563b27fcbb26c70c236e620a464c74a956f5; RS1058 attempt 1 succeeded after one pre-attempt correction, with six structural validations and one focused validation, no boundary violation and no lifecycle changes. The accepted product requirement M18-W01-C03-R1 and the exact contract in `docs/planning/decisions/m18-linear-algebra-decomposition-rs1058.md` are binding; this admission does not amend them. M18-W01-C01 and M3-W01-C02/C03 are done. M18/W01 remain in progress.

Only M18-W01-C03, M18-W01-C03-T1 and M18-W01-C03-T1-R transition from planned/not-ready to ready. The first two are readiness ancestors, not a broader admission. T1-G and T1-V, T2 through T5 and all their leaves, C02, C04 and C05 remain not-ready. The explicit C02 integrated dependency, other prerequisites, acceptance and HOLDs remain unchanged. No completed node or achievement. No external consumer or provider admission.

## Exact RED boundary

The next controlled RED observation may add only `tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs` (plus its own controlled planning/evidence paths). Current production and tests must not be modified by RS1059. Source observation at the baseline identifies SparseMatrix64.Create/Entries/ToDense in NumericalMatrices.cs; the four proposed methods are absent from this examined source, not a compiled observation. The RED fixture must independently observe the absent compiled signatures with reflection, retain exact static/instance and tuple component contracts, and freeze the independent literal, exhaustive small occupancy, finite-bit, shape/entry/offset boundaries, invalid input and ownership witnesses specified in RS1058; do not make uncompilable calls or assert a nonexistent implementation. GREEN admission remains separate and requires the explicit traversal and measured allocation/work budget disposition. VERIFY remains separate. No new public type, provider, dependency, capacity, Discovery admission or implicit dense conversion.

Retained M3 references and inputs (all pinned against the baseline by the stationarity validation):

- `src/projects/dw.tools.math.numerics/NumericalMatrices.cs`
- `src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs`
- `src/projects/dw.tools.math.numerics/dw.tools.math.numerics.csproj`
- `src/projects/dw.tools.math.numerics/packages.lock.json`
- `tests/projects/dw.tools.math.numerics.tests/M3W01C02Tests.cs`
- `tests/projects/dw.tools.math.numerics.tests/M3W01C03T2Tests.cs`
- `tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj`
- `tests/projects/dw.tools.math.numerics.tests/packages.lock.json`
- `docs/planning/decisions/m3-w01-c03-svd-scope.md`
- `global.json`
- `Directory.Packages.props`

Run the retained MSTest M3W01C02Tests fixture now under Release, locked restore, full NuGet audit (low) and warnings as errors. It covers finite matrix and sparse coordinate boundaries, ownership and dense projection. Retain M3-W01-C03 QR/SVD contracts without reopening or broadening them. No new fixture is asserted present or executed in RS1059.

Current retained test command: `dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter FullyQualifiedName~M3W01C02Tests --logger "console;verbosity=detailed" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror`.

Exact future RED fixture command (filter is one argument): `dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter "FullyQualifiedName~M18SparseStorageRedTests|FullyQualifiedName~M3W01C02Tests" --logger "console;verbosity=detailed" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror`.

## Completion and stop

Validate exact semantic plan delta, native/product parity, generated planning, unchanged source and historical evidence, targeted retained M3 fixtures and retained source delta. No full-suite or external work. After durable RS1059, activate only the ready RED path and stage the independent executable fixture against retained compiled reality. No GREEN readiness until durable RED evidence and its separate gate.
