# RS541 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS540/attempt-001.json` | run=RS540 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12UnionComparison.cs` | bytes=5995 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M12UnionComparisonCorpus.cs` | bytes=6210 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-union-scalar-comparison-rs541.md` | bytes=1498 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS540/attempt-001.json`
- Summary: run=RS540 attempt=1 lineage=exact
- After SHA-256: `be6d0307f3a07fe9145b7cf55f6a2c14f1a365ce5493ac99e8d6b7fd492c55c8`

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
- Path: `docs/engineering/ProbeM12UnionComparison.cs`
- Summary: bytes=5995
- After SHA-256: `fd468aaceb0a92eccc59f03439326412c1267c557beedc30ff78ddeaaebef678`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M12UnionComparisonCorpus.cs`
- Summary: bytes=6210
- After SHA-256: `fac4dcbf206a8a8ac1874ec8510a72075322122c1b580c5d0501cf434eb2aa54`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-union-scalar-comparison-rs541.md`
- Summary: bytes=1498
- After SHA-256: `41d894c23270ca1fe1cbcba9f546147a0622964edc278a1174407c9c8dd7e5c8`

