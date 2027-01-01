# Run-next failure evidence

- Invocation: `run-next-20270101T122336Z-a242293545c238bb`
- Run: `RS1084`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS1084 failed before attempt allocation. classification=payload. The source repository remains unchanged and no durable attempt was created.
Payload error:
Baseline and target JSON values must differ.
Signature: PayloadOperationResult Require.JsonValueBaselineOrTarget(string relativePath, string jsonPointer, JsonNode? baselineValue, JsonNode? targetValue)
Payload source: PayloadContext.cs:line 440
