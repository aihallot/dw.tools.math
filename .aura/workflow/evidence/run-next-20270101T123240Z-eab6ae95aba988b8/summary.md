# Run-next failure evidence

- Invocation: `run-next-20270101T123240Z-eab6ae95aba988b8`
- Run: `RS1084`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS1084 failed before attempt allocation. classification=payload-target-reentry. The source repository remains unchanged and no durable attempt was created.
Payload error:
JSON edit delegate failed for docs/planning/backlog.json: T2 closure baseline changed
Signature: PayloadOperationResult Json.EditObject(string relativePath, Action<JsonObject> edit)
---> System.InvalidOperationException: T2 closure baseline changed
Payload source: payload.cs:line 15
