# M13 C03 — RED activation and initial semantic authority map (RS610)

## Durable C02 reconciliation

RS609 was delivered at `3a255de5d1ff0ddf019d02fc36ff2e526c54525c`: attempt 001 succeeded with executor 0.1.82 and zero boundary violations after one pre-attempt refusal (no allocated attempt failed). Its ten structural checks establish closure of C02 VERIFY, task and phase and readiness of C03, task and RED. The earlier preparation error confused structural evidence with the full declared roster; the correction retained both exact focused RS608 results. RS610 reconciles the delivered transitions, not a new qualification.

The accepted C02 route remains bounded: 13 assemblies, 26 observations, 20,405 ledger rows per visibility policy, 2,332 explicit gap/no-source witnesses across 18 groups, five semantic restrictions. Four historical binding IDs and fingerprints are retained; `IsComplete=false`, `semanticUseAuthorized=false`, `runtimeAdmission=false`, zero BrokerReady. C04 remains not-ready.

## Initial source map (read-only, pinned to RS609)

- `.agents/skills/dw-tools-math/references/manifest.json` — Git blob `c4a1b2b55a7f67c644efd314ff76c1ab24a8d717`
- `docs/discovery/agent-surface-candidates.json` — Git blob `e6f1a0744b50db96c49a4d0bb5ebf588acd2ba93`
- `docs/discovery/interop/decision-1.0.0-draft.1/conformance.json` — Git blob `4623cc9fd34208b4ef78779ef20f306ee6e5f2a3`
- `docs/discovery/interop/decision-1.0.0-draft.1/manifest.schema.json` — Git blob `1a64ff5bf3d11862b6f575b9aeeef0e3a905cc14`
- `docs/discovery/qualification/GenerateM8DiscoveryManifest.cs` — Git blob `1097b04529c4d0412114e15fbeeb767a6d997a34`
- `docs/discovery/qualification/m13-discovery-authority-observation-rs586.json` — Git blob `01e6cec62814d7e0e7f1e526de7ac6294544db58`
- `docs/discovery/qualification/m8-discovery-manifest.json` — Git blob `065d492925b67b327b28f9a8dc22620351b46bfb`
- `docs/discovery/qualification/m8-selected-clr-bindings.json` — Git blob `37d3010858063d3b236f46ca48f5ec84dbe203f7`
- `docs/engineering/m13-metadata-green-qualified-rs607.json` — Git blob `5b75623c04ae1b4b1809e691b004dce6b8b08ef7`
- `src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs` — Git blob `23a7b4ea85f3b234bee92b51d854515e9be2dd89`
- `src/projects/dw.tools.math.composition/OperationContracts.cs` — Git blob `ff79b5192be00e554131d4ff440fc08789c98dd1`

| Obligation | Existing authority and initial disposition |
| --- | --- |
| Explicit selection and identity | MathCapabilityCatalog lists only the descriptive matrix.inspect entry. MathOperationCapability and MathResultProvenance carry operation ID; the M8 candidate seed separately selects four historical AgentCallable IDs with exact bindings. Catalogue helpers are not executable capabilities. Do not equate matrix.inspect with an admitted M8 ID. |
| Types, domains, units, numerical semantics | OperationContracts.cs describes scalar/matrix shape, exact/approximate precision, maximum matrix elements (4096) and explicit result status/provenance. The candidate seed records typed CLR parameter/result names, numerical oracles, limits and precision. No uniform normalized unit/domain descriptor across the selected surface is established. |
| Assumptions, effects, budget, cancellation, refusals | The frozen manifest has semantics and execution sections (including assumptions, limits, effects, budget, cancellation, provider and failure policy). The existing generator projects historical records and checks runtime-only authorization. Existing textual values and typed computation outcomes are evidence, not a new normalized semantic contract. |
| Version, evidence and resources | The historical manifest carries contract/package versions, binding fingerprints, provenance, evidence and example references. The retained neutral owner evidence and frozen schema/conformance define the existing cross-owner boundary. Resource-link completeness and current semantic correspondence remain to be independently tested. |
| Dispositions | The candidate seed separately records not-selected helpers and deferred operations. Preserve documented-only, excluded and pending cases; do not infer new admission from public metadata, names, attributes or historical declarations. |
| Ownership | Math owns mathematical facts and explicit selection. The shared Discovery owner owns the neutral protocol; the host owns availability, authorization and execution. Preserve the frozen protocol and the retained source-only upstream disposition. C04 owns independent typed schema/binding. |

## Next RED work

Inspect the pinned descriptor and protocol contracts in detail, map each required fact to its existing owner, and establish independent positive/negative fixtures for duplicate/conflicting IDs, overload ambiguity, missing semantics, missing/dangling evidence or resources, documented-only/excluded/pending dispositions and permission escalation. Qualify or expose gaps before implementing attributes or a registry. Use the C02 ledger only as declaration evidence. Do not introduce a competing generic framework, change historical IDs/fingerprints, regenerate manifests, publish packages, mutate siblings or admit runtime invocation.

This is RED activation and an initial source map, not RED closure, a qualified registry or a claim that every semantic field is absent. Local structural validation pins the baseline and checks the existing frozen Discovery authority.
