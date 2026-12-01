# RS553 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS552/attempt-001.json` | run=RS552 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=379103 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-integrated-generated-json-evidence-rs552.json` | bytes=851 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-integrated-generated-json-verification-rs553.md` | bytes=784 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS552/attempt-001.json`
- Summary: run=RS552 attempt=1 lineage=exact
- After SHA-256: `4f1c1d9708ac2342c45c0d26508d6263235fced0b4ea350915f401060f443397`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-G state=in-progress
- After SHA-256: `0b6c73e93350b149d6fb294eb3b09dea357a630c801abfe095a4ad8c71eeeb6f`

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
- Summary: bytes=379103
- Before SHA-256: `dff7a56f92e3953c9dbcde42c41c7ea0811c763d465a5ae97e30bb4ea8d00aba`
- After SHA-256: `e924d50bb265a47101c0b2a884032af1fdba2b9c0335bdf8ff49a51aa6dc7c6d`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-integrated-generated-json-evidence-rs552.json`
- Summary: bytes=851
- After SHA-256: `457c0010447e7317b1e6359532203272e9092dc56011757222c9062495e64a2c`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-integrated-generated-json-verification-rs553.md`
- Summary: bytes=784
- After SHA-256: `db9cb712a241a2ad23d8d24421cea1e9c1df1971a9da066d5b985adf6fe22728`

