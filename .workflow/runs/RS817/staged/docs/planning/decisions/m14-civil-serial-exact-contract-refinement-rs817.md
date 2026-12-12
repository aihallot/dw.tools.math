# M14 C03 — Exact OLE and Excel civil serial contracts (RS817)

RS816 delivered at `e41d70e78d97266d44c4ca4e103110d6b9eebb3c`, attempt 001, executor 0.1.82. One pre-attempt failure was corrected; no allocated attempt failed and first-pass success is false. Its report attests eleven positive controls, four actual compiler refusals and three rebuilt binary references with unchanged sources and locks.

## Sources and bounded scope

Preserve O01–O06 and E01–E10 in the frozen 76-row oracle. Microsoft documents the signed integer and absolute fractional components of OLE Automation dates, including their duplicate origin-day labels (https://learn.microsoft.com/en-us/dotnet/api/system.datetime.fromoadate). Excel's two date systems and 1462-day difference are documented at https://support.microsoft.com/en-us/excel/date-systems-in-excel; its historical fictitious leap day is documented at https://learn.microsoft.com/en-us/troubleshoot/microsoft-365-apps/excel/wrongly-assumes-1900-is-leap-year. These are provenance for the proposed conventions, not evidence that Math implements either vendor format.

Admit a bounded exact-rational civil-coordinate subset, not binary64 interchange, workbook parsing, COM, provider compatibility or instant semantics. No timezone, UTC, named zone, implicit scale, ambient locale or floating-point rounding is implied. A caller seeking an instant must separately construct an OffsetCivilDateTime and explicitly project to the supported scale.

## Proposed exact signatures (not implemented)

One static CivilSerialConversions facade and one ExcelDateSystem enum in the existing temporal project. The enum has explicit values Excel1900 = 1 and Excel1904 = 2; default zero and unknown values refuse. No optional system parameter, implicit conversions or overload accepting floating-point values.

- `CivilDateTime FromOleExact(ExactRational serial)`
- `ExactRational ToOleCanonicalExact(CivilDateTime civil)`
- `CivilDateTime FromExcelExact(ExactRational serial, ExcelDateSystem system)`
- `ExactRational ToExcelExact(CivilDateTime civil, ExcelDateSystem system)`

OLE: origin 1899-12-30; truncate serial toward zero to integer day displacement, use the absolute remainder as the fractional day, and multiply by 86400 for civil seconds. Restrict decoded dates to 0100-01-01 through 9999-12-31, inclusive; serial must be strictly greater than -657435 and strictly less than 2958466. These are exact rational profile bounds, not a promise of BCL double behavior near endpoints. Serial +1/4 and -1/4 yield the same origin-day 06:00; -5/4 yields the previous day at 06:00. Reverse mapping is explicitly canonical: for negative day displacement subtract the fractional day; for zero or positive displacement add it. Thus the origin-day duplicate maps to the nonnegative serial. This method name selects the O05 canonical rule; reverse serial identity is not promised for noncanonical input. Do not silently use linear signed-day arithmetic for OLE.

Excel 1900: require serial at least 1 and strictly below 2958466. For integer day n, n from 1 through 59 maps from 1899-12-31 plus n days. Refuse every serial at least 60 and less than 61, including 60.5; for n at least 61 subtract one day from that linear origin mapping. The fractional part is a positive fraction of the day. Inverse mapping is unique on Gregorian civil dates 1900-01-01 through 9999-12-31: add the phantom-day displacement for dates on or after 1900-03-01. No serial zero, negative dates or time-only values are admitted in this subset.

Excel 1904: require serial at least zero and strictly below 2957004; origin 1904-01-01 and ordinary nonnegative integer/fraction decomposition. Reverse mapping is unique on dates 1904-01-01 through 9999-12-31. The 1462-day shift applies to the shared supported civil range, not to the phantom date. Both systems refuse an undefined enum rather than guessing workbook settings.

Reuse CivilDate/CivilDateTime/CivilTime, the existing calendar day-number and exact rational budget machinery. Admit normalized input and output at the 2048-bit temporal scalar limit, using checked operations at the 4096-bit operation limit; pre-check serial range before narrowing integer days. Reuse bounded rational multiplication/division by 86400 and existing normalized rational operations. No independent numeric engine, new package or scientific dependency. Fractional days can be nonterminating decimals: no millisecond, nanosecond or decimal quantization is imposed; resource-budget failure refuses rather than rounding. Null civil input refuses ArgumentNullException; invalid system refuses ArgumentOutOfRangeException; out-of-profile range and phantom-day values refuse ArgumentOutOfRangeException; arithmetic budget failure refuses ArithmeticException. Retain the broader existing civil and instant contracts.

## RED and eventual GREEN

Reuse the actual-binary consumer pattern with locked restore, audit, pinned source/lock identity, literal independent calendar controls, limited BCL OLE observations and compiler negatives. BCL examples establish only the stated BCL behaviors, never an exact-rational product adapter. GREEN must replay all sixteen frozen O/E rows, both date-system bounds and invalid enum, all phantom-day fractions, canonical OLE duplicate behavior, negative fractional dates, both date-system inverses, rational fractions including 1/7, resource limits and explicit offset/scale bridge. Verify type and omission refusals against the implemented facade rather than interpreting missing-type RED results as future type safety. No exact reverse claim for OLE noncanonical serial spelling. Keep text, Unix, CLR and loss contracts intact.

Roadmap 0.1.484. Julian/MJD, NTP and GPS/TAI/UTC still require bounded disposition before RED closure. No production, registry, provider or publication mutation.
