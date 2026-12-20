# Run-next failure evidence

- Invocation: `run-next-20261220T093705Z-a6a3b397e318a4b6`
- Run: `RS989`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS989 failed before attempt allocation. classification=payload-compilation. The pending C# payload failed compilation preflight before attempt allocation. No attempt was started, no payload was executed, and no repository mutation was authorized.
Process status: timedOut=false cancelled=false exitCode=1 workflowExitCode=1 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=300000 durationMilliseconds=1818
Standard output:
  Determining projects to restore...
  Restored E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-57a2c63017624170a3083b5c43590ee7\repository\.workflow\runs\RS989\payload.cs.csproj (in 289 ms).
E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-57a2c63017624170a3083b5c43590ee7\repository\.workflow\runs\RS989\payload.cs(22,143): error CS1002: ; expected
E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-57a2c63017624170a3083b5c43590ee7\repository\.workflow\runs\RS989\payload.cs(22,165): error CS1002: ; expected
E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-57a2c63017624170a3083b5c43590ee7\repository\.workflow\runs\RS989\payload.cs(22,177): error CS1002: ; expected
E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-57a2c63017624170a3083b5c43590ee7\repository\.workflow\runs\RS989\payload.cs(22,195): error CS1003: Syntax error, ',' expected
E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-57a2c63017624170a3083b5c43590ee7\repository\.workflow\runs\RS989\payload.cs(22,196): error CS1002: ; expected
E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-57a2c63017624170a3083b5c43590ee7\repository\.workflow\runs\RS989\payload.cs(22,196): error CS1010: Newline in constant
E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-57a2c63017624170a3083b5c43590ee7\repository\.workflow\runs\RS989\payload.cs(22,198): error CS1002: ; expected
Standard error:
<empty> The source repository remains unchanged and no durable attempt was created.
