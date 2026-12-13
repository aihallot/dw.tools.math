# M14 W02 C01 — Bounded calendar and recurrence RED readiness (RS865)

RS864 delivered at `d9c95b187bbbe3be0b0e2306c1d0a99d8fca7604`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS864/attempt-001.json) closes M14-W01 in both canonical and native planning; no mutation-boundary violations.

## Initial scope

Preserve the accepted C01 recipe: Gregorian, Julian, ISO and other explicitly admitted calendars; finite recurrence expansion, exclusions and caller-data business-day computation. The delivered `CivilDate`, `CalendarPeriod`, `IsoWeekDate` and `GregorianCalendarOperations` provide bounded Gregorian/ISO primitives. They do not establish Julian calendar label conversion, full recurrence or a business calendar. Julian Day representation is distinct from the Julian civil calendar. Do not reinterpret existing values or expose provider types.

Begin RED with tracked-source observation, retained Gregorian/ISO baseline checks and independent literal/refusal witnesses. Resolve leap-century and cross-calendar alignment, ISO week-year boundaries, explicit calendar identity/range, unsupported calendars, anchored versus iterated month-end behavior, finite half-open intervals, exclusions and deterministic ordering. Require explicit candidate/iteration and output budgets, rejection of unbounded or non-progressing rules, and no partial result on budget failure. Business-day computation uses caller-supplied weekdays and date exclusions, not embedded holidays. No ambient clock, zone, culture or inferred policy.

The current readiness commands refer to existing retained tests and the plan check; new observation and oracle paths, actual contracts and exact RED validation must be refined in the successor. Split GREEN/VERIFY into bounded calendar conversion, recurrence and business-day slices. This run changes planning only, with no claimed new runtime tests or implemented APIs.

Roadmap 0.1.532 readies M14-W02, C01, its task and RED leaf; GREEN/VERIFY and C02–C04 remain planned. Preserve M13 dependency of the final Discovery gate. No production, package, provider, registry or publication change.
