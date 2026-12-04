# Run-next failure evidence

- Invocation: `run-next-20261204T134108Z-d44f9c159502556a`
- Run: `RS614`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS614 failed before attempt allocation. classification=validation:math-rs614-m10-historical-reconciliation. The source repository remains unchanged and no durable attempt was created.
Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=15674
Standard output:
[dwf-validation] strategy=declared-authority stdoutPresent=true stderrPresent=true nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=false Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=15674
MATH-RS368-M10-READINESS|RS367=corrected|priorRefusals=2|historicalNativeReady=5|remainingNotReady=12|sourceProjects=13|testProjects=11|migrationExecuted=false|publication=false|PASS
Standard error:
Unhandled exception. System.IO.InvalidDataException: M10 admission: Live project inventory differs from historical RS399 plus the admitted M12 benchmark.
   at Program.<<Main>$>g__Need|0_0(Boolean ok, String message) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-bde5095fd66c4229b018ceacbb426ef8\repository\docs\planning\ValidateM10MigrationAdmission.cs:line 5
   at Program.<Main>$(String[] args) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-bde5095fd66c4229b018ceacbb426ef8\repository\docs\planning\ValidateM10MigrationAdmission.cs:line 114
