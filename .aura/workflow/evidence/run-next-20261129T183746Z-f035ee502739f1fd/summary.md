# Run-next failure evidence

- Invocation: `run-next-20261129T183746Z-f035ee502739f1fd`
- Run: `RS481`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS481 failed before attempt allocation. classification=payload. The source repository remains unchanged and no durable attempt was created.
Payload error:
JSON edit delegate failed for docs/planning/backlog.json: RS481 baseline paths.
Signature: PayloadOperationResult Json.EditObject(string relativePath, Action<JsonObject> edit)
---> System.InvalidOperationException: RS481 baseline paths.
Payload source: payload.cs:line 35
