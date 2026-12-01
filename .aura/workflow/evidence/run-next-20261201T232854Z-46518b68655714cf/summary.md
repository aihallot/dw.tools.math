# Run-next failure evidence

- Invocation: `run-next-20261201T232854Z-46518b68655714cf`
- Run: `RS556`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS556 failed before attempt allocation. classification=validation:math-rs556-m12-ir-codecs-language-green-closure. The source repository remains unchanged and no durable attempt was created.
Process status: timedOut=false cancelled=false exitCode=1 workflowExitCode=1 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=7450
Standard output:
[dwf-validation] strategy=declared-authority stdoutPresent=true stderrPresent=true nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=true Process status: timedOut=false cancelled=false exitCode=1 workflowExitCode=1 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=7450
E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-543d6892f11a409094f20ee1e74f319c\repository\docs\planning\ValidateMath20Admission.cs(77,13): error CS0136: A local or parameter named 'n' cannot be declared in this scope because that name is used in an enclosing local scope to define a local or parameter
Standard error:

The build failed. Fix the build errors and run again.
