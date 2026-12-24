# M16 W02 C03 — Existing electrochemical constants and bounded substrates (RS770)

RS769 delivered at `87962fd8a1884f8a226f0773c05b7748cbf0ff6d`, attempt 001, first-pass success, executor 0.1.82. C02 VERIFY/task/phase are done; C03/T1/RED ready; four structural rehearsals and no boundary violations. Activate C03 RED only.

Six new observations of existing code, not new law contracts:

- Reuse the two SI-derived constants and their exact frozen RS676 values, dimensions and defining factor IDs; no duplicate constant catalogue.
- Observe F multiplied by an explicitly supplied electron amount and its inverse using existing exact checked arithmetic and nominal charge/amount. Signed charge is distinct from nonnegative amount.
- Observe the exact RT/(nF) voltage-dimensional prefactor for the abstract caller inputs T=300 K and n=2. This does not evaluate a Nernst equilibrium potential.
- Check absolute temperature versus interval admission, positive-model preconditions, zero divisor and oversized zero-product refusal. Zero absolute temperature is representable but is not a qualified positive-model input.
- Observe existing finite natural logarithm at 1, 2 and 1/2, plus zero, negative, nonfinite, range and cancellation refusals. No general accuracy guarantee or equilibrium model is inferred.
- Observe actual compiled Core 81 and Scientific 114 rosters and the absence of four explicitly selected candidate names; no universal API-absence claim.

Retain six C02 numerical methods in the Scientific validation. In the separate Core/Standard project, retain all twelve cases of the six-unit electrochemical profile and the existing full compiled roster test (Core 81, Standard 18). The additional existing roster method makes thirteen Core/Standard cases expected, rather than twelve profile cases alone. This is a read-only compatibility control, not a new production dependency.

Expected 12 Scientific and 13 Core/Standard test cases; no results asserted before local execution.

`dotnet test tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj --configuration Release --filter "FullyQualifiedName~M16ElectrochemistryRedTests|FullyQualifiedName~M16IndependentStoichiometryNumericalTests" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`

`dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter "FullyQualifiedName~ElectrochemicalUnitProfileTests|FullyQualifiedName~M15NominalVerificationTests.CompiledCoreAndStandardRostersPreserveHistoricalTypes" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`

Next RED freezes independent typed Faraday/Nernst reference and domain/refusal oracles, including positive electron stoichiometry, explicit absolute temperature and quotient/model/identity conventions. Exact charge transfer and finite approximate logarithmic potential stay distinct. No production modification, graph change, chemical database, physical reaction prediction, process procedure, registry admission or publication. M13/M15 stay blocked. Roadmap revision 0.1.449.
