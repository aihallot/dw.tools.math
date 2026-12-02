# Run-next failure evidence

- Invocation: `run-next-20261202T130448Z-18a7cf8f5edc6e28`
- Run: `RS575`
- Attempt allocated: `no`
- Failed stage: `pre-attempt`
- Classification: `workflow-refusal`
- Working tree changed: `no`
- Safe next action: `dwf run next`

## Error

Run preparation gate RS575 failed before attempt allocation. classification=payload. The source repository remains unchanged and no durable attempt was created.
Payload error:
Report correction source mismatch: expected null.
Signature: PayloadOperationResult Workflow.RequirePriorSuccess(string runId, int attempt, string commitMessage, string executorToolVersion, int priorInvocationFailureCount, int preparationFailureCount, int allocatedAttemptFailureCount, bool firstPassSucceeded, bool expectedCorrectionMode = false, Nullable<int> expectedCorrectionSourceAttempt = null)
---> Dw.Tools.Workflow.WorkflowException: Report correction source mismatch: expected null.
Payload source: PayloadWorkflow.cs:line 147
