# M15 C01 — Bounded SI and UCUM reference comparison (RS636)

RS635 delivered at `b8d0d03bfdb511d73daf723181fe56362a0816c1`, attempt 001, first-pass success, executor 0.1.82. The local receipt at `.aura/workflow/reports/RS635/attempt-001.json` (Git blob `bb835595c1c5b673513fcaeedabaa5d6fcec8b30`) records 5/5 passing focused tests, 78 distinct IDs across the three catalogues, 75 linear and three affine definitions, 13 cross-catalogue conversion-tuple matches, and three dimension-only addition observations. These are retained Math observations, not external catalogue or type-system admission.

## External reference authority and reuse boundary

Reviewed 2026-12-05, reference-only:

- Bureau International des Poids et Mesures, [SI Brochure, ninth edition](https://www.bipm.org/en/si-brochure-9), [DOI](https://doi.org/10.59161/AUEZ1291). The official release page and retrieved English PDF text identify revision 4.01 (June 2026). The rendered cover returned revision 3.02 (August 2025); the retrieved body and official release page support the selected facts below, but this is not an immutable byte-level version attestation. Sections 2.3.1, 2.3.3–2.3.4 (printed pp. 129–136) and chapter 4 (p. 140) are the comparison scope. CC BY 4.0: [license](https://creativecommons.org/licenses/by/4.0/). [NIST SP 330 (2019), section 2](https://www.nist.gov/pml/special-publication-330/sp-330-section-2) independently corroborates the kind distinctions. No entire external brochure or table is copied.
- [UCUM specification](https://ucum.org/ucum), version 2.2, 2024-06-17, sections 21–23, 30, 34, 43, 46 and 48–49. UCUM is an electronic exchange notation, not a prescription for the internal CLR type system. The [UCUM license version 1.1, June 2024](https://ucum.org/license) permits interoperability under stated conditions and restricts alteration/derivative standards. Retain the external specification unchanged; this decision records selected independently reasoned comparisons and reference pointers only, not a copied code list, derivative standard or imported dataset. Review rights before any future import or distributable adapter.

## Finite comparison

Use the actual 78 Math declarations from RS635. Verify 22 selected tuples with independent expected exponent vectors and rational factors in the **Math** base representation. These are not assertions about UCUM's internal base system or a complete SI catalogue.

- Six existing electrochemical identities: A, mol, mol/m^3, ohm, V, W. Their dimensions follow the quantity equations; the selected coherent scales are one. Preserve all six exact IDs.
- The selected metre, kilogram, second, minute, hour, litre, millilitre and two inch declarations preserve their rational factors; an inch is 127/5000 metre. A volume factor is relative to cubic metres.
- Three existing temperature definitions preserve the point/interval distinction: Celsius absolute offset 273.15 K; Celsius intervals have scale one; Fahrenheit point conversion (F + 459.67) * 5/9 gives offset 45967/180 K, and intervals use only 5/9. Tagged temperature remains the qualified Math route; no general logarithmic unit conversion is implied.
- Four byte/kibibyte declarations retain Math's separate information axis, byte base and factor 1024. UCUM describes the byte with code By and eight bits (sections 48–49); Math's existing B display symbol is not a UCUM code for byte. UCUM B is bel. Any future interoperability needs an explicit representation/scale boundary rather than a renaming or dimension collapse. Nineteen observed Math definitions use the information axis.

The seven literal symbols cd, N, J, Hz, Bq, rad and dB are absent in the retained three-catalogue roster. This is a finite coverage observation, not proof that the mathematical core cannot represent their dimensions or that no other API supports them. M15 C02 will need explicit admission/deferral of requested catalog extensions. Never remove the existing information axis or silently reinterpret historical symbols.

## Design consequences, not yet implementation decisions

- SI distinguishes quantity kinds even when their dimension or unit is the same. Energy/torque, frequency/activity, angle/scalar, and point/interval temperature must not become interchangeable merely through equal exponents. RS635's dimension-only legacy behavior remains correct for its declared contract.
- Separate a stable Math unit identity, semantic quantity kind, human display/alias, optional versioned external exchange identity, transform and numeric policy. An external code alone cannot infer kind, context or permission. UCUM Cel, [degF], [in_i], Ohm and By illustrate why the existing display strings cannot be passed through as a complete external encoding. These examples are reference observations, not a production mapping or parser.
- Angle conversion involving pi is not a rational scale; logarithmic ratios require explicit domain/reference and precision, not an affine approximation. No mathematical claim beyond the finite references is admitted. Preserve the historical catalogue definitions and separate profiles.

The local validator reads only the pinned RS635 receipt and checks the selected exact Math tuples, literal coverage observations and retained kind/ambiguity markers. It does not retrieve the external sources, authenticate an external document, implement UCUM, or re-run the previous numerical tests. The pinned-source/report diff check protects the comparison baseline. Observation remains active; next compare the typed design alternatives with a bounded compile experiment and version-pinned provider assessment before the ADR. No new public API, package, dependency, Discovery permission or publication. M13 remains blocked.
