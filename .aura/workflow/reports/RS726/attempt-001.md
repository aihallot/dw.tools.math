# RS726 Attempt 001 Payload Operations

- Operations: 43
- Changed: 16
- No change: 0
- Verified: 27
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS725/attempt-001.json` | run=RS725 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS725/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS725/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01 state=blocked |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01 state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C02 state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-R state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-G state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-V state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04 state=in-progress |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1 state=in-progress |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-R state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-G state=in-progress |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-V state=not-ready |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=not-ready |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 26 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 27 | `files.replace-from-staged` | Changed | `src/projects/dw.quantities/FocalLength.cs` | bytes=902 |
| 28 | `files.replace-from-staged` | Changed | `src/projects/dw.quantities/ObjectDistance.cs` | bytes=1084 |
| 29 | `files.replace-from-staged` | Changed | `src/projects/dw.quantities/ImageDistance.cs` | bytes=926 |
| 30 | `files.replace-from-staged` | Changed | `src/projects/dw.quantities/TransverseMagnification.cs` | bytes=967 |
| 31 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/ExactThinLens.cs` | bytes=3245 |
| 32 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs` | bytes=26363 |
| 33 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16MechanicsRedTests.cs` | bytes=7583 |
| 34 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16ElectricalRedTests.cs` | bytes=6131 |
| 35 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16ThermalOpticalAcousticRedTests.cs` | bytes=7330 |
| 36 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs` | bytes=18465 |
| 37 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentElectricalApiTests.cs` | bytes=18578 |
| 38 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16ThinLensNominalGreenTests.cs` | bytes=4678 |
| 39 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16ExactThinLensGreenTests.cs` | bytes=7442 |
| 40 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-exact-thin-lens-green-rs726.md` | bytes=3655 |
| 41 | `files.replace-from-staged` | Changed | `README.md` | bytes=18289 |
| 42 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-G state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS725/attempt-001.json`
- Summary: run=RS725 attempt=1 lineage=exact
- After SHA-256: `5af4bd8ca2802c5bdf71b99a5f8c231aa8274bb187562ec98f5f4a05ec4691d3`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS725/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS725/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01 state=blocked
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01 state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C02 state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03 state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1 state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-R state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-G state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-V state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04 state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1 state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-R state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-G state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-V state=not-ready
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=not-ready
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 26. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 27. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.quantities/FocalLength.cs`
- Summary: bytes=902
- After SHA-256: `ffeaca4a36ec5c3ddee95547d2a91082275a7cc2dafb036b784ccedd351bb8f7`

## 28. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.quantities/ObjectDistance.cs`
- Summary: bytes=1084
- After SHA-256: `b04a45d8dbf37d06602ff0a7cd833d76186ef6004775bbd952555a06ff7f5eb9`

## 29. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.quantities/ImageDistance.cs`
- Summary: bytes=926
- After SHA-256: `af769e9359451452ef4f49f4441622623a0dfc0d2500850283da1af3c5818af0`

## 30. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.quantities/TransverseMagnification.cs`
- Summary: bytes=967
- After SHA-256: `672d411e4d9c84f6d77b48aa5861d857d18fe75cf41c2a6a18f19ecede95f164`

## 31. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/ExactThinLens.cs`
- Summary: bytes=3245
- After SHA-256: `8ceaa7b96d3de64019e9f025809602c8c6c995dfa66a220b5d0aefe3461e077b`

## 32. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs`
- Summary: bytes=26363
- Before SHA-256: `ad2236104b672af89e00d8d8f0ddcb5c8c683b47c64d3f1b6dc41b70f618e7d1`
- After SHA-256: `1cc30cd0a63c0f1eb1a836de83e263f5e36fc30d0fb5addad3ad4ae5d2fbb4c7`

## 33. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16MechanicsRedTests.cs`
- Summary: bytes=7583
- Before SHA-256: `dd76fd1d50a4d292dcd9273d92b58a04b379a489b7c98d5bd8c5485444de65d5`
- After SHA-256: `683b5087d5bb00bef7a940c24031de60ccade65c8f49dd6317a8d557972b2b11`

## 34. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16ElectricalRedTests.cs`
- Summary: bytes=6131
- Before SHA-256: `e0ef09c7e959042e812b50d3a6350ce2abe2519005d56dfb495817e5a1d8e4c6`
- After SHA-256: `140f648e14466d8b456126661b1099c53696ce81bb1601ab7774db29685e9fcf`

## 35. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16ThermalOpticalAcousticRedTests.cs`
- Summary: bytes=7330
- Before SHA-256: `3bcb3d6676491d72a1dda73dc6318ed476eec23ce36207977b07c80f6ecbdb3c`
- After SHA-256: `859b8c6c93785a919fde9f477151f6ce99b3ae6c23e20689a4e7cb5104228b1b`

## 36. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs`
- Summary: bytes=18465
- Before SHA-256: `92eb4cfa219f3653191a1d5f504b5db1043e2a07e693f2ccfd668cef9fe3baed`
- After SHA-256: `6251deaa0ce7d4f398812313af1aec70c3c3c2b3d0c7ff8673a73ed5756161db`

## 37. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentElectricalApiTests.cs`
- Summary: bytes=18578
- Before SHA-256: `4e9c4c6ceca17fefad6af935715829cfdb1c01b89c6e3d2d6072f3a8ff9c91cf`
- After SHA-256: `94433e7092f0886b2b64a334df0ffbf1e6ed26f4631c28c883caeb2fd6d713d6`

## 38. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16ThinLensNominalGreenTests.cs`
- Summary: bytes=4678
- After SHA-256: `59723060686d90eeb0741e4af88750e80744d2324b0c93127d190f67157e39d2`

## 39. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16ExactThinLensGreenTests.cs`
- Summary: bytes=7442
- After SHA-256: `4f8519caeeaa10a4be58a82c1a18fece69fdd325da9c298d401ac49a5fc87f89`

## 40. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-exact-thin-lens-green-rs726.md`
- Summary: bytes=3655
- After SHA-256: `82a10bd791a3b281a8e54a7d9c59c1d3954e4f39d278ec5df3a02317585eea6b`

## 41. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18289
- Before SHA-256: `41a6c7e2a6ad26b6fef2c0909dc458beba24edba409d184bf11f10c81cb260aa`
- After SHA-256: `50e444918a8f6a9418d6707c66a31e1ef3465bfdbb6edf5c7abb04949b7d90b8`

## 42. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `c5456e741f8d929888181193847cea41c039c6b808eb4527ba407ee17788c6f6`
- After SHA-256: `5113c168ca0541b0bfb5e9f8f3c5c2b0eb5440e294f012e77e20159f34ac57fc`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-G state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

