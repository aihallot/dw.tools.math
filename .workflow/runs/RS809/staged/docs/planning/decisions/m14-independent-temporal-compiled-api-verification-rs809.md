# M14 C02 — Independent compiled temporal API verification (RS809)

RS808 delivered at `701ffbe8c4bfce464155980ad0d4831e1c1fc506`, attempt 001, first-pass success, executor 0.1.82. Its durable report attests four tests and all 61 independently replayed runtime oracle markers, including original-order R13. VERIFY is in progress.

This run adds a separate compiled reflection fixture with exact declared public constructor, property, method (including accessors and generated record members), field, enum and exported-type rosters for the fourteen temporal types. It compares compiled signatures with independently stated literal expectations and checks the retained RS807 Documented-only type disposition; no production API changes, no new registry entries. It excludes inherited framework members and does not claim whole-assembly cross-project API accounting, nullability exhaustiveness, package admission or a new generator contract.

The existing RS806 actual-binary compiler harness is rerun unchanged; this is a reproducibility check, not a second independently authored compiler harness. The four compiler-only frozen rows have these already-qualified exact probes:

| Oracle | Compiler case | Required diagnostic |
| --- | --- | --- |
| I07 | local-civil-to-instant | CS0029 |
| C05 | calendar-month-to-elapsed | CS0029 |
| C08 | age-without-leap-policy | CS7036 |
| L07 | civil-day-to-elapsed | CS0029 |

All 12 positive and 37 refusal cases must pass on actual rebuilt assemblies with locked restore and unchanged source/locks. The run's durable validations establish results, not this prepared protocol. Retained substrate B01–B06, physical and financial regressions, Discovery registry parity and VERIFY closure remain open. No provider, package, registry or other milestone movement.
