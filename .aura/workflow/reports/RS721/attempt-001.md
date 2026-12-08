# RS721 Attempt 001 Payload Operations

- Operations: 33
- Changed: 5
- No change: 0
- Verified: 28
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS720/attempt-001.json` | run=RS720 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS720/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS720/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS720/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS720/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01 state=blocked |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C02 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03 state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1 state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-R state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-G state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-V state=done |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04 state=in-progress |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1 state=in-progress |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-R state=in-progress |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-G state=not-ready |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-V state=not-ready |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=not-ready |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 28 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 29 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16ThermalOpticalAcousticReferenceRedTests.cs` | bytes=15887 |
| 30 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json` | bytes=33143 |
| 31 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-thermal-optical-acoustic-reference-red-rs721.md` | bytes=5334 |
| 32 | `files.replace-from-staged` | Changed | `README.md` | bytes=18383 |
| 33 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS720/attempt-001.json`
- Summary: run=RS720 attempt=1 lineage=exact
- After SHA-256: `fb48dbc39ea2684ef826ed3c436d5ec0a16028a19af763bf2945adf5b82f0601`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS720/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS720/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS720/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS720/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01 state=blocked
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=in-progress
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01 state=done
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C02 state=done
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03 state=done
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1 state=done
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-R state=done
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-G state=done
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-V state=done
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04 state=in-progress
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1 state=in-progress
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-R state=in-progress
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-G state=not-ready
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-V state=not-ready
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=not-ready
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `0433a879bffe7e1f7dd4b6c3a2b76fd1ad62f61e6165c628eb9a97014f6eeccd`

## 28. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 29. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16ThermalOpticalAcousticReferenceRedTests.cs`
- Summary: bytes=15887
- After SHA-256: `da01b88068e59df06b4a3055c6d3f221805ddf62af365769005f7db509e99214`

## 30. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json`
- Summary: bytes=33143
- After SHA-256: `b30ea60b64f1acda7d5e10fef4e7eb19d5d9ce43249f9e20313d6d624b8cbc4e`

## 31. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-thermal-optical-acoustic-reference-red-rs721.md`
- Summary: bytes=5334
- After SHA-256: `ca22a718981228cad409ab3586a545c9d1635392208d084ef68538104717492b`

## 32. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18383
- Before SHA-256: `c465dfa5ba3322133da1d9c3af9e09d9d5d893e57f1e2de19cb333ce67262a01`
- After SHA-256: `5e188181883da3830049cccd640936c26d5a910ccd4410cf39592be169f1173f`

## 33. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `01821a1ed42961f0e1be9fdd1b06e105ecab26475faf04394cc2608069d182b8`
- After SHA-256: `d825aad486cdf551fef94c5600cd520e7ea926b4dfcb687d976313faefe57b13`

