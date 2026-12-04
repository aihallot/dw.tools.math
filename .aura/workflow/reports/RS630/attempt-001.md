# RS630 Attempt 001 Payload Operations

- Operations: 10
- Changed: 2
- No change: 0
- Verified: 8
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS629/attempt-001.json` | run=RS629 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-G state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-V state=in-progress |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C04 state=not-ready |
| 9 | `files.replace-from-staged` | Changed | `tests/consumers/m13-source-backed-registry/Program.cs` | bytes=34110 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-combined-proposal-boundary-rs630.md` | bytes=2600 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS629/attempt-001.json`
- Summary: run=RS629 attempt=1 lineage=exact
- After SHA-256: `2f7de54535b6bf3d2409cb95f2bdb711a18b39a714b32e4926fbe25b99018c4f`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02 state=done
- After SHA-256: `d4e7d64d0d0af1b4d2c610664f506c2f65e850dc21ff54cdea282b7eac95cb45`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=in-progress
- After SHA-256: `d4e7d64d0d0af1b4d2c610664f506c2f65e850dc21ff54cdea282b7eac95cb45`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1 state=in-progress
- After SHA-256: `d4e7d64d0d0af1b4d2c610664f506c2f65e850dc21ff54cdea282b7eac95cb45`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-R state=done
- After SHA-256: `d4e7d64d0d0af1b4d2c610664f506c2f65e850dc21ff54cdea282b7eac95cb45`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-G state=done
- After SHA-256: `d4e7d64d0d0af1b4d2c610664f506c2f65e850dc21ff54cdea282b7eac95cb45`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-V state=in-progress
- After SHA-256: `d4e7d64d0d0af1b4d2c610664f506c2f65e850dc21ff54cdea282b7eac95cb45`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C04 state=not-ready
- After SHA-256: `d4e7d64d0d0af1b4d2c610664f506c2f65e850dc21ff54cdea282b7eac95cb45`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/consumers/m13-source-backed-registry/Program.cs`
- Summary: bytes=34110
- Before SHA-256: `0484661ac16e8907896ccf95c7e5e8abe9c2978d502d36e8057a12081f120347`
- After SHA-256: `5e76c0f290ec2d9e9d4d57ceeacd11a6872ad7cbc39bcbe87b38c79c6d22d8fa`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-combined-proposal-boundary-rs630.md`
- Summary: bytes=2600
- After SHA-256: `a9bed2b628c04002e62da8bf7da3320c57d045fe6c10b8e3dd576ea846c91f58`

