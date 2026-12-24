# RS606 Attempt 001 Payload Operations

- Operations: 11
- Changed: 2
- No change: 0
- Verified: 9
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS605/attempt-001.json` | run=RS605 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-G state=in-progress |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-V state=not-ready |
| 8 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 9 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedDeclarationEvidence.cs` | bytes=75476 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-api-inventory-current-verification-rs606.md` | bytes=1967 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS605/attempt-001.json`
- Summary: run=RS605 attempt=1 lineage=exact
- After SHA-256: `f93280979ce1a5454c11c7472557f083071d5ded77e983dd3ac533b04f18a7ac`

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
- Path: `docs/engineering/VerifyM12RetainedDeclarationEvidence.cs`
- Summary: bytes=75476
- Before SHA-256: `81fb182019efc66cdd8f738032bd380e9a33790906a2934cb609536be16f875d`
- After SHA-256: `b7729b774155f715ea068eefbbb95f15dd82061842950ee686ae3f18497d8a57`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-api-inventory-current-verification-rs606.md`
- Summary: bytes=1967
- After SHA-256: `3b08492f607bba03af4140ad3a8f63b78e9c9bbecc77bbe2fa46481c7c225520`

