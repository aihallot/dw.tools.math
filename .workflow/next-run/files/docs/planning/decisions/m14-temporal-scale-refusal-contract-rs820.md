# M14 C03 — Unsupported temporal scale refusal and provenance (RS820)

RS819 delivered at `6d60c8cbe0d65e2b6a07018146c065505bc16899`, attempt 001, first-pass success, executor 0.1.82. The report attests eleven positive core/substrate controls, four actual compiler refusals, three rebuilt binary references and unchanged sources and locks. No proposed NTP coordinate adapter is implemented yet.

## Explicit scope disposition

Preserve the 76 frozen representation oracle rows, including X01–X06. The selected architecture in m14-temporal-architecture-decision-rs794.md and the independently verified core in C02 admit exactly uniform-unix-seconds-v1. The representation contracts in RS813–RS819 neither broaden that scale nor authorize real-world time-scale conversion. Reuse TemporalInstant and OffsetCivilDateTime.ToInstant, rather than invent a second scale registry or a redundant refusal facade.

- X01 GPS: refuse conversion of a GPS time count as a uniform instant without an independently qualified adapter. A uniform civil label of 1980-01-06 can be projected using the existing explicit offset and scale, but that is not a GPS time conversion or proof of GPS epoch equivalence.
- X02 TAI: refuse TAI time coordinates. No constant or date-dependent TAI conversion table is selected.
- X03 leap-aware UTC: refuse leap-aware UTC coordinates and leap-second civil syntax. The existing uniform model has exactly 86400 coordinate seconds per day. A fixed zero offset or a Z marker in the proposed text profile does not authorize actual UTC-scale conversion.
- X04 named zones: defer to M14-W01-C04 and its independently qualified zone rules and explicit ambiguity/gap policy. A fixed offset remains distinct from a zone identity; a local civil label alone is not an instant.
- X05 ambient dependencies: no clock, local offset, culture, timezone database or current-date heuristic may infer a scale, offset or NTP era. The proposed explicit-era and strict text contracts retain this obligation. Current core signatures are observed, not proof of unimplemented adapters.
- X06 loss provenance: retain RS814 and the proposed exact-source-coordinate, target resolution, explicit rounding policy, represented coordinate and signed error contract. No unrecorded lossy result or invented source measurement resolution is admitted. Product acceptance remains pending GREEN.

Actual GPS, TAI and leap-aware UTC adapters are deferred, not silently deleted from the accepted scope. Reopening them requires independently qualified scale/epoch definitions, relevant versioned authoritative data, coverage/validity ranges, leap and discontinuity behavior, exactness and refusal contracts, and reproducible reference and consumer evidence. No external conversion authority is admitted by this run.

## Actual compiled RED observation

Use the existing rebuilt-binary consumer pattern with locked restore, audit and unchanged source and lock identity. Independently exercise scale identity and refusal on both existing public import paths; unsupported scale is ArgumentException with parameter scaleId, null is ArgumentNullException, and neither case is a coercion to the uniform scale. Case and whitespace differences are not aliases. Exercise the positive uniform coordinate separately from the rejected GPS interpretation, explicit fixed-offset projection, exact signed differences and the existing uniform-day boundary. Compiler negatives must exercise the actual required scale argument, absence of implicit BCL instant conversion and separation of fixed offsets from named zones. These are retained core contract observations, not missing-facade evidence.

GREEN must preserve these runtime and compiler controls and apply equivalent unsupported-scale and missing-authority tests to each newly selected import that accepts a scale. Independently verify the proposed exact-only adapters and the separate explicitly rounded Unix result. X04 remains a C04 handoff, X05 requires actual adapter evidence, and X06 requires the actual immutable loss result contract. Do not mark the RED subtask done or declare product representation acceptance here; a subsequent bounded RED closure must bind the full oracle dispositions and exact GREEN implementation and test paths.

Roadmap 0.1.487. No production, provider, registry, release or publication mutation.
