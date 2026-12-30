# Run-next failure evidence

- Invocation: `run-next-20261230T100201Z-00154596c91592ee`
- Run: `RS1061`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS1061 failed before attempt allocation. classification=payload. The source repository remains unchanged and no durable attempt was created.
Payload error:
Project node 'M18-W01-C03-T1-R' cannot transition from in-progress to done.
Signature: PayloadOperationResult ProjectPlan.TransitionNode(string nodeId, string baselineState, string targetState)
---> Dw.Tools.Workflow.WorkflowException: Project node 'M18-W01-C03-T1-R' cannot transition from in-progress to done.
Payload source: PayloadProjectPlan.cs:line 460
