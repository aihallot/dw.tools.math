# RS866 Attempt 001 Payload Operations

- Operations: 40
- Changed: 9
- No change: 0
- Verified: 31
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS865/attempt-001.json` | run=RS865 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS865/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 4 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-calendar-recurrence-red-observation-rs866.md` | bytes=1711 |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/ObserveM14CalendarRecurrenceSurface.cs` | bytes=13657 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m14-calendar-recurrence-oracles.json` | bytes=11252 |
| 7 | `files.replace-from-staged` | Changed | `README.md` | bytes=41031 |
| 8 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 9 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W02 ready->in-progress |
| 10 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W02-C01 ready->in-progress |
| 11 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 ready->in-progress |
| 12 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R ready->in-progress |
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
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS865/attempt-001.json`
- Summary: run=RS865 attempt=1 lineage=exact
- After SHA-256: `23eb25621b70680acfadff8f9702476b822122edaf6765aa1c8bce99ba024a51`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS865/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 4. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-calendar-recurrence-red-observation-rs866.md`
- Summary: bytes=1711
- After SHA-256: `749517d3d6e6f43a55c84927075aec6a9b9b3b069d29da79c52d1823d50c0f36`

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ObserveM14CalendarRecurrenceSurface.cs`
- Summary: bytes=13657
- After SHA-256: `06b376aef7bfbaf48aeec0cf4665fe966b75a803d211375ea2574c3a0e5f80ab`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m14-calendar-recurrence-oracles.json`
- Summary: bytes=11252
- After SHA-256: `56eb08a49cad86dc787662b228c5b16b127a6d4e68c96628d7bfa09e28dcbe53`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=41031
- Before SHA-256: `02081fbba83fe9407b76eeef8bae7ba094b9d110b18a7de5c3213f254e6c283e`
- After SHA-256: `0c84a3937d5bfd28957bee1bb57becd708d4d22f3b77c99ee632d88c76edc7f1`

## 8. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `426492b379602c19d673c3b43df47ee969fa84d5ca54fb2c88a4e918d387bdb0`
- After SHA-256: `a47ec6ac075f1eab8a1419419bf29db1540773307e4d3dd58362770060175f16`

## 9. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 ready->in-progress
- Before SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`
- After SHA-256: `03fee28ee102dc77d5b7d845104cd632f475b14b873d0d805a70f8b0051cef0b`

## 10. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 ready->in-progress
- Before SHA-256: `03fee28ee102dc77d5b7d845104cd632f475b14b873d0d805a70f8b0051cef0b`
- After SHA-256: `26180eb9f0218c9ffa1f0b60abd405e7fa41ccc7e86be6c66035deab4cded128`

## 11. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 ready->in-progress
- Before SHA-256: `26180eb9f0218c9ffa1f0b60abd405e7fa41ccc7e86be6c66035deab4cded128`
- After SHA-256: `e775c47741e935f4e5df52a44548b818103314be731da03f4c33d5d522efeff9`

## 12. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R ready->in-progress
- Before SHA-256: `e775c47741e935f4e5df52a44548b818103314be731da03f4c33d5d522efeff9`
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

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `bf039a8ce7c3dccbc0c95423ca81b2409fb5dbc674e0fc9e35005e7d272b6412`

