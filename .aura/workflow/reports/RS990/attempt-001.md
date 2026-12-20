# RS990 Attempt 001 Payload Operations

- Operations: 25
- Changed: 9
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS989/attempt-001.json` | run=RS989 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS989/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS989/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-streaming-window-green-rs990.md` | bytes=367 |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/StreamingCountWindow64.cs` | bytes=1589 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17StreamingCountWindowGreenTests.cs` | bytes=1657 |
| 8 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs` | bytes=15397 |
| 9 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs` | bytes=10751 |
| 10 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs` | bytes=4828 |
| 11 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingApiDispositionTests.cs` | bytes=9957 |
| 12 | `files.replace-from-staged` | Changed | `README.md` | bytes=61962 |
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
- Path: `.aura/workflow/reports/RS989/attempt-001.json`
- Summary: run=RS989 attempt=1 lineage=exact
- After SHA-256: `df0221b7160ec6feda5144671609f0e0c2f7621f4a137727006c479938f353af`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS989/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS989/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-streaming-window-green-rs990.md`
- Summary: bytes=367
- After SHA-256: `348a5d2da79949bb511e1c81f86bac2a4c46630a6a379a849ac43892b0d57c61`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/StreamingCountWindow64.cs`
- Summary: bytes=1589
- After SHA-256: `9e8d088b7c1b4c1ece77bc753bc30ec66678e9d46a1c44009358af588c2b862d`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17StreamingCountWindowGreenTests.cs`
- Summary: bytes=1657
- After SHA-256: `4ba3c02d6f5fd560945cdec623e528f245b1d5f6bead6952e51f2b8f6ce67781`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs`
- Summary: bytes=15397
- Before SHA-256: `10d018a301176b79e71acca697eeb2983d38990156379818fc6729f84a619982`
- After SHA-256: `974b5b97bf64be3c1fa21f0415ede0d2418d717f2cf28358df94e41b09c85809`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs`
- Summary: bytes=10751
- Before SHA-256: `5aba074e3c09c32ae142961a70a386d1ad69b60102e6c115f792fb8a614aff76`
- After SHA-256: `c98f34937873b322cc670278b525eccfe8f57bbd88922e9622ca8d033f7fa64e`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs`
- Summary: bytes=4828
- Before SHA-256: `9f93201bcce3f1bcf27ab248a94eb7f76df841d8a20e337b3805a1f31b19dea7`
- After SHA-256: `ae0d1f00f904c635c487385a3035f72b7417844ffd6802e37247005d8245dcea`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingApiDispositionTests.cs`
- Summary: bytes=9957
- Before SHA-256: `d01f9512424997bd2d5695919a2686124a6ae675a06635b6ee7dd8a1768a167d`
- After SHA-256: `129b2ff3296c68145ac6375c928b03b7e671b6a56917362e8ee3c21d59a1d77e`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=61962
- Before SHA-256: `044daac2ea22efbcac24ce98580278829d9233e79ab219f8dec08edc175590f5`
- After SHA-256: `2e4823414d58a3036dee95e7cd0586f7ab64b20743cadc920a7ab43ec5561c1f`

## 13. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `6e18ceea88ca611d1495c360514e279bc073682c5fa41fe33b51c0a500d90aea`
- After SHA-256: `10b9a6400b116bfcf36acfdd9c4821f7e474288557c18c1e079fbf0517b29e80`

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

