# RS604 Attempt 001 Payload Operations

- Operations: 12
- Changed: 3
- No change: 0
- Verified: 9
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS603/attempt-001.json` | run=RS603 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-G state=in-progress |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-V state=not-ready |
| 8 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 9 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/InspectM12EvaluatedProjects.cs` | bytes=12489 |
| 11 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12PinnedAssemblies.cs` | bytes=23645 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-api-inventory-current-roster-rs604.md` | bytes=1866 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS603/attempt-001.json`
- Summary: run=RS603 attempt=1 lineage=exact
- After SHA-256: `690adf60ff004c0ac51599cd892cde819ebb761d1ce8f560081ac7f5f4f1fd45`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01 state=done
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02 state=in-progress
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1 state=in-progress
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-R state=done
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-G state=in-progress
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-V state=not-ready
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/InspectM12EvaluatedProjects.cs`
- Summary: bytes=12489
- Before SHA-256: `5ef1df909acd65bdd9d17537c230167933780115c2ab2ad1a065f2553624343b`
- After SHA-256: `f99dd20fcacfa8fcea805f039de8dac664b386f7fd7883be8bf5e0a12a7c90da`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12PinnedAssemblies.cs`
- Summary: bytes=23645
- Before SHA-256: `c09d7ef9ded2563e93caa7d310cb857805052b9512b2720c92a634592627fc08`
- After SHA-256: `00409a486a3bc89c281f6051e86f1350ab1078dd584937e7089f860e59646ef1`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-api-inventory-current-roster-rs604.md`
- Summary: bytes=1866
- After SHA-256: `0aee3167004a30f25507107194d58720fdcc7fa79813f744e28567773c99432d`

