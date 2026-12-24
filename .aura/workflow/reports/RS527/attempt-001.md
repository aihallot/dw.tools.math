# RS527 Attempt 001 Payload Operations

- Operations: 6
- Changed: 2
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS526/attempt-001.json` | run=RS526 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-V state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12QuantitiesCompatibility.cs` | bytes=96939 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-kernel-api-discovery-verification-rs527.md` | bytes=2188 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS526/attempt-001.json`
- Summary: run=RS526 attempt=1 lineage=exact
- After SHA-256: `f221b14837d278bdf9d994363b9188095022150b7060a173826fe41a733d88b9`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02-T1-V state=in-progress
- After SHA-256: `e3d0ea5ab2e73e5eeb8897acb1c239e527c30e12b0c3815072457cdc702df12e`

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
- Path: `docs/engineering/ProbeM12QuantitiesCompatibility.cs`
- Summary: bytes=96939
- Before SHA-256: `5ffc4d3e2734e8856eb6bdd07f22000d77c16e47f06ff7bc8583526005b01e56`
- After SHA-256: `8bbb44027b2bcd3ed3faac0f5692daa9cc0b2708344dbcc7673ca7115a26e8df`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-kernel-api-discovery-verification-rs527.md`
- Summary: bytes=2188
- After SHA-256: `086656a244670a4dd55d361fb63b2b266b37f3574ec0e2006297f2eb31b86738`

