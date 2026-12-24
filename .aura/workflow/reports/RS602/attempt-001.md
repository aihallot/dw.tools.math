# RS602 Attempt 001 Payload Operations

- Operations: 11
- Changed: 2
- No change: 0
- Verified: 9
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS601/attempt-001.json` | run=RS601 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-G state=in-progress |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-V state=not-ready |
| 8 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 9 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedDeclarationEvidence.cs` | bytes=62732 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-api-inventory-retained-verification-rs602.md` | bytes=1980 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS601/attempt-001.json`
- Summary: run=RS601 attempt=1 lineage=exact
- After SHA-256: `a94b89c6e4f974643053e34553de6e9aecdd8903c2436f9e19801f631655cd4d`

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
- Summary: bytes=62732
- Before SHA-256: `1569b6b4437fcad359b6c09d3a5b0a5cd08e6075ee6bc1366de30357bea36331`
- After SHA-256: `81fb182019efc66cdd8f738032bd380e9a33790906a2934cb609536be16f875d`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-api-inventory-retained-verification-rs602.md`
- Summary: bytes=1980
- After SHA-256: `5401c20e5c82de70f8f4599ab14c16a424575a36eb33cf78916648fda5f3a1e9`

