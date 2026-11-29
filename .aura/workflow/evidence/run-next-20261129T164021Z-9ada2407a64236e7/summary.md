# Run-next failure evidence

- Invocation: `run-next-20261129T164021Z-9ada2407a64236e7`
- Run: `RS476`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS476 failed before attempt allocation. classification=validation:math-rs476-m12-engineering-baseline-work-package-closure. The source repository remains unchanged and no durable attempt was created.
Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=8124
Standard output:
[dwf-validation] strategy=declared-authority stdoutPresent=false stderrPresent=true nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=false Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=8124
Standard error:
Unhandled exception. System.IO.InvalidDataException: MATH-2.0-ADMISSION: Closure lineage RS475
   at Program.<<Main>$>g__Need|0_0(Boolean condition, String message) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-2af5b50230e34babb2ffcf6be9cd0550\repository\docs\planning\ValidateMath20Admission.cs:line 12
   at Program.<Main>$(String[] args) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-2af5b50230e34babb2ffcf6be9cd0550\repository\docs\planning\ValidateMath20Admission.cs:line 71
