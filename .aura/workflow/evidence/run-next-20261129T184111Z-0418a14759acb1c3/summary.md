# Run-next failure evidence

- Invocation: `run-next-20261129T184111Z-0418a14759acb1c3`
- Run: `RS481`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS481 failed before attempt allocation. classification=validation:math-rs481-m12-cross-cancellation-rejection. The source repository remains unchanged and no durable attempt was created.
Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=11368
Standard output:
[dwf-validation] strategy=declared-authority stdoutPresent=false stderrPresent=true nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=false Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=11368
Standard error:
Unhandled exception. System.IO.InvalidDataException: MATH-2.0-ADMISSION: Canonical evidence only.
   at Program.<<Main>$>g__Need|0_0(Boolean condition, String message) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-1b2bb7bd7b2843ecab7c6910cc294053\repository\docs\planning\ValidateMath20Admission.cs:line 12
   at Program.<<Main>$>g__Exact|0_5(JsonNode a, JsonNode b, String message) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-1b2bb7bd7b2843ecab7c6910cc294053\repository\docs\planning\ValidateMath20Admission.cs:line 34
   at Program.<Main>$(String[] args) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-1b2bb7bd7b2843ecab7c6910cc294053\repository\docs\planning\ValidateMath20Admission.cs:line 91
