# M14 C03 — Exact OLE and Excel civil serial GREEN (RS827)

RS826 delivered at `b1ece0faac943ffae54afe3e1fa8f7d2fcac59d7`, attempt 001, first-pass success, executor 0.1.82. The receipt attests 32 temporal tests including all eleven S references and 26 compiled positive controls with 28 isolated compiler refusals. All four structural rehearsals passed and no mutation boundary was violated.

Implement the fifth bounded representation slice selected by RS817 and RS821. CivilSerialConversions admits exact rational OLE and Excel civil coordinates; ExcelDateSystem requires an explicit 1900 or 1904 origin. Reuse existing Gregorian day-number operations, CivilDate, CivilTime, CivilDateTime, normalized admission and checked rational arithmetic. No binary64 interchange, workbook parsing, COM, implicit instant conversion, ambient zone or vendor conformance.

OLE truncates toward zero for the signed day displacement and uses the absolute fractional clock. Its inverse is explicitly canonical; the duplicate origin-day labels select the nonnegative serial. The exact civil range remains years 0100 through 9999. Excel 1900 admits serials from 1, refuses the entire fictional day 60, and compensates for that day in both directions. Excel 1904 admits serials from zero. Both stop before the next day after 9999-12-31. Exact rational clock fractions are not restricted to any decimal or binary wire resolution. Input and output use the existing 2048-bit normalized scalar admission and 4096-bit operation budget; check range before narrowing day counts. Refuse unrepresentable exact results instead of rounding. An instant requires a separate explicit offset and scale projection.

Six focused test methods exercise thirteen runtime O/E reference rows, both date-system inverses, both bounds, phantom fractions, signed OLE convention, nonterminating rational fractions, invalid/null authority and input/output budget refusal. The incremental actual-binary harness retains the 26 positive and 28 negative cases and adds seven positive and eight negative cases, including O06, E09 and E10. The retained temporal representation and core civil tests remain selected. All actual outcomes remain pending local execution.

Preserve the historical serial RED probe and its delivered receipt; remove its command from the active recipe. No changes to the numerical substrate, prior adapters, project/lock/dependency graphs, Discovery, provider or distribution policy.

Roadmap 0.1.494. GREEN remains in progress; exact uniform Julian/MJD conversions follow durable qualification.

## Same-run correction after attempt 001

The first allocated attempt failed during test compilation on MSTEST0032 at the two constant enum-value assertions (durable failure publication `43da2e7953309c04d1355dda9853341b382ce1f2`). This is a test-authoring defect, not an observed numerical or adapter failure. Replace constant-folded assertions with checks of the actual enum names and numeric values obtained from the compiled enum. Preserve the analyzer, all frozen references, existing runtime and compiler checks, production code, validation selection and mutation scope. No later run is selected; actual test execution remains pending the corrected attempt.
