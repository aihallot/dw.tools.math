# RS634 Attempt 001 Payload Operations

- Operations: 23
- Changed: 5
- No change: 0
- Verified: 18
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS633/attempt-001.json` | run=RS633 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-V state=blocked |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=in-progress |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01 state=in-progress |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C01 state=in-progress |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C01-T1 state=in-progress |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C01-T1-C state=not-ready |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 12 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 13 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS633/attempt-001.json` | pointer=/validations/0/Id |
| 14 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS633/attempt-001.json` | pointer=/validations/0/ExitCode |
| 15 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS633/attempt-001.json` | pointer=/validations/0/StandardOutput |
| 16 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS633/attempt-001.json` | pointer=/boundaryViolations |
| 17 | `files.replace-from-staged` | Changed | `README.md` | bytes=18159 |
| 18 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m15-quantity-observation-protocol-rs634.md` | bytes=4405 |
| 19 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 20 | `project-plan.converge-node-to-done` | Changed | `.aura/workflow/plan/project.json` | node=M15-W01-C01-T1-A in-progress->implemented->validated->done |
| 21 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M15-W01-C01-T1-B not-ready->ready |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C01-T1-A state=done |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C01-T1-B state=ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS633/attempt-001.json`
- Summary: run=RS633 attempt=1 lineage=exact
- After SHA-256: `4ddfcd77769001ec70c9aff0856bba4f83afd70b471331149598a849ee674715`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-V state=blocked
- After SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=in-progress
- After SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01 state=in-progress
- After SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01 state=in-progress
- After SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01-T1 state=in-progress
- After SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01-T1-C state=not-ready
- After SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`

## 12. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 13. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS633/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 14. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS633/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 15. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS633/attempt-001.json`
- Summary: pointer=/validations/0/StandardOutput

## 16. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS633/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 17. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18159
- Before SHA-256: `fd408cdbe19b28f68d8359cdfe73da30182cc9d5374fbc9bb4691ccce8eeb0d6`
- After SHA-256: `d4c413a0025e30df7879e04aa9f511dbcab1eaf39e0bffced9f7643dd110fedf`

## 18. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m15-quantity-observation-protocol-rs634.md`
- Summary: bytes=4405
- After SHA-256: `df5093c161504715939bd970c25d7d39735e8f8eb796633ba2fb0ddf3cb8fcc6`

## 19. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `030626439b3c80f241f64a8bf8393a7026abe61adcd923150fdc5079eeddf285`
- After SHA-256: `b2236ab773317765fa21bc418451eaec85039f58ae74bc6f0bc3a69880e1f254`

## 20. `project-plan.converge-node-to-done`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01-T1-A in-progress->implemented->validated->done
- Before SHA-256: `57e90fd1022a41bbba838f4b59ce10ff70fb9e39fc0bd4a7f4d7479cdbbde5a2`
- After SHA-256: `bc823f70e798a9ff2fa8d300835485f02d4db501173c0a5701e6fe2ed807fde3`

## 21. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01-T1-B not-ready->ready
- Before SHA-256: `bc823f70e798a9ff2fa8d300835485f02d4db501173c0a5701e6fe2ed807fde3`
- After SHA-256: `d4b99163c455a187561015822ffd31a5ca65700dcf804bf452388777770e9252`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01-T1-A state=done
- After SHA-256: `d4b99163c455a187561015822ffd31a5ca65700dcf804bf452388777770e9252`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01-T1-B state=ready
- After SHA-256: `d4b99163c455a187561015822ffd31a5ca65700dcf804bf452388777770e9252`

