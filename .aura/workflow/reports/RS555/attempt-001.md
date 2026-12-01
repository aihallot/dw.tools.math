# RS555 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS554/attempt-001.json` | run=RS554 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=386511 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-integrated-generated-json-measurement-evidence-rs554.json` | bytes=778 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-integrated-generated-json-measurement-verification-rs555.md` | bytes=833 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS554/attempt-001.json`
- Summary: run=RS554 attempt=1 lineage=exact
- After SHA-256: `b6ed3849ded1ed33d97b959018f5cb4ae8ef57337ba0014373355dfcb432dbce`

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
- Summary: bytes=386511
- Before SHA-256: `e924d50bb265a47101c0b2a884032af1fdba2b9c0335bdf8ff49a51aa6dc7c6d`
- After SHA-256: `217300d63e38e50e74fe8bfbc04fc79138cadd1bd89403f64f2db5e5b04c7bf6`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-integrated-generated-json-measurement-evidence-rs554.json`
- Summary: bytes=778
- After SHA-256: `328894ebbab47b23212f1c491374a955d31b462d30874c12f1b889e0729657c1`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-integrated-generated-json-measurement-verification-rs555.md`
- Summary: bytes=833
- After SHA-256: `17883079921a9962273c97f9b45fcee522d52320cf52ea74caca91eaa36dd9e9`

