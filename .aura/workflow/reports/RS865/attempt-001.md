# RS865 Attempt 001 Payload Operations

- Operations: 50
- Changed: 7
- No change: 0
- Verified: 43
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS864/attempt-001.json` | run=RS864 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS864/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS864/attempt-001.json` | pointer=/progress/completions/0/id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS864/attempt-001.json` | pointer=/progress/completions/0/afterState |
| 5 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-calendar-recurrence-red-readiness-rs865.md` | bytes=2177 |
| 7 | `files.replace-from-staged` | Changed | `README.md` | bytes=40635 |
| 8 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 9 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W02 not-ready->ready |
| 10 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W02-C01 not-ready->ready |
| 11 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 not-ready->ready |
| 12 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R not-ready->ready |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=ready |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01 state=ready |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 state=ready |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R state=ready |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-G state=not-ready |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-V state=not-ready |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02 state=not-ready |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1 state=not-ready |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1-R state=not-ready |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1-G state=not-ready |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1-V state=not-ready |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=not-ready |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03-T1 state=not-ready |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03-T1-R state=not-ready |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03-T1-G state=not-ready |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03-T1-V state=not-ready |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04-T1 state=not-ready |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04-T1-R state=not-ready |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04-T1-G state=not-ready |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04-T1-V state=not-ready |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 44 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 45 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 46 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 47 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 48 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 49 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 50 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS864/attempt-001.json`
- Summary: run=RS864 attempt=1 lineage=exact
- After SHA-256: `bdf85d3992ae1febbb25ca40909868523b3f3fa272b8d22e20ac81580b254f4d`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS864/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS864/attempt-001.json`
- Summary: pointer=/progress/completions/0/id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS864/attempt-001.json`
- Summary: pointer=/progress/completions/0/afterState

## 5. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-calendar-recurrence-red-readiness-rs865.md`
- Summary: bytes=2177
- After SHA-256: `9421d4d0d702be4d40c323f6a57a8825f0de3c8c95a73c1d6b08b4e728a4ea6c`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=40635
- Before SHA-256: `8446cc9badfe623836e9c33960ea42fdddb98cc9e32827c600c681d2ff01a46e`
- After SHA-256: `02081fbba83fe9407b76eeef8bae7ba094b9d110b18a7de5c3213f254e6c283e`

## 8. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `dafc23d1455427cd8d547e9630497489d8b42a523470b948622929cd87817b5e`
- After SHA-256: `b007c9615a894252c18cf8ce12d916b10b91c3ae188150c8495f9d9af361c7eb`

## 9. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 not-ready->ready
- Before SHA-256: `bb865da0e9c1d35f3c457015fa16d0c035afa38eb0027bf518e14cc102258b4c`
- After SHA-256: `5801a767706be1d9109c405a6c7fcf4e46b3a8f5b483a2fead5a7cd75fc18110`

## 10. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 not-ready->ready
- Before SHA-256: `5801a767706be1d9109c405a6c7fcf4e46b3a8f5b483a2fead5a7cd75fc18110`
- After SHA-256: `f14ca971f1853b7af3769456089e1eaf08750b1dbe4253681bc4cd7f4164fb97`

## 11. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 not-ready->ready
- Before SHA-256: `f14ca971f1853b7af3769456089e1eaf08750b1dbe4253681bc4cd7f4164fb97`
- After SHA-256: `58913dedb646480d92d8976c373d727bd5219ac71970c3ede5b014bd8594fa64`

## 12. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R not-ready->ready
- Before SHA-256: `58913dedb646480d92d8976c373d727bd5219ac71970c3ede5b014bd8594fa64`
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 state=ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 state=ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R state=ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=done
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=done
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-G state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-V state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1-R state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1-G state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1-V state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03-T1 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03-T1-R state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03-T1-G state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03-T1-V state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04-T1 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04-T1-R state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04-T1-G state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04-T1-V state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 44. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 45. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 46. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 47. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 48. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 49. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

## 50. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `301db47d36e1493ff0d507f61e57b2f2e64167cd9b367bf585bc90b9616ea6bb`

