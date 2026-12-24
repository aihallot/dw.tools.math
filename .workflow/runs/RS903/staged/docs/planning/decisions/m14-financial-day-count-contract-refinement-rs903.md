# M14 W02 C03 — Exact financial day-count contract refinement (RS903)

RS902 delivered at `f42f84cfb0cf0cd7dc42f704cc4106b7f8e803e7`, attempt 001, first-pass success, executor 0.1.82. The inventory observed 791 tracked files, 624 C# sources, 167 authorities and 5,945 lexical rows; 28 proposed identities were structurally checked and 94 legacy finance controls passed. No warnings or boundary violations. No claim of compiled absence.

## Proposed bounded typed contract

Keep exact year-fraction arithmetic in the existing provider-neutral temporal project, which already references dw.quantities. Proposed files: FinancialDayCountConvention.cs and FinancialDayCountOperations.cs, with focused temporal tests. Use CivilDate endpoints and the existing normalized ExactRational return value, not double, a duration, or a duplicate rational implementation. Proposed static operation YearFraction(CivilDate start, CivilDate end, FinancialDayCountConvention convention). Enum values: Actual360=1, Actual365Fixed=2, ActualActualIsda=3, Thirty360BondBasis=4, ThirtyE360=5; no zero/default member. These names are proposed, not compiled evidence.

- Actual360 and Actual365Fixed: actual Gregorian day-number difference divided by the explicit fixed denominator.
- ActualActualIsda: sum each calendar-year portion on [start,end), using 365 or 366 for its own year. Reuse civil Gregorian arithmetic; avoid constructing a year 10000 boundary. Bounded by actual civil span, no iterative daily scan necessary.
- Thirty360BondBasis (30/360 ISDA): cap start day 31 at 30; cap end day 31 only if original start day is 30 or 31. ThirtyE360 (Eurobond): cap both day numbers at 30 independently. For each, the synthetic numerator is 360*(endYear-startYear)+30*(endMonth-startMonth)+adjustedEndDay-adjustedStartDay. Neither has a February-end adjustment.

Reference for convention distinctions: https://strata.opengamma.io/day_counts/ (secondary technical reference; no dependency or provider admission). The literals are independently derived, not library output.

Validate nonnull endpoints first, then defined convention, then ordering, then actual civil span <=36500 days (fixed profile aligned with existing finance). Null: ArgumentNullException; unknown enum or overspan: ArgumentOutOfRangeException; reversal: ArgumentException. Equal valid endpoints return canonical zero; a positive civil span may have zero synthetic fraction. No signed reversal normalization, fallback, partial result or implicit convention. All supported inputs have bounded exact integer/rational intermediates; no arbitrary schedule or external data. The 36500-day bound is an explicit new profile choice, not a financial-standard claim.

ACT/ACT ICMA, AFB, ACT/365L, 30U/360 and 30E/360 ISDA remain unsupported until their separate schedule or rule requirements are admitted. Do not silently interpret these as the five admitted variants. DC18 is a caller selection boundary, not a future string parser contract.

Preserve BoundedDatedFinancialMath64, FinancialDayCountConvention64 and M6W02C04Boundary64 exactly; their binary64 discount/IRR, existing two-value choice and refusal policy remain unchanged. The new exact fraction is not a new discount/IRR engine or valuation error guarantee. A bridge to numerical finance requires separate qualification and explicit conversion provenance.

Freeze 18 supplemental references without rewriting the original 28. No product or test mutation here; replay legacy controls locally. Calendar windows, irregular aggregation and actual compiled gap qualification remain RED. C04 and other HOLDs unchanged; no provider, registry or distribution admission. Roadmap 0.1.570.
