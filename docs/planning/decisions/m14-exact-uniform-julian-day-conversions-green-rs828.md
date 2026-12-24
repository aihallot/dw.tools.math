# M14 C03 — Exact uniform Julian and modified Julian day GREEN (RS828)

RS827 delivered at `8b2dfa18505cf3abfa238cca25ef69c4975b2db5`, corrected attempt 002, executor 0.1.82. The receipt attests 38 temporal tests, thirteen O/E runtime reference rows, 33 actual compiled positive controls and 36 isolated compiler refusals including O06, E09 and E10. The first allocated attempt failed on constant test assertions; its correction preserved production code and analyzer authority. All four structural rehearsals passed and no mutation boundary was violated.

Implement the sixth bounded representation slice selected by RS818 and RS821. JulianDayConversions exposes four exact uniform JD/MJD methods. The respective origins are 4881175/2 and 40587 at zero Unix coordinate; a uniform computational day is exactly 86400 seconds. The named import requires the exact admitted scale identity before arithmetic. Use existing ExactRationalBudget.Add and Multiply under the 4096-bit operation limit, and existing 2048-bit normalized scalar admission for input and final output. No duplicated numerical kernel, civil date restriction, Int64 restriction, rounding, implicit scale conversion or new provider.

The JD 2451545 computational reference is not an assertion about J2000.0 in TT. Neither astronomical timescale conversion, calendar reform nor Julian calendar conversion is implied. Signed coordinates and nonterminating rational fractions remain exact when both directions are admitted; output-budget refusal is independent of valid input. The original source instant remains unchanged.

Five focused tests exercise the five frozen runtime J rows, literal negative coordinates and rational fractions, exact inverse and cross-representation results, broad noncivil coordinates, independent scalar and operation budgets, explicit scale and null/refusal precedence. The incremental actual-binary harness retains 33 positive and 36 negative cases and adds six positive and six negative cases, including J06 mandatory scale refusal. Retain the previous representation and core civil/elapsed tests. Actual outcomes remain pending local execution.

Preserve the historical Julian RED probe and its delivered receipt; remove its command from the active recipe. No changes to the numerical substrate, prior adapters, project/lock/dependency graphs, Discovery, provider or distribution policy.

Roadmap 0.1.495. GREEN remains in progress; exact uniform NTP field conversions follow durable qualification.
