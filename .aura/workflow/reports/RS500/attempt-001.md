# RS500 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS499/attempt-001.json` | run=RS499 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-R state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=78160 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-numerical-kernels-evidence-rs499.json` | bytes=4430 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-numerical-kernels-baseline-verification-rs500.md` | bytes=1945 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS499/attempt-001.json`
- Summary: run=RS499 attempt=1 lineage=exact
- After SHA-256: `88a0d97cd81d5a5ceadf479ef3386b7504c3663effa57547b06d4cd6b9b321e2`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02-T1-R state=in-progress
- After SHA-256: `4f41ccaeb8f84b2ea48c78eb05daf55ee9aa0b0a5b17f0b3c99144869d19cb0d`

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
- Summary: bytes=78160
- Before SHA-256: `9c18c4a02a686e5325355c0383f1d9c3b9e03f0c0d9faff6ca6f9bc33adff242`
- After SHA-256: `2a80b31c69ff129452d974d6bbd188c5a84abece58346bdadafd71abfb837fe5`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-numerical-kernels-evidence-rs499.json`
- Summary: bytes=4430
- After SHA-256: `f201659b64e3a35a4d343c858d3e1af1fc2eec5fba0c46f10f00372bca23eb8d`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-numerical-kernels-baseline-verification-rs500.md`
- Summary: bytes=1945
- After SHA-256: `a77b98f74fb439593c3944b03b98559c2f2b8c5a92de2a43da2085bbc554a0c5`

