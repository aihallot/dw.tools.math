# RS938 Attempt 001 Payload Operations

- Operations: 18
- Changed: 5
- No change: 0
- Verified: 13
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS937/attempt-001.json` | run=RS937 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS937/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS937/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/GammaDistribution64.cs` | bytes=5603 |
| 6 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17GammaEvaluationTests.cs` | bytes=3979 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-gamma-evaluation-green-rs938.md` | bytes=1336 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=51360 |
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
- Path: `.aura/workflow/reports/RS937/attempt-001.json`
- Summary: run=RS937 attempt=1 lineage=exact
- After SHA-256: `5d5bdb526cc4c24a6e0422d4a58762c31e1e4b58711a35ba046d30b2369f699e`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS937/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS937/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/GammaDistribution64.cs`
- Summary: bytes=5603
- After SHA-256: `4d83f35786a18393bed7515004a0206a3271482520b1e9c89f6c4c69a82a8657`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17GammaEvaluationTests.cs`
- Summary: bytes=3979
- After SHA-256: `b039fb1dc40db4dedb1b9b46146c1a98f678ad6c41ed56d908523c76a8e82593`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-gamma-evaluation-green-rs938.md`
- Summary: bytes=1336
- After SHA-256: `f2cae88d06ecabda1c1f1b41cee7034f4ecf52397564f64204ca7d592dd10a57`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=51360
- Before SHA-256: `ecad7bf621d9305869033388251bdb1aacb90260f8e016624f284235c91ee4fa`
- After SHA-256: `edf1afee58a1dfd6bfcf443b96df210306034824f1fea43b1412535bfe9354e8`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `575036bcb9734815da0c8896b2613d2ebcc6879de455c5c60963d41c5c80c8d8`
- After SHA-256: `eff2695ea1444dcc5cca1224725e451102b0b482c3edf777e365a82f9dd09fab`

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

