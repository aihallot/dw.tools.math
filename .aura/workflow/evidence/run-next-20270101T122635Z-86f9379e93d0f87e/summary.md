# Run-next failure evidence

- Invocation: `run-next-20270101T122635Z-86f9379e93d0f87e`
- Run: `RS1084`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS1084 failed before attempt allocation. classification=payload. The source repository remains unchanged and no durable attempt was created.
Payload error:
Planning renderer failed:
planning invalid: Missing evidence file .aura/workflow/reports/RS1084/attempt-001.json
Payload source: payload.cs:line 36
