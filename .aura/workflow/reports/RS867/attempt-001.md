# RS867 Attempt 001 Payload Operations

- Operations: 39
- Changed: 4
- No change: 0
- Verified: 35
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS866/attempt-001.json` | run=RS866 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS866/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS866/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS866/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS866/attempt-001.json` | pointer=/validations/1/Id |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS866/attempt-001.json` | pointer=/validations/1/ExitCode |
| 7 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-calendar-label-contract-refinement-rs867.md` | bytes=3847 |
| 9 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m14-calendar-label-contract-limits-rs867.json` | bytes=3192 |
| 10 | `files.replace-from-staged` | Changed | `README.md` | bytes=41452 |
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
- Path: `.aura/workflow/reports/RS866/attempt-001.json`
- Summary: run=RS866 attempt=1 lineage=exact
- After SHA-256: `1d0336d8f08c2ee2206f08d32d047d4fd00b2b748ac1f26cc821e6be7b6454e6`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS866/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS866/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS866/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS866/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS866/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 7. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-calendar-label-contract-refinement-rs867.md`
- Summary: bytes=3847
- After SHA-256: `977bc176cda5076b277a2d23736f2656afb0d655285fd7a15b9ebe1ef9c5d83e`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m14-calendar-label-contract-limits-rs867.json`
- Summary: bytes=3192
- After SHA-256: `a618e6385ced4527b6e321b363d4200ef736b5d96a647527ada1f9b5fe0c5c31`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=41452
- Before SHA-256: `0c84a3937d5bfd28957bee1bb57becd708d4d22f3b77c99ee632d88c76edc7f1`
- After SHA-256: `9a6c6cb3bc6c773c5faf01980f9b059a87e04493de3e05e93b562dfee306f30a`

## 11. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `72ad424981f12f5be7068596dea91dbf4e2b7fc40a037debb15fc750b92fb890`
- After SHA-256: `4736133f7d6a779376d45bd7265e3863da958b1c2268c8d452955d555374ee70`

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

