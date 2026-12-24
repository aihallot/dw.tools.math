# M16 W02 C01 — Bounded exact concentration and supplied-volume dilution GREEN (RS745)

RS744 is durably delivered at `ba14086809e4f8bfd5281cbc1907a47e38676653`, attempt 001, first-pass success, executor 0.1.82. The durable report records 57/57 Core and 30/30 Scientific cases, four structural rehearsals and no boundary violations. Compiled rosters 79/18/101 and the immutable historical Discovery pins are measured. Keep C01 GREEN in progress; VERIFY is not ready.

## Selected contract

Add one Core exact nonnegative nominal kind, `AmountConcentration` (mol/m³; dimension -3,0,0,0,0,1,0,0; kind amount-concentration), and one Scientific static facade, `ExactSolutionRelations`. Reuse AmountOfSubstance, Volume, ChemicalDataProvenance, NominalQuantityContract and the existing 4096-bit exact checked arithmetic. No new dependency or implicit conversion.

- AmountFromConcentration(c, V, provenance): n = c V.
- ConcentrationFromAmount(n, V, provenance): c = n / V.
- VolumeFromAmount(n, c, provenance): V = n / c, only for a unique positive inferred volume.
- Dilute(c1, V1, V2, initialProvenance, finalProvenance, soluteConserved): c2 = (c1 V1) / V2; positive supplied volumes, V2 >= V1, ordinal same constituent, explicit conservation without reaction or loss. Source/version may differ. No implied additive volumes or solute identity authentication.

Typed zero amount and concentration are admitted forward; zero solution volume refuses; zero concentration inverse is undefined/nonunique, and zero inferred volume refuses. Both provenance declarations are required; returned quantities are magnitudes, not retained or authenticated source records. Preserve operand and intermediate budget checks including zero paths. Dilution checks ordering through bounded subtraction for unequal admitted volumes; equal volumes do not bypass checked multiplication/division. Conservative intermediate-resource refusal is possible even for a representable normalized result. All data remain synthetic or caller-declared, not empirical chemical property assertions.

## Targeted evidence

Exercise four frozen RS742 amount-volume rows in all unique directions and four supplied-volume dilution rows with conserved amount, including zero and identity. Exercise explicit nominal bridge, domain/positive-volume, inverse, provenance, same-solute, shrinking-volume, no-conservation and budget refusals. Add three Core and five Scientific test methods; repeat RS744 focused selectors and eight affected live roster tests. Expected 60 Core and 35 Scientific cases and compiled rosters 80/18/102; these counts are unmeasured until local execution. Preserve immutable historical evidence, historical pin tests, current Discovery, provider, catalogue, dependency and wire identities. Do not extend the registry or publish.

Finite pH numerical contract and implementation, compiler/disposition and independent VERIFY remain open; M13/M15 remain blocked and stable latestPatch is retained. Roadmap revision 0.1.424.
