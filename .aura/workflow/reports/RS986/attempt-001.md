# RS986 Attempt 001 Payload Operations

- Operations: 20
- Changed: 4
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS985/attempt-001.json` | run=RS985 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS985/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS985/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-streaming-window-merge-red-rs986.md` | bytes=2142 |
| 6 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17StreamingWindowMergeRedTests.cs` | bytes=2211 |
| 7 | `files.replace-from-staged` | Changed | `README.md` | bytes=61153 |
| 8 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03 state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04 state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1-R state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1-G state=not-ready |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1-V state=not-ready |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS985/attempt-001.json`
- Summary: run=RS985 attempt=1 lineage=exact
- After SHA-256: `777d0f7156cb1ff5a69e400671b743fb4e701e6ac39c6c765bfcae3b5b3edd42`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS985/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS985/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-streaming-window-merge-red-rs986.md`
- Summary: bytes=2142
- After SHA-256: `34cbe5029a1d1137d5eaef8093ed75be9d7ee8dfce8dd27af0c385fe0db316a9`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17StreamingWindowMergeRedTests.cs`
- Summary: bytes=2211
- After SHA-256: `d73828cf07a422e899f9401dba26ae2743187adc2fb35886d860a2ccc383e816`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=61153
- Before SHA-256: `525d52b7d46796026acd63d532abe6d28fd5f8f9d2e4d2f143f5572a44d49435`
- After SHA-256: `48aa43200e78c3e9cc52ecf74edf3b96192be42cc17a6ba5d737d3d5b5631a14`

## 8. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `c63f28e1b83f675b914043b925f33e56dbc37acd63e8b3d4126407508006c3c8`
- After SHA-256: `a4297dd1df71b5d3b198875e7afac0de86b0598a971f9959775d95161d328429`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03 state=done
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04 state=in-progress
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1 state=in-progress
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1-R state=in-progress
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1-G state=not-ready
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1-V state=not-ready
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

