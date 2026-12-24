# RS571 Attempt 001 Payload Operations

- Operations: 8
- Changed: 2
- No change: 0
- Verified: 6
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS570/attempt-001.json` | run=RS570 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-G state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-V state=not-ready |
| 5 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 6 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 7 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12ModernizedFullRegression.cs` | bytes=10459 |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-modernized-full-regression-rs571.md` | bytes=1192 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS570/attempt-001.json`
- Summary: run=RS570 attempt=1 lineage=exact
- After SHA-256: `3efeb99f6f2058c3731ddbcea0b36d64f00020264b8023d6e5694e240e61d068`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-R state=done
- After SHA-256: `bb4388abdffd54fe50aeafa3f1c094e5fad79e523357a776d13410470690b3f2`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-G state=in-progress
- After SHA-256: `bb4388abdffd54fe50aeafa3f1c094e5fad79e523357a776d13410470690b3f2`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-V state=not-ready
- After SHA-256: `bb4388abdffd54fe50aeafa3f1c094e5fad79e523357a776d13410470690b3f2`

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12ModernizedFullRegression.cs`
- Summary: bytes=10459
- After SHA-256: `73c526d7bc438f7889634ba27c69b9eab2f72a4e5a715de8560a0a384c00579d`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-modernized-full-regression-rs571.md`
- Summary: bytes=1192
- After SHA-256: `fbe0f23773b636767679d6e6a81b3592eb952866cd4d7647211a61509050768a`

