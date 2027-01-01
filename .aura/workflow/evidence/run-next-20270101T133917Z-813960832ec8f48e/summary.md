# Run-next failure evidence

- Invocation: `run-next-20270101T133917Z-813960832ec8f48e`
- Run: `RS1084`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS1084 failed before attempt allocation. classification=validation:math-rs1084-larger-capacity-defer. The source repository remains unchanged and no durable attempt was created.
Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=7493
Standard output:
[dwf-validation] strategy=declared-authority stdoutPresent=false stderrPresent=true nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=false Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=7493
Standard error:
Unhandled exception. System.IO.InvalidDataException: MATH-RS1083: staged mirror mismatch: docs/planning/ValidateM18LargerMatrixCapacityDisposition.cs
   at Program.<<Main>$>g__Need|0_0(Boolean condition, String detail) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-4ead61adef6c4cef8470c50726d1d169\repository\docs\planning\ValidateM18LargerMatrixCapacityDisposition.cs:line 9
   at Program.<Main>$(String[] args) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-4ead61adef6c4cef8470c50726d1d169\repository\docs\planning\ValidateM18LargerMatrixCapacityDisposition.cs:line 54
