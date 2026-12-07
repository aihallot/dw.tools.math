# M15 C03 — Independent compiler contracts against actual nominal assemblies (RS671)

RS670 delivered at `bbd0ec9783146a12337c5a323149dff47c5e3f04`, attempt 001, first-pass success, executor 0.1.82. Its [receipt](../../../.aura/workflow/reports/RS670/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS670/preparation-proof.json) attest 58/58 focused tests, nine RS670 markers, four structural checks and no boundary violations. GREEN remains active.

The RS638 disposable design experiment demonstrated language choices, not the actual public implementation. Reuse its isolated compiler methodology in [VerifyM15NominalCompilerContracts.cs](../../engineering/VerifyM15NominalCompilerContracts.cs), without modifying or substituting that prototype. Build the actual Standard source-project graph with exact SDK 11.0.100, locked restore, NuGet Audit (all), Release, no incremental build, warnings as errors. Pin the three committed project locks, graph sources and build policies before and after. Copy the three freshly built actual dw.quantities, dw.quantities.expression and dw.quantities.standard DLLs into a fresh ignored build/artifacts workspace, verify byte hashes, and compile a separate package-free net11/C#15 consumer against those references. Do not link or redeclare production types. Generate and then lock the disposable consumer restore; verify its lock and copied references stay unchanged. No source project, package archive or dependency mutation.

One positive consumer exercises eight ordered runtime markers: electrical-law, signed-kinds, rate-kinds, angle-scalar, dynamic-bridge-defaults, standard-conversions (all seven factory/presentation pairs), approximate-policy and exact-numeric. Typed assignments and literal exact values are independent expectations. Verify the copied runtime DLL identities before execution. Ten separate invalid source programs must fail compilation with only their expected diagnostic code at the single offending source location, without unrelated compiler, MSBuild, SDK or restore errors:

| Expected code | Independent cases |
| --- | --- |
| CS0019 | Energy + Torque; Frequency + RadioactiveActivity; PlaneAngle + DimensionlessScalar; Resistance * Resistance |
| CS0029 | Wrong law result type; implicit Quantity to Resistance; implicit Resistance to Quantity; implicit double to PlaneAngle; implicit approximate angle to exact angle; implicit exact angle to approximate angle |

Retain durable stdout with three source assembly SHA-256 values, eight positive markers, eleven case results and the final compiler summary; the full bounded local diagnostic report stays under ignored build/artifacts with hash and relative location in stdout. The negative programs are never executed. No automatic broad suite replay: RS670's 58 passing cases are retained and source-pinned, with no product or test changes in this run.

Expected compiler outcomes are not executed until the operator runs locally. This is source-built binary consumer evidence, not a package-consumer or complete ABI/platform certificate. GREEN remains open pending actual evidence, consolidated scoped compiled API/Discovery disposition and independent verification. M13 and C05 remain blocked; C04 and M20 remain not ready. No publication or sibling mutation.

Canonical roadmap revision 0.1.350.
