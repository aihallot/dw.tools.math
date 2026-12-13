# Run-next failure evidence

- Invocation: `run-next-20261213T000022Z-a499fc2d0994ee37`
- Run: `RS848`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS848 failed before attempt allocation. classification=payload. The source repository remains unchanged and no durable attempt was created.
Payload error:
Lock helper failed: MATH-RS848: locked replay or retained lock bytes changed
System.IO.InvalidDataException: MATH-RS848: locked replay or retained lock bytes changed
Payload source: payload.cs:line 27
