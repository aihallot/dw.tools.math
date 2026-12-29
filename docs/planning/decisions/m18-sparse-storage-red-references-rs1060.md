# RS1060 — Activate bounded M18 CSR/CSC RED and freeze executable references

Baseline 798371e5539db69142b0a62c0ee7c88eecda3fb9. RS1059 succeeded on attempt 1, executor 0.1.85, with six structural validations, two focused validations, 17 retained M3 matrix tests and no mutation boundary violation. RS1058 exact contract and RS1059 admission remain binding.

Only C03, T1 and T1-R move from ready to in-progress (ancestors and one RED leaf). No completion or GREEN/VERIFY admission. All C03 requirements and other task responsibilities, C02 integrated dependency, external HOLDs, M3 references and provider-neutral production remain unchanged.

## Independent RED observations

The sole new test file is `tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs`. Eight tests freeze four absent candidate signatures (exact static/instance, parameters and ImmutableArray tuple result types), literal 3x4 CSR/CSC arrays and ordered coordinates; empty segments; singleton, maximum skinny full/empty shapes; finite extreme bit patterns; all 682 small occupancy masks; 29 single-defect refusal witnesses in each direction; and ownership/replay reference witnesses. Retained SparseMatrix64 coordinate creation and explicit dense projection provide compiled observations separate from the independent grid references. Candidate refusal classes and ownership witnesses are not observations of absent CSR/CSC methods. No production calls to nonexistent members.

Local qualification command: `dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter "FullyQualifiedName~M18SparseStorageRedTests|FullyQualifiedName~M3W01C02Tests" --logger "console;verbosity=detailed" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror`.

No production, package, dependency, capacity, Discovery or public API changes. All existing tests remain unchanged. After durable RS1060 success, inspect the exact local fixture evidence and separately close RED. GREEN readiness requires explicit bounded traversal and measured allocation/work budget disposition under the existing 4096-cell/entry and 4097-offset limits; no universal performance claim.
