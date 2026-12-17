# Run-next failure evidence

- Invocation: `run-next-20261217T172030Z-c1df0a7c030a9f74`
- Run: `RS972`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS972 failed before attempt allocation. classification=validation:math-rs972-tracked-source-graph. The source repository remains unchanged and no durable attempt was created.
Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=6989
Standard output:
[dwf-validation] strategy=declared-authority stdoutPresent=true stderrPresent=true nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=false Process status: timedOut=false cancelled=false exitCode=-532462766 workflowExitCode=-532462766 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=240000 durationMilliseconds=6989
SOURCE REVERSE: src/projects/dw.tools.math.temporal.statistics/dw.tools.math.temporal.statistics.csproj -> ../dw.tools.math.statistics/dw.tools.math.statistics.csproj
PACKAGE IDENTITY (retained): tests/consumers/m3-gate/m3-gate-consumer.csproj -> <PackageReference Include="dw.tools.math.statistics" Version="[0.4.0-preview.6]" />
PACKAGE IDENTITY (retained): tests/consumers/m3-w02-c04/c04-consumer.csproj -> <PackageReference Include="dw.tools.math.statistics" Version="[0.4.0-preview.6]" />
SOURCE REVERSE: tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj -> ../../../src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj
SOURCE REVERSE: tests/projects/dw.tools.math.temporal.statistics.tests/dw.tools.math.temporal.statistics.tests.csproj -> ../../../src/projects/dw.tools.math.temporal.statistics/dw.tools.math.temporal.statistics.csproj
SOURCE REVERSE: tests/providers/m3-w02-c01/ManagedStatisticsSmoke.csproj -> ../../../src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj
SOURCE REVERSE: tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj -> ../../src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj
Standard error:
Unhandled exception. System.InvalidOperationException: Unexpected source lock reverse consumer: tools/dw.tools.math.benchmarks/packages.lock.json
   at Program.<<Main>$>g__Need|0_0(Boolean condition, String message) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-dda0a973f7fb458f993053dec3cbd9b5\repository\docs\planning\validate-m17-regression-dependency-graph.cs:line 11
   at Program.<Main>$(String[] args) in E:\data.temp\fhallot.temp\dw-tools-workflow-disposable-run-dda0a973f7fb458f993053dec3cbd9b5\repository\docs\planning\validate-m17-regression-dependency-graph.cs:line 62
