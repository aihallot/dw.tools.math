# RS678 Attempt 001 Payload Operations

- Operations: 24
- Changed: 9
- No change: 0
- Verified: 15
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS677/attempt-001.json` | run=RS677 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS677/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS677/preparation-proof.json` | pointer=/payloadCompiled |
| 4 | `require.json-value-equals` | Verified | `.workflow/runs/RS677/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=in-progress |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01 state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1-R state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1-V state=not-ready |
| 14 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 15 | `files.replace-from-staged` | Changed | `README.md` | bytes=18707 |
| 16 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-measurement-green-rs678.md` | bytes=3223 |
| 17 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/QuantityWithStandardUncertainty.cs` | bytes=3636 |
| 18 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16MeasurementGreenTests.cs` | bytes=9554 |
| 19 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj` | bytes=743 |
| 20 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/packages.lock.json` | bytes=126 |
| 21 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/packages.lock.json` | bytes=4026 |
| 22 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 23 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1-G ready->in-progress |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1-G state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS677/attempt-001.json`
- Summary: run=RS677 attempt=1 lineage=exact
- After SHA-256: `2181835e269438628a32370e24651cbfec997d98b8cac360819bb3b5119876b6`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS677/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS677/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS677/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `0465710cd32d6113631c2396ce06ae80434ca6c6fe22fe128ea3b294781bfa3c`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `0465710cd32d6113631c2396ce06ae80434ca6c6fe22fe128ea3b294781bfa3c`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `0465710cd32d6113631c2396ce06ae80434ca6c6fe22fe128ea3b294781bfa3c`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `0465710cd32d6113631c2396ce06ae80434ca6c6fe22fe128ea3b294781bfa3c`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=in-progress
- After SHA-256: `0465710cd32d6113631c2396ce06ae80434ca6c6fe22fe128ea3b294781bfa3c`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01 state=in-progress
- After SHA-256: `0465710cd32d6113631c2396ce06ae80434ca6c6fe22fe128ea3b294781bfa3c`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1 state=in-progress
- After SHA-256: `0465710cd32d6113631c2396ce06ae80434ca6c6fe22fe128ea3b294781bfa3c`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1-R state=done
- After SHA-256: `0465710cd32d6113631c2396ce06ae80434ca6c6fe22fe128ea3b294781bfa3c`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1-V state=not-ready
- After SHA-256: `0465710cd32d6113631c2396ce06ae80434ca6c6fe22fe128ea3b294781bfa3c`

## 14. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18707
- Before SHA-256: `fa3d80d16cc93d65a077ba1b8316229ce4509228a7c12ae30a16635c0847d4bf`
- After SHA-256: `681aec2ec1ace9b5017ffb1613fe2dee026a99421537ce1399b44e9f75b9c367`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-measurement-green-rs678.md`
- Summary: bytes=3223
- After SHA-256: `c905912ae34b3860c28c50cede0e21cc33b75aef83a72ae5bf3914dee3a4e2e3`

## 17. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/QuantityWithStandardUncertainty.cs`
- Summary: bytes=3636
- After SHA-256: `ec3c832b79fa0c366dd735480aa2445ff508e15866bedae5d32406262defcd38`

## 18. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16MeasurementGreenTests.cs`
- Summary: bytes=9554
- After SHA-256: `422e38516b5e1ae3a0bcd2b59fb47e9f26704f7e3b3062d358bcbf527ee181f2`

## 19. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj`
- Summary: bytes=743
- Before SHA-256: `b7876b943c5f45afc76fce3fa1869ec2e28e20529068c15fd6525bb90856d6c1`
- After SHA-256: `eabdf3c88b9febb343fb15ca6fdb47dcd8a4292b5f90c70d11a83fd5c36a538e`

## 20. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/packages.lock.json`
- Summary: bytes=126
- Before SHA-256: `43db74eec805a02a5184ad281fc41e169e3f40c0551ee457fbd7f9a851d6f1c2`
- After SHA-256: `b23a6aefc2afb063effe6318ac6e380f79e6110d1594c24438d0632f42fb56dc`

## 21. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/packages.lock.json`
- Summary: bytes=4026
- Before SHA-256: `666d84a2613528f0ebe09d3d0304ae2961d475f6848844e8ddd624064c85c197`
- After SHA-256: `5ba1227c44ba15632816e7f9db0594f4aeeb213ffd53bdb3c80b7948ea6ac8d3`

## 22. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `e39e8ecd7bf3dc5bc382e17b3a22b4329cdaf7d45ba76ff4e4dc428738ce4d4a`
- After SHA-256: `109a19074b692a72de0b93319bb4e84787f98045bae3e95b37309e81c75cae29`

## 23. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1-G ready->in-progress
- Before SHA-256: `0465710cd32d6113631c2396ce06ae80434ca6c6fe22fe128ea3b294781bfa3c`
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1-G state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

