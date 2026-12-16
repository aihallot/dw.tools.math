# RS946 Attempt 001 Payload Operations

- Operations: 17
- Changed: 4
- No change: 0
- Verified: 13
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS945/attempt-001.json` | run=RS945 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS945/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS945/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17DistributionReplayVerifyTests.cs` | bytes=3355 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-distribution-replay-verify-rs946.md` | bytes=452 |
| 7 | `files.replace-from-staged` | Changed | `README.md` | bytes=52756 |
| 8 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-R state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-G state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-V state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS945/attempt-001.json`
- Summary: run=RS945 attempt=1 lineage=exact
- After SHA-256: `3a40f4a4206d6e93695aa31542f3e3ad417e7bcdaec4c5077dcc9e4b14c1ab7f`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS945/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS945/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17DistributionReplayVerifyTests.cs`
- Summary: bytes=3355
- After SHA-256: `50f0225a25a4ff231f1ac68b3bb2ddac6ea9316f00b307c1fec31cdc481edb81`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-distribution-replay-verify-rs946.md`
- Summary: bytes=452
- After SHA-256: `f26244cc6dbb0b462fc7c05aeaa72b061bfbabda432f200f619f9aa3e82be225`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=52756
- Before SHA-256: `1c4bc98e0a89e2180bec3183d1a3bacbf6b3f8883526d92f7cdf673b33645f0d`
- After SHA-256: `c2202f933ffff6821cf07a6e6c2b40b090719f4a246804c67eff5e66f3ecafc3`

## 8. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `034d565c7a53574e9dc297d46fc387c4afedd11c143cddb25fbf6f9b5af4a3c4`
- After SHA-256: `a8c48e7083f400e1433070ed061865e71fa7910dd842f446d98304cbfcbb982d`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-R state=done
- After SHA-256: `a23d48e531fc508bc0bb28d622ecfd2d5136cf32b832e0f7fbe38d543f5aff78`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-G state=done
- After SHA-256: `a23d48e531fc508bc0bb28d622ecfd2d5136cf32b832e0f7fbe38d543f5aff78`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-V state=in-progress
- After SHA-256: `a23d48e531fc508bc0bb28d622ecfd2d5136cf32b832e0f7fbe38d543f5aff78`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `a23d48e531fc508bc0bb28d622ecfd2d5136cf32b832e0f7fbe38d543f5aff78`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `a23d48e531fc508bc0bb28d622ecfd2d5136cf32b832e0f7fbe38d543f5aff78`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `a23d48e531fc508bc0bb28d622ecfd2d5136cf32b832e0f7fbe38d543f5aff78`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `a23d48e531fc508bc0bb28d622ecfd2d5136cf32b832e0f7fbe38d543f5aff78`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `a23d48e531fc508bc0bb28d622ecfd2d5136cf32b832e0f7fbe38d543f5aff78`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `a23d48e531fc508bc0bb28d622ecfd2d5136cf32b832e0f7fbe38d543f5aff78`

