# RS936 Attempt 001 Payload Operations

- Operations: 18
- Changed: 5
- No change: 0
- Verified: 13
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS935/attempt-001.json` | run=RS935 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS935/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS935/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/NormalDistribution64.cs` | bytes=5353 |
| 6 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17NormalQuantileTests.cs` | bytes=1808 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-normal-quantile-green-rs936.md` | bytes=710 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=51020 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-R state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-G state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-V state=not-ready |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS935/attempt-001.json`
- Summary: run=RS935 attempt=1 lineage=exact
- After SHA-256: `7b78fbc75d47239fc7f53e42ce39ffd9aeea6d0fec66ee7f49d0c869d8d1fdfd`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS935/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS935/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/NormalDistribution64.cs`
- Summary: bytes=5353
- Before SHA-256: `5ba24a9e7ea184943760071ccc9e1d7edc15b92aab1b6d2c19e89080470229ea`
- After SHA-256: `aec4c2b0fe58bbfab74361d721a6597f5f51cf76fcbefcc878fbce2261839ce0`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17NormalQuantileTests.cs`
- Summary: bytes=1808
- After SHA-256: `810fd5aa639574a8d6e1abda7b8ab2eb1e99797e4d543b79a6c9b00471371f1a`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-normal-quantile-green-rs936.md`
- Summary: bytes=710
- After SHA-256: `1f47e7304f2536247847446b98f6a929e691063b15d23c43d95c59a0e1eb6f7c`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=51020
- Before SHA-256: `b3d3371952892f89694f135886623704817579c8e2d3697fbbe9abc6c42e9186`
- After SHA-256: `8ce448ab45aaca7e5346181b7ebbcc7557e41a756d99d3dd03a2fd399c46633a`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `bc0ba214bf8e84575fb26aedb35a69a93f5433129363daf1053bb72a5ea384a8`
- After SHA-256: `a0559434664176638b50985302270c4d883e478cbb5ca0d05d50e10ae57a5286`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-R state=done
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-G state=in-progress
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-V state=not-ready
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

