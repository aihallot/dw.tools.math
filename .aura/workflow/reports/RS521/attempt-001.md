# RS521 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS520/attempt-001.json` | run=RS520 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=209832 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-integrated-output-allocation-evidence-rs520.json` | bytes=2004 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-numerical-output-allocation-integration-verification-rs521.md` | bytes=1427 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS520/attempt-001.json`
- Summary: run=RS520 attempt=1 lineage=exact
- After SHA-256: `e0ec09e810d99052380ec979e32cad6338b476366ffcf2209bbd82736e47231e`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02-T1-G state=in-progress
- After SHA-256: `14ae52fefc8e5b088ba6b023dadac0c5525cc27784eb50736ef00e47c324691c`

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/VerifyM12RetainedBenchmark.cs`
- Summary: bytes=209832
- Before SHA-256: `3d838865605bd429a0ee45263458cd92fd9c6d9c413fc15de151b63665dbbc9c`
- After SHA-256: `8f260db1a19458d654af13aee52b5c43a3a8b4855695b3721e63c5ad4df5f499`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-integrated-output-allocation-evidence-rs520.json`
- Summary: bytes=2004
- After SHA-256: `2d1b49261ee98f58d12d1f0e3b8e4e8c1f38c9b621a4ebb7babb51ab7431534c`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-numerical-output-allocation-integration-verification-rs521.md`
- Summary: bytes=1427
- After SHA-256: `7a541edbfb88c0f322626a5c1bbd9151265bcb802ebbb8fecb0265d213d4c102`

