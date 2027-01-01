# Run-next failure evidence

- Invocation: `run-next-20270101T131405Z-0c62650b3de3ccdb`
- Run: `RS1084`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS1084 failed before attempt allocation. classification=validation:math-rs1084-larger-capacity-defer. The source repository remains unchanged and no durable attempt was created.
Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=9250
Standard output:
[dwf-validation] strategy=declared-authority stdoutPresent=false stderrPresent=true nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=false Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=9250
Standard error:
Unhandled exception. System.IO.InvalidDataException: MATH-RS1083: unexpected product delta or lost requirement
   at Program.<<Main>$>g__Need|0_0(Boolean condition, String detail) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-fc6aaa7a159244d2b9cb15f275f17994\repository\docs\planning\ValidateM18LargerMatrixCapacityDisposition.cs:line 9
   at Program.<Main>$(String[] args) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-fc6aaa7a159244d2b9cb15f275f17994\repository\docs\planning\ValidateM18LargerMatrixCapacityDisposition.cs:line 50
