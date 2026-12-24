# M13 C03 RED — independent legacy descriptor observation (RS611)

## Scope and evidence boundary

RS610 activated C03 RED on attempt 001, first-pass success, at `f6b11acf5dd83438b3580356d3c766fceedab5c7`. This run observes the existing frozen Math M8 manifest generator against independently authored descriptor fixtures. It does not implement a normalized registry, change the protocol, modify the Math catalogue or admit a capability. RED remains in progress.

The fixture corpus and its expected registry dispositions are independent of the legacy generator. They describe the future minimum contract; they are not claims of a working new registry. The original generator is copied byte-for-byte to one isolated ignored build workspace and run against cloned candidate/binding inputs, never against modified tracked authorities. Every case must produce its precise expected refusal or accepted output. Compiler/runtime/transport errors are not expected refusals. The genuine tracked manifest is never regenerated.

## Expected matrix (to be measured locally)

| Cases | Legacy expectation | C03 interpretation |
| --- | --- | --- |
| Baseline | Accept and reproduce the four frozen historical rows | Retain historical-only; no new admission |
| Duplicate binding ID, duplicate candidate ID, binding member drift, fingerprint tamper | Refuse | Reuse qualified identity controls; do not infer technical binding from text alone |
| Missing limits, documented exposure, premature BrokerReady, unknown selected ID | Refuse | Preserve explicit selection and refusal boundaries |
| Contradictory parameter type, empty numeric model, empty limits, dangling evidence | Legacy accepts and projects contradictory or empty values | Expected future refusal; the frozen generator is not the normalized semantic gate |
| Deferred ID conflict, excluded member conflict, permission claim | Legacy accepts and ignores conflicting metadata | Expected future explicit refusal or conflict disposition; the generated authorization remains runtime-only |
| New unit/domain fields, dangling resource | Legacy accepts without projecting these fields | Unresolved typed semantics / expected refusal of invalid resources |

The expected count is 18: one unchanged baseline, eight legacy refusals and nine accepted gap witnesses. The actual observation is the focused validation receipt; no result is asserted by this decision. The contradictory parameter case keeps the exact historical binding fingerprint, making the distinction between canonical CLR signature and candidate-projected type observable. The permission case demonstrates ignored input, not a permission escalation.

## Reuse and subsidiarity

- Keep the frozen `ValidatePortableProtocol.cs` and 13 historical envelope cases unchanged. They cover envelope shape, duplicate identifiers, missing limits and authorization, not all semantic completeness or resource integrity.
- Retain the neutral owner's `DiscoveryCandidateInspector` and historical RS133 evidence: ambiguity and unsupported CLR shapes are neutral/technical concerns; the four historical Math shapes were refused by the published neutral profile. No new package, source migration, automatic discovery or invocation is attempted here.
- Math owns explicit selection, numerical meaning, typed facts, evidence and resource consistency; host authorization remains external. Existing catalogue helpers and deferred operations must not become capabilities by inference.
- Next RED work should use the measured cases to define the minimum Math-owned normalized descriptor contract, including exact-signature ambiguity and explicit documented-only/excluded/pending dispositions, before any GREEN implementation. The fixture corpus is not a substitute for subsequent independent tests of the selected implementation.

## Local commands

`dotnet run --file docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs -- --check`

`dotnet run --file docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs -- --observe`

The first command checks immutable baseline and fixture integrity. The second runs the existing generator and captures case inputs, outputs and diagnostics below ignored build artifacts. Existing frozen authority verification remains mandatory. No source production changes, publication, sibling writes, schema generation, or runtime admission.
