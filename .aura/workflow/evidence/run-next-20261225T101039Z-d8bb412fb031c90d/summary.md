# Run-next failure evidence

- Invocation: `run-next-20261225T101039Z-d8bb412fb031c90d`
- Run: `RS1048`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS1048 failed before attempt allocation. classification=payload. The source repository remains unchanged and no durable attempt was created.
Payload error:
Project node 'M18-W01-C01-T1-A' cannot transition from ready to done.
Signature: PayloadOperationResult ProjectPlan.TransitionNode(string nodeId, string baselineState, string targetState)
---> Dw.Tools.Workflow.WorkflowException: Project node 'M18-W01-C01-T1-A' cannot transition from ready to done.
Payload source: PayloadProjectPlan.cs:line 460
