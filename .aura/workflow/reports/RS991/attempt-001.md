# RS991 Attempt 001 Payload Operations

- Operations: 25
- Changed: 9
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS990/attempt-001.json` | run=RS990 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS990/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS990/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-streaming-moment-combination-green-rs991.md` | bytes=469 |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/StreamingMomentCombination64.cs` | bytes=2775 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17StreamingMomentCombinationGreenTests.cs` | bytes=1812 |
| 8 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs` | bytes=15429 |
| 9 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs` | bytes=10751 |
| 10 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs` | bytes=4828 |
| 11 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingApiDispositionTests.cs` | bytes=9957 |
| 12 | `files.replace-from-staged` | Changed | `README.md` | bytes=62191 |
| 13 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04 state=in-progress |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1 state=in-progress |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1-R state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1-G state=in-progress |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1-V state=not-ready |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS990/attempt-001.json`
- Summary: run=RS990 attempt=1 lineage=exact
- After SHA-256: `777d5ca34cb9e814f285688247646bc9920fd8484d6f88a0e4d92f1a866df3b2`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS990/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS990/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-streaming-moment-combination-green-rs991.md`
- Summary: bytes=469
- After SHA-256: `b9f581626083acb5251549c6d2271e36663bdbe7fa7cc9188b1eb8c3cfc2be5e`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/StreamingMomentCombination64.cs`
- Summary: bytes=2775
- After SHA-256: `5b94145284f1ddfc657b984f137fdf32d77baf5b7e48a7fa4056e2781f61be5f`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17StreamingMomentCombinationGreenTests.cs`
- Summary: bytes=1812
- After SHA-256: `4105a483e44ff718451e142958207c5d1445a3e15c487dd56ddc940507453134`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs`
- Summary: bytes=15429
- Before SHA-256: `974b5b97bf64be3c1fa21f0415ede0d2418d717f2cf28358df94e41b09c85809`
- After SHA-256: `7064df864f8cf1a637ad1fa035213452a556f577b2b0ac35ab1da7e108784296`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs`
- Summary: bytes=10751
- Before SHA-256: `c98f34937873b322cc670278b525eccfe8f57bbd88922e9622ca8d033f7fa64e`
- After SHA-256: `f09dd42ea4339e49f8d241d26715b058b0f5f7a052e2ad061d929ba9638e3d52`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs`
- Summary: bytes=4828
- Before SHA-256: `ae0d1f00f904c635c487385a3035f72b7417844ffd6802e37247005d8245dcea`
- After SHA-256: `4ff6887d06f681b8684913b1d63635abc8f159aa126e2ab92ce5ced93a60dc63`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingApiDispositionTests.cs`
- Summary: bytes=9957
- Before SHA-256: `129b2ff3296c68145ac6375c928b03b7e671b6a56917362e8ee3c21d59a1d77e`
- After SHA-256: `fe717983d39cf5270494fe276fbfac11856b852b1dc0678579124ba0e31a7d03`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=62191
- Before SHA-256: `2e4823414d58a3036dee95e7cd0586f7ab64b20743cadc920a7ab43ec5561c1f`
- After SHA-256: `080f734b00d8d9fa5198d482b48487e6841ff1e31f5141168e3b499c0018b188`

## 13. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `90cb10cffccd1325d8efec9370e497b85abe315f81a88e3158f109a55a339b80`
- After SHA-256: `2a9beed439148d69c82c4c1cb65e3cf6f9bc0d72de9ef6614a338021c0acbc87`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03 state=done
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04 state=in-progress
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1 state=in-progress
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1-R state=done
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1-G state=in-progress
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1-V state=not-ready
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `6a042fb1833fc4db83f34bd53a4fbbb36b9b7a53ab1cccb89da19edbd5139901`

