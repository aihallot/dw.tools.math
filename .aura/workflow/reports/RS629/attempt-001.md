# RS629 Attempt 001 Payload Operations

- Operations: 12
- Changed: 4
- No change: 0
- Verified: 8
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS628/attempt-001.json` | run=RS628 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-G state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-V state=in-progress |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C04 state=not-ready |
| 9 | `files.replace-from-staged` | Changed | `tests/consumers/m13-source-backed-registry/Program.cs` | bytes=22235 |
| 10 | `files.replace-from-staged` | Changed | `tests/consumers/m13-source-backed-registry/DescriptiveProposalChecks.cs` | bytes=18946 |
| 11 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/m13-descriptive-statistics-proposals-rs629.json` | bytes=10720 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-descriptive-statistics-proposals-rs629.md` | bytes=3227 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS628/attempt-001.json`
- Summary: run=RS628 attempt=1 lineage=exact
- After SHA-256: `84321ff5a99f4ff2fbeddea2e97eff3f69a886a013d2d54c0c5161d31b6d4709`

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
- Summary: bytes=22235
- Before SHA-256: `7ce1d6cd1d5182c612a06fc9dfe54494cbdb0fd2ffb721371fe58101320dd4dd`
- After SHA-256: `0484661ac16e8907896ccf95c7e5e8abe9c2978d502d36e8057a12081f120347`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/consumers/m13-source-backed-registry/DescriptiveProposalChecks.cs`
- Summary: bytes=18946
- After SHA-256: `bb64c0c3958c2491663cbbb2115bdc16a443f633033c911fa6a51ce62fa4c2e6`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/m13-descriptive-statistics-proposals-rs629.json`
- Summary: bytes=10720
- After SHA-256: `c52b2222ce7d33b13227b708b9e51780d8df25bb4af5ced71f2bcd8be6241f3f`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-descriptive-statistics-proposals-rs629.md`
- Summary: bytes=3227
- After SHA-256: `3474b814e299e72a894cc81b17c0028b4a68f4fd3fdac972e23e268bbbccfb36`

