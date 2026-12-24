# M14 C04 — Exact candidate reacquisition and isolated replay recovery (RS843)

RS842 delivered at `9b858760cb99361a141d8783685790f271a3b6d7`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS842/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS842/preparation-proof.json) attest V01–V07, the synthetic A/B contrast, exact unavailable identity refusal, wrong mapping and tamper controls in the locked candidate probe on Windows X64. Four structural rehearsals passed; no mutation-boundary violations. RED remains active.

## Recovery boundary

Use the already delivered `AcquireM14NodaTimeCandidate.cs` and `ObserveM14NodaTimeZoneVersionReplay.cs` unchanged. Stage a fresh repository-owned C# recovery wrapper, with copied inputs and unchanged source fingerprints in an ignored, uniquely named workspace. Start with no retained candidate and no file-app package cache in that workspace. Use only the historical RS789 exact nuget.org flat-container endpoint and signature verification. The wrapper must independently compare the recovered 810390 bytes and SHA-256 `19a0721939061e86911c01efb044a148d5ad40558fe46fe5fd02bf5baf81d243` before invoking any candidate code. An unavailable source, signature failure or different bytes is refusal, not permission to select another version or overwrite historical custody. Any rejected acquisition remains isolated from admitted custody.

Replay the unchanged RS842 package-only runner from the new root. Require locked audited restore, exact DLL/lock/content identity, exact NZD/mapping identities and the seven existing replay rows plus controls. The runner constructs a new isolated local feed and package cache. Preserve the presence/absence and exact identity of the original RS789 archive and all copied source inputs. No historical probe or evidence is rewritten.

This is a same-host simulated replacement-workspace recovery using a public exact source, not a backup, real host-loss recovery, availability guarantee, new provider admission or independent Math product consumer. Retain the actual workspace and verification output; do not copy any package into a shared feed or tracked tree. No additional product oracle identities are claimed.

## Next real platform boundary

The existing M8 WSL probe (`docs/discovery/qualification/ProbeM8WslNet11PortableDiscoverySkill.cs`) and M10 RS422 Linux consumer decision establish a repository-owned Windows-to-WSL route, not a current M14 Linux result. Next qualify the actual default WSL Linux distribution with the current stable SDK 11.0.1xx contract, observed SDK/runtime/architecture, exact recovered archive, isolated locked audit and independent candidate witness comparison. Use positional argument mapping and actual Linux execution; no SDK installation or host configuration mutation. If that execution authority is absent, record the precise missing prerequisite rather than fabricate portability. The later product package/compiled gates remain separate.

Roadmap 0.1.510. No native lifecycle transition, source dependency, registry or publication admission.
