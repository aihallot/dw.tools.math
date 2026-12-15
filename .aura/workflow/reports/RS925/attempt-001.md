# RS925 Attempt 001 Payload Operations

- Operations: 15
- Changed: 4
- No change: 0
- Verified: 11
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS924/attempt-001.json` | run=RS924 attempt=1 lineage=exact |
| 2 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 3 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-exponential-red-fixtures-rs925.md` | bytes=1374 |
| 4 | `files.replace-from-staged` | Changed | `README.md` | bytes=48882 |
| 5 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17ExponentialRedTests.cs` | bytes=2059 |
| 6 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-R state=in-progress |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-G state=not-ready |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-V state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS924/attempt-001.json`
- Summary: run=RS924 attempt=1 lineage=exact
- After SHA-256: `7d3f83ac62c5c581f1dc59b7c00f685fc1a914666476726dc7694e73022d65cb`

## 2. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 3. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-exponential-red-fixtures-rs925.md`
- Summary: bytes=1374
- After SHA-256: `7c8f7ac3fa024706eb3439686abff2290db3a28d2dafde19c46ddcebd3bc7574`

## 4. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=48882
- Before SHA-256: `5f7ae4e31b38b711b5b8f3fbbc476e129349970a0bf5377790b6e30c0f5f1d01`
- After SHA-256: `2b37a4a7ea6bc7362c0ec6e2da6d7ccf72532382d6394a6f5d23dfb5974f1d11`

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17ExponentialRedTests.cs`
- Summary: bytes=2059
- After SHA-256: `18ff137adc4bf0690815a995b9091217340e1d316e0de5605419ae8eb47c98c9`

## 6. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `f2af23b9afbabf0417d54f638b3c75c75faa7dafa62e119e4139623190cba74a`
- After SHA-256: `5eff502d8041bb023deeb225a066e3e46eadb0a154e470a4644f4350f1609caa`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-R state=in-progress
- After SHA-256: `0eb2fef77ee065f197e8585f5f9b0863206d0b320a242225a3d4cad0392ad24c`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `0eb2fef77ee065f197e8585f5f9b0863206d0b320a242225a3d4cad0392ad24c`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `0eb2fef77ee065f197e8585f5f9b0863206d0b320a242225a3d4cad0392ad24c`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `0eb2fef77ee065f197e8585f5f9b0863206d0b320a242225a3d4cad0392ad24c`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `0eb2fef77ee065f197e8585f5f9b0863206d0b320a242225a3d4cad0392ad24c`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `0eb2fef77ee065f197e8585f5f9b0863206d0b320a242225a3d4cad0392ad24c`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `0eb2fef77ee065f197e8585f5f9b0863206d0b320a242225a3d4cad0392ad24c`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-G state=not-ready
- After SHA-256: `0eb2fef77ee065f197e8585f5f9b0863206d0b320a242225a3d4cad0392ad24c`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-V state=not-ready
- After SHA-256: `0eb2fef77ee065f197e8585f5f9b0863206d0b320a242225a3d4cad0392ad24c`

