# Run-next failure evidence

- Invocation: `run-next-20261129T082535Z-28a912346c3592a2`
- Run: `RS443`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS443 failed before attempt allocation. classification=validation:math-rs443-m12-inventory-frontier. The source repository remains unchanged and no durable attempt was created.
Process status: timedOut=false cancelled=false exitCode=1 workflowExitCode=1 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=1533
Standard output:
[dwf-validation] strategy=declared-authority stdoutPresent=true stderrPresent=true nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=true Process status: timedOut=false cancelled=false exitCode=1 workflowExitCode=1 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=1533
E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-4c3d605f64c74621b51aab31b7f5c515\repository\docs\planning\ValidateMath20Admission.cs(134,13): error CS0136: A local or parameter named 'current' cannot be declared in this scope because that name is used in an enclosing local scope to define a local or parameter
Standard error:

The build failed. Fix the build errors and run again.
