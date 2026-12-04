# RS626 Attempt 001 Payload Operations

- Operations: 11
- Changed: 3
- No change: 0
- Verified: 8
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS625/attempt-001.json` | run=RS625 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-G state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-V state=in-progress |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C04 state=not-ready |
| 9 | `files.replace-from-staged` | Changed | `tests/consumers/m13-source-backed-registry/m13-source-backed-registry.csproj` | bytes=487 |
| 10 | `files.replace-from-staged` | Changed | `tests/consumers/m13-source-backed-registry/Program.cs` | bytes=22075 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-source-backed-numerics-descriptors-rs626.md` | bytes=3474 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS625/attempt-001.json`
- Summary: run=RS625 attempt=1 lineage=exact
- After SHA-256: `cf2b9ce29bac7593cd4784f1de96876872de6c512292101ff74073a47aacf36e`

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
- Path: `tests/consumers/m13-source-backed-registry/m13-source-backed-registry.csproj`
- Summary: bytes=487
- After SHA-256: `a11267607275c2e28297c8a98081a0e0b38933e9b4e99acadb4478f50accadfe`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/consumers/m13-source-backed-registry/Program.cs`
- Summary: bytes=22075
- After SHA-256: `7ce1d6cd1d5182c612a06fc9dfe54494cbdb0fd2ffb721371fe58101320dd4dd`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-source-backed-numerics-descriptors-rs626.md`
- Summary: bytes=3474
- After SHA-256: `b8688b7012e5be0392374f8ede58adf37685f7db0010409d41d70a4ab5438578`

