# Run-next failure evidence

- Invocation: `run-next-20261208T194015Z-9aee144b661c6fb0`
- Run: `RS717`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS717 failed before attempt allocation. classification=payload-compilation. The pending C# payload failed compilation preflight before attempt allocation. No attempt was started, no payload was executed, and no repository mutation was authorized.
Process status: timedOut=false cancelled=false exitCode=-2147450725 workflowExitCode=-2147450725 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=300000 durationMilliseconds=20
Standard output:
8.0.428 [C:\Program Files\dotnet\sdk]
9.0.124 [C:\Program Files\dotnet\sdk]
9.0.315 [C:\Program Files\dotnet\sdk]
10.0.116 [C:\Program Files\dotnet\sdk]
10.0.301 [C:\Program Files\dotnet\sdk]
10.0.405 [C:\Program Files\dotnet\sdk]
11.0.101 [C:\Program Files\dotnet\sdk]
Standard error:
The command could not be loaded, possibly because:
  * You intended to execute a .NET application:
      The application 'build' does not exist or is not a managed .dll or .exe.
  * You intended to execute a .NET SDK command:
      A compatible .NET SDK was not found.

Requested SDK version: 11.0.100
global.json file: E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-ed7c92e0b38947b4938b9e06daef54fb\repository\global.json

Installed SDKs:

Install the [11.0.100] .NET SDK or update [E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-ed7c92e0b38947b4938b9e06daef54fb\repository\global.json] to match an installed SDK.

Learn about SDK resolution:
https://aka.ms/dotnet/sdk-not-found The source repository remains unchanged and no durable attempt was created.
