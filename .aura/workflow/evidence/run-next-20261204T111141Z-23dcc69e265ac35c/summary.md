# Run-next failure evidence

- Invocation: `run-next-20261204T111141Z-23dcc69e265ac35c`
- Run: `RS609`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS609 failed before attempt allocation. classification=validation:math-rs609-m13-api-inventory-closure. The source repository remains unchanged and no durable attempt was created.
Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=12450
Standard output:
[dwf-validation] strategy=declared-authority stdoutPresent=false stderrPresent=true nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=false Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=12450
Standard error:
Unhandled exception. System.IO.InvalidDataException: MATH-2.0-ADMISSION: Structural and focused validation roster.
   at Program.<<Main>$>g__Need|0_0(Boolean condition, String message) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-3f93703d5bd94296a049add43aa7559e\repository\docs\planning\ValidateMath20Admission.cs:line 12
   at Program.<Main>$(String[] args) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-3f93703d5bd94296a049add43aa7559e\repository\docs\planning\ValidateMath20Admission.cs:line 79
