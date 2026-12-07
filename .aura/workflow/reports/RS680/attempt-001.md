# RS680 Attempt 001 Payload Operations

- Operations: 22
- Changed: 6
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS679/attempt-001.json` | run=RS679 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS679/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS679/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS679/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS679/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1 state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1-R state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1-G state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1-V state=not-ready |
| 16 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 17 | `files.replace-from-staged` | Changed | `README.md` | bytes=18769 |
| 18 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-reporting-and-reference-errors-green-rs680.md` | bytes=3565 |
| 19 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/MeasurementReporting.cs` | bytes=6499 |
| 20 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/ReferenceErrors.cs` | bytes=2761 |
| 21 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16ReportingAndErrorsGreenTests.cs` | bytes=13839 |
| 22 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS679/attempt-001.json`
- Summary: run=RS679 attempt=1 lineage=exact
- After SHA-256: `5e2d37c2299d174417b170c044abc75853b902485d350346a13a09f66f1af841`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS679/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS679/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS679/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS679/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01 state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1 state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1-R state=done
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1-G state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1-V state=not-ready
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 16. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 17. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18769
- Before SHA-256: `d1de8743cbc0220fefda230ced6c0246ff29a98d9e899f14088594792fb17dcc`
- After SHA-256: `f0a261430a217bbea2d021ffb30484ecb5b695111e4a80828e08d3f9422eb575`

## 18. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-reporting-and-reference-errors-green-rs680.md`
- Summary: bytes=3565
- After SHA-256: `f76a2d722c15125133dcd5516157b4cc33558f4d380eb83997679d1ce4fbac72`

## 19. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/MeasurementReporting.cs`
- Summary: bytes=6499
- After SHA-256: `84b070189848c38bb3632a1605d7737f13d486e9dc20fdc39cf3c963ba31d61d`

## 20. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/ReferenceErrors.cs`
- Summary: bytes=2761
- After SHA-256: `2b197649174b15c232febe409f2fc704f9bdedde17756b872eed4df09582de2a`

## 21. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16ReportingAndErrorsGreenTests.cs`
- Summary: bytes=13839
- After SHA-256: `c2ece93cac55afa33ab1ab8ed000f6504163ad50a132d666ea2f973b6e2549db`

## 22. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `a766e1c2f9842bdf090ba28a7f5397e69d7412cb7ca4d4e0d25d770d22ede753`
- After SHA-256: `dbb974781b64a6323b52877b63c732e8a1e985840f29698772e4210165911bda`

