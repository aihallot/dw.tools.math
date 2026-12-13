# RS870 Attempt 001 Payload Operations

- Operations: 39
- Changed: 4
- No change: 0
- Verified: 35
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS869/attempt-001.json` | run=RS869 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS869/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS869/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS869/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS869/attempt-001.json` | pointer=/validations/1/Id |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS869/attempt-001.json` | pointer=/validations/1/ExitCode |
| 7 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-business-day-contract-rs870.md` | bytes=3932 |
| 9 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m14-business-day-limits-rs870.json` | bytes=3611 |
| 10 | `files.replace-from-staged` | Changed | `README.md` | bytes=41383 |
| 11 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01 state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 state=in-progress |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R state=in-progress |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-G state=not-ready |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-V state=not-ready |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02 state=not-ready |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=not-ready |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS869/attempt-001.json`
- Summary: run=RS869 attempt=1 lineage=exact
- After SHA-256: `7bf3b5f53d4bbfcf8f9ff0397298b4b79acc399359f216a827da89725112738d`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS869/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS869/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS869/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS869/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS869/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 7. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-business-day-contract-rs870.md`
- Summary: bytes=3932
- After SHA-256: `8f7b31d1817c758e02c94afd3858e69fcb036c6e393f896f061429363c040e22`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m14-business-day-limits-rs870.json`
- Summary: bytes=3611
- After SHA-256: `abaa20ef13bd8b36095cb265644c29f8ae22c892bebd4cd76544c81f9c80a89a`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=41383
- Before SHA-256: `e8603856f9316af9ba83df3886b3b1a3eb10c781e172f63faa19082a48554c34`
- After SHA-256: `8a2de6830a08f7e31112e547b683881f482ad51ecc6a8f0fa2749029d5615d59`

## 11. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `7327fce3033cba9c01fae430ffe737cf990932a95db5c2336981c6b57182c1a0`
- After SHA-256: `e8b6acac47cf5cb34417419d3289b738fbd4ba8e96aed1707f5d362b38c74953`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=in-progress
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 state=in-progress
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 state=in-progress
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R state=in-progress
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=done
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=done
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-G state=not-ready
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-V state=not-ready
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02 state=not-ready
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=not-ready
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

