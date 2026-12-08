# RS706 Attempt 001 Payload Operations

- Operations: 49
- Changed: 14
- No change: 0
- Verified: 35
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS705/attempt-001.json` | run=RS705 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS705/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS705/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS705/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS705/attempt-001.json` | pointer=/validations/1/Id |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS705/attempt-001.json` | pointer=/validations/1/ExitCode |
| 7 | `require.json-value-equals` | Verified | `.workflow/runs/RS705/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01 state=blocked |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C03 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05-T2 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05-T2-V state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=in-progress |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01 state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C02 state=done |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C02-T1 state=done |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C02-T1-R state=done |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C02-T1-G state=done |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C02-T1-V state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03 state=in-progress |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1 state=in-progress |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-R state=done |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-V state=not-ready |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04 state=not-ready |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=not-ready |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 34 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 35 | `files.replace-from-staged` | Changed | `src/projects/dw.quantities/ElectricFieldStrength.cs` | bytes=989 |
| 36 | `files.replace-from-staged` | Changed | `src/projects/dw.quantities/ElectricFlux.cs` | bytes=949 |
| 37 | `files.replace-from-staged` | Changed | `src/projects/dw.quantities/MagneticFluxDensity.cs` | bytes=979 |
| 38 | `files.replace-from-staged` | Changed | `src/projects/dw.quantities/MagneticFlux.cs` | bytes=960 |
| 39 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/ExactElectromagneticRelations.cs` | bytes=5595 |
| 40 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs` | bytes=25896 |
| 41 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16MechanicsRedTests.cs` | bytes=7583 |
| 42 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16ElectricalRedTests.cs` | bytes=6070 |
| 43 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs` | bytes=18104 |
| 44 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16ElectromagneticNominalGreenTests.cs` | bytes=7249 |
| 45 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16ElectromagneticRelationsGreenTests.cs` | bytes=18384 |
| 46 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-electromagnetic-relations-green-rs706.md` | bytes=4570 |
| 47 | `files.replace-from-staged` | Changed | `README.md` | bytes=18162 |
| 48 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 49 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-G state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS705/attempt-001.json`
- Summary: run=RS705 attempt=1 lineage=exact
- After SHA-256: `72e18e788688b3dcd6556d5284ec8c7f69c4b138e23d18130105cc4ceb35cc9c`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS705/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS705/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS705/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS705/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS705/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS705/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01 state=blocked
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C03 state=done
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05-T2 state=blocked
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05-T2-V state=blocked
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=in-progress
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01 state=done
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C02 state=done
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C02-T1 state=done
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C02-T1-R state=done
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C02-T1-G state=done
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C02-T1-V state=done
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03 state=in-progress
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1 state=in-progress
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-R state=done
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-V state=not-ready
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04 state=not-ready
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=not-ready
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

## 34. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 35. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.quantities/ElectricFieldStrength.cs`
- Summary: bytes=989
- After SHA-256: `e320c16fbb82193e859e62d9032e3720a102feca30b63cff07a5388fb4d3d7d2`

## 36. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.quantities/ElectricFlux.cs`
- Summary: bytes=949
- After SHA-256: `a044458147986b54747b51f9f067396e68753e6971c696582af57d756636ecda`

## 37. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.quantities/MagneticFluxDensity.cs`
- Summary: bytes=979
- After SHA-256: `eec0750fd35c4faa8fe2ba3e54a1631015619d8e612feb0350541dc6720f4ebe`

## 38. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.quantities/MagneticFlux.cs`
- Summary: bytes=960
- After SHA-256: `e12aba114523c1edeb453bd21853ca2e111f3604ce61ff410350afbc56481269`

## 39. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/ExactElectromagneticRelations.cs`
- Summary: bytes=5595
- After SHA-256: `09b59f71a423ce9a81e890b40d85d91145dc11a04c547778089db5ab3f06bd5a`

## 40. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs`
- Summary: bytes=25896
- Before SHA-256: `a70552870d3d4f124036595e8b5d3fee80f6a8fd0cb395c65fec6ec5628260fa`
- After SHA-256: `f4032a7ea508fe1a53a5ce8a6ef1d16791ef79e4dba2b95fc9ed010264f65bfc`

## 41. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16MechanicsRedTests.cs`
- Summary: bytes=7583
- Before SHA-256: `41775e43fd81a5c4543164f8740a9e9f1442c15cd95c8c213d0bdf544dbb06a6`
- After SHA-256: `00f725c0caf169c61e13ad92b7423aac84e9ec47f6a097e5162c4a265658f9bd`

## 42. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16ElectricalRedTests.cs`
- Summary: bytes=6070
- Before SHA-256: `a68348b012f2a69a269a36b4a6478441e8c80e2b97e3a2ed428774624594bdd5`
- After SHA-256: `16e638db542ceae173f5ddc8a55ccfc078644da8c1b022168aa43fe7510ad613`

## 43. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs`
- Summary: bytes=18104
- Before SHA-256: `5558d6b640cfd58603cd78331cdbd8fc62db4edc542fea0fc1160910cc1499de`
- After SHA-256: `76602d87a2d3c4f7924ef3991b83aac1355c6e01420fe7860d87af9569da2847`

## 44. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16ElectromagneticNominalGreenTests.cs`
- Summary: bytes=7249
- After SHA-256: `0d7da22182839de1fb51f5bc3ce6596d16c5c1f7e1e34d38c60a6b6cb902b8a5`

## 45. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16ElectromagneticRelationsGreenTests.cs`
- Summary: bytes=18384
- After SHA-256: `bc36cadc52980163f71363231c95e94bc7c8d0ea03530d7ce9b42201af4e7c44`

## 46. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-electromagnetic-relations-green-rs706.md`
- Summary: bytes=4570
- After SHA-256: `ee48d612c550a69c79d3e22fca87a035e8fd530243a8844821774a53291a3035`

## 47. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18162
- Before SHA-256: `ead007b4d8c8f9e843cd7df87e22b4ef2031dacf84e3e5e732af82e4feef5f2f`
- After SHA-256: `ab16928adb5b344095d587257d6972dba4a0cb362416469ab4c60f15392de5bb`

## 48. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `4056515a3fb1080b297478d54348a2b2ee07e33b08b60ff9c1818ff55e954c53`
- After SHA-256: `4fe470a835cf423fccdb11bc2c83282fa11a8d864e938c6b981a30ebdad7724e`

## 49. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-G state=in-progress
- After SHA-256: `08418176384bd9b4eb84b2dc23bb8be29c5d2fa97c935724fe056f1cd7825bb6`

