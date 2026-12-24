# RS526 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS525/attempt-001.json` | run=RS525 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-V state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=250353 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-integrated-kernels-evidence-rs525.json` | bytes=1514 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-integrated-kernels-retained-verification-rs526.md` | bytes=1396 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS525/attempt-001.json`
- Summary: run=RS525 attempt=1 lineage=exact
- After SHA-256: `53ec2e724c8a5981e4e01e2156e5fe74afbc115376459fb15143c75d3fe978f4`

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
- Path: `docs/engineering/VerifyM12RetainedBenchmark.cs`
- Summary: bytes=250353
- Before SHA-256: `e16ffb7142c78f62fff70841e35c2e7d5ace9d52acf8fb24b5b4fea545659e34`
- After SHA-256: `0f2646b965108162f25aecb99744c59c28c2005c650dd071aa88767614704b68`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-integrated-kernels-evidence-rs525.json`
- Summary: bytes=1514
- After SHA-256: `0f6ee107fd59c9c9d22a0779d6297842707e277440a560af2d128a806d02db53`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-integrated-kernels-retained-verification-rs526.md`
- Summary: bytes=1396
- After SHA-256: `fd876c8c4215eddb91a6abb68b709683232fef072e27c0137f9dc5a64d691f06`

