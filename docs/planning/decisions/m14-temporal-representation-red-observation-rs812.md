# M14 C03 — Representation source observation and frozen RED oracles (RS812)

RS811 delivered at `5ead590b5c2b5eecbddbbb1e96c6ca93a1c0b66f`, attempt 001, first-pass success, executor 0.1.82. The preparation proof records four successful structural rehearsals; C02 is done and C03 RED is ready. This run activates only C03 phase/task/RED.

The [frozen corpus](../evidence/m14-temporal-representation-oracles.json) contains 76 independently authored proposed rows across nine families:

- ISO8601/RFC3339 strict candidate: 11 rows (S01–S11).
- Unix counts and explicit resolution: 13 rows (U01–U13).
- Resolution and rounding policy candidates: 8 rows (Q01–Q08).
- CLR ticks: 9 rows (K01–K09).
- OLE Automation date candidate: 6 rows (O01–O06).
- Excel date system candidate: 10 rows (E01–E10).
- Julian and modified Julian day candidate: 6 rows (J01–J06).
- NTP era and fractional wire candidate: 7 rows (N01–N07).
- Unsupported scale and provenance: 6 rows (X01–X06).

Literal epoch arithmetic, explicit resolution, signed rounding error (represented minus source), refusal and provenance are distinct from provider behavior. The ISO/RFC strict subset, OLE negative fraction convention, Excel phantom day and date-system rules, Julian/MJD and NTP era mapping need exact contract/standards refinement before admission. OLE/Excel civil labels do not imply instants. GPS/TAI/leap-aware UTC remain refused without qualified adapters. No claim of comprehensive standards conformance or executed product oracles.

The read-only C# inventory adapts the retained C02 source inventory to the immutable RS811 baseline; it enumerates tracked C# and dependency authorities, hashes checkout bytes, records lexical candidates and validates oracle identity, family counts and unique rows. It is not proof of actual compiled API presence or absence. Local artifact stays ignored; durable report records summary and digest. Follow-up RED must inspect the observed candidates, qualify actual compiler/API gaps, settle exact adapter-specific admission/refusal, ranges, syntax and rounding contracts, and select bounded focused tests before GREEN.

Roadmap 0.1.479; no production, project/lock, Discovery registry, provider or publication mutation. C03 GREEN/VERIFY and C04 remain not-ready.

## Same-run correction after attempt 001

The focused inventory failed on an invalid positive lexical-witness assertion for `DateTimeOffset` (durable failure publication `979d18c295f8967b3ebd1f863a07491d4c670683`). This was an observation-authoring error: RS786 already recorded zero matches for that token in the scoped inventory; RS787's BCL probe resides outside `src/tests`. Retain the six delivered core positive witnesses, the full original token search scope and counts, and explicitly report zero-match candidates. A zero lexical count is neither a failure nor proof of semantic absence. No oracle, acceptance criterion, validation selection, mutation boundary or roadmap transition changes.
