# RS761 Attempt 001 Payload Operations

- Operations: 43
- Changed: 15
- No change: 0
- Verified: 28
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS760/attempt-001.json` | run=RS760 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS760/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS760/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS760/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS760/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=done |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01 state=done |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1 state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1-R state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1-G state=done |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1-V state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1-R state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1-V state=not-ready |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=not-ready |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=in-progress |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02 state=in-progress |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1 state=in-progress |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1-G state=in-progress |
| 28 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 29 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/StoichiometricAmount.cs` | bytes=593 |
| 30 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/LimitingReagentResult.cs` | bytes=2062 |
| 31 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/StoichiometryArithmeticContext.cs` | bytes=5003 |
| 32 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/StoichiometricConservationResult.cs` | bytes=1585 |
| 33 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/ExactStoichiometry.cs` | bytes=17753 |
| 34 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs` | bytes=19305 |
| 35 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentElectricalApiTests.cs` | bytes=18580 |
| 36 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentThermalOpticalAcousticApiTests.cs` | bytes=19180 |
| 37 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentChemicalQuantitiesApiTests.cs` | bytes=22622 |
| 38 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16StoichiometryRedTests.cs` | bytes=7638 |
| 39 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16StoichiometryReferenceRedTests.cs` | bytes=15633 |
| 40 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16StoichiometricExtentGreenTests.cs` | bytes=19413 |
| 41 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-stoichiometry-limiting-extent-green-rs761.md` | bytes=4867 |
| 42 | `files.replace-from-staged` | Changed | `README.md` | bytes=18373 |
| 43 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS760/attempt-001.json`
- Summary: run=RS760 attempt=1 lineage=exact
- After SHA-256: `38099074d6a568ca05d8e929e139e5a95b572b57187162f003a8972e92d9acd8`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS760/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS760/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS760/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS760/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01 state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1 state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1-R state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1-G state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1-V state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1-R state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01 state=blocked
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1-V state=not-ready
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=not-ready
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=in-progress
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02 state=in-progress
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1 state=in-progress
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1-G state=in-progress
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 28. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 29. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/StoichiometricAmount.cs`
- Summary: bytes=593
- After SHA-256: `7d9c882c6e18755da8c3403a994baa6f828b01eb6748817698b29d94de259f74`

## 30. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/LimitingReagentResult.cs`
- Summary: bytes=2062
- After SHA-256: `837fe3098b0667c8012d42c38990dbbe15dae17cb5592cb432e648382e736e29`

## 31. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/StoichiometryArithmeticContext.cs`
- Summary: bytes=5003
- Before SHA-256: `be60e78152828c6ee205b9a73756216b6974762c74d9fc6bfb1196d9a2417084`
- After SHA-256: `908c617565f66c2da02cd2c8078b4638a6d96c01112738e600b188e512306588`

## 32. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/StoichiometricConservationResult.cs`
- Summary: bytes=1585
- Before SHA-256: `54b95646b66064b59a762cb6c3e4903b841374a0abb4121f97178496ff83af7a`
- After SHA-256: `ddef7fe782ad5d57a2361375ee4a0194f7e58addf3fba747d354444c2a3db0f4`

## 33. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/ExactStoichiometry.cs`
- Summary: bytes=17753
- Before SHA-256: `7c05c42ebb4d3c38c0a39529580676e8af9463d49b3a5e59b55f55ec0d242ef0`
- After SHA-256: `a9384eb24677403c0029b542fe6c8ecd004a297808d68d59728c17b6a11450ac`

## 34. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs`
- Summary: bytes=19305
- Before SHA-256: `57601c8eecf14ca5beb8d8d056c67d229d5f7a7f42203ee9d7d6941fe10b64a5`
- After SHA-256: `0335fc49024ce02fd231ee57fb9d60516c234cb427e685f3b6646472b1c67c61`

## 35. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentElectricalApiTests.cs`
- Summary: bytes=18580
- Before SHA-256: `330d2463de6ffd70cb0007c086f0dc79e380d6cc39d989b7279d385ef8b6f0df`
- After SHA-256: `3627af7b9e8045da5746954d0fd91fdd5351c96cc9c47f076bcde8b596b31e6f`

## 36. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentThermalOpticalAcousticApiTests.cs`
- Summary: bytes=19180
- Before SHA-256: `9b08f0f6a61ff3d6a56190a5891df5162958d14eb0f41ed2dbea0cfb895a3daf`
- After SHA-256: `5abae5ee7a09f4f51527c3919b1c7d3d0ff1954342b25102bd9cbc1d380e4698`

## 37. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentChemicalQuantitiesApiTests.cs`
- Summary: bytes=22622
- Before SHA-256: `5912929deef91cacb43982f0d3a4621bf7b035d01f969d5652fac6e6584c33ca`
- After SHA-256: `ec7899df9172afd107410906d74824c2b8b9e02ac6ad2f867657bd756acc261d`

## 38. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16StoichiometryRedTests.cs`
- Summary: bytes=7638
- Before SHA-256: `56961abfd8c4f29c0308b3f788ecb876033163c5956ece8e3c5c29096dab4331`
- After SHA-256: `c1e000507b9f343f99e8fee4d8a46f09efe3f803b29a197e4f880f44d725ce6f`

## 39. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16StoichiometryReferenceRedTests.cs`
- Summary: bytes=15633
- Before SHA-256: `a52e4d5602d18b90345fd29b1d0ad2c0f5298297949f0532eab07def87b853e3`
- After SHA-256: `cefebd6607285858a2e74ad036e52b66c872c5598c18664b97c00336bfcdcece`

## 40. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16StoichiometricExtentGreenTests.cs`
- Summary: bytes=19413
- After SHA-256: `85b84bd76bb224af25845fe821bad9f643008a3218a47df3c1dcaebe05aa5461`

## 41. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-stoichiometry-limiting-extent-green-rs761.md`
- Summary: bytes=4867
- After SHA-256: `cee56ff75d3ec0208004d57723682671317ad7f6409b3e96e71a375d913739d9`

## 42. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18373
- Before SHA-256: `7a5167a0e616da2b186a9e0491f9709d64b5ed3bb36afd9ebb344012bda84b43`
- After SHA-256: `58047864f991262aa73f7c1b13047aa6c29dd18662b9e6825978270357ff591c`

## 43. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `4ae3bf18b3946783dfaebbf755140fc7295ff5fe253bd1a8f05c9f93d4c207bd`
- After SHA-256: `7851e53c2da7ca84742a826b8c4232c91cc7c9bbd16b18eda6165fad53f00981`

