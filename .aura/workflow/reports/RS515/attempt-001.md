# RS515 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS514/attempt-001.json` | run=RS514 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=159853 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-contiguous-access-evidence-rs514.json` | bytes=5488 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-contiguous-numerical-access-verification-rs515.md` | bytes=1688 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS514/attempt-001.json`
- Summary: run=RS514 attempt=1 lineage=exact
- After SHA-256: `fb8d44f350cd26dbcc73ca8bc3f48048378a05f60d99f5358f0af53f1c479f7f`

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
- Summary: bytes=159853
- Before SHA-256: `00e74d8fe0fe75813d1c22ece6575a5aa741222af2bee000f9bebbebe34f1ce3`
- After SHA-256: `c86f77b8d7b7fa8e524d0371986a41f6213df67264a88665a66a8f9d6d36b83c`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-contiguous-access-evidence-rs514.json`
- Summary: bytes=5488
- After SHA-256: `ba2ee275bac9b3a9fa2d457df85127daedb8509e64c9e745034ef8748ddb7782`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-contiguous-numerical-access-verification-rs515.md`
- Summary: bytes=1688
- After SHA-256: `7373765b0f90b8cd4ce2922cd67a51701faf56314812000f8fbd93c240c46606`

