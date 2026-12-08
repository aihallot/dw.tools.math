# M16 C04 — Existing thermal, optical and acoustic contract observations (RS720)

RS719 delivered at `2ea523cdebff61f80690c47685c9ca926591a79a`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS719/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS719/preparation-proof.json) attest closure of C03 VERIFY, task and phase, readiness of C04, task and RED, four rehearsed structural checks and no mutation-boundary violations. No pending run.

## Bounded RED observations

Activate M16-W01-C04, M16-W01-C04-T1 and M16-W01-C04-T1-R only. Preserve the full accepted C04 scope and the qualified electrical boundary. Stage one [test class](../../../tests/projects/dw.quantities.tests/M16ThermalOpticalAcousticRedTests.cs) with six methods and literal independent arithmetic expectations:

| Observation | Existing contract and boundary |
| --- | --- |
| Tagged conversion | 20 Celsius = 5863/20 Kelvin = 68 Fahrenheit; -18 Fahrenheit interval = -10 Kelvin interval. Use explicit four-scale ExactTemperatureUnitCatalog, no scalar offset on intervals. |
| Affine arithmetic | Same-scale point + interval and point - point; reject point + point and interval - point. |
| Absolute-zero admission | Raw tagged representation permits negative absolute values; the ordinary exact temperature catalogue refuses below-zero Kelvin and preserves signed intervals. Exact absolute zero converts correctly. |
| Thermal dimensions | 3 kg times 4 J/(kg K) times -5 K = -60 J, 600 J divided by 300 K = 2 J/K. Dynamic quantities only; no nominal heat capacity or entropy law. |
| Wave and intensity dimensions | 3 m times 4 Hz = 12 m/s; 8 W divided by 2 square metres = 4 W/m². Dynamic dimensions, not physical model or acoustic meaning. |
| Scoped compiled roster | 61 existing Core public types, retained temperature and quantity contracts; observe nine selected candidate names in Core only. No global absence claim. |

Reuse existing exact rational, tagged temperature, nominal and unit catalogue implementations. No duplication of temperature-scale conversion. The existing bounded managed scientific functions are a later reuse candidate; this run does not exercise or qualify new logarithmic or optical functions.

The focused command retains six M15ExactConventionalCatalogGreenTests, seven M15CatalogVerificationTests and eight M15NominalVerificationTests (21 retained), with six new observations, 27 expected:

`dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter "FullyQualifiedName~M16ThermalOpticalAcousticRedTests|FullyQualifiedName~M15ExactConventionalCatalogGreenTests|FullyQualifiedName~M15CatalogVerificationTests|FullyQualifiedName~M15NominalVerificationTests" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`

The actual focused count and new markers remain pending local delivery. Four structural checks preserve the previous source, tests, package, Discovery and retained authorities except the declared new test and documentary delta. No new production type, law, provider, catalogue identity or dependency; no package publication or capability enrollment.

Next RED: reconcile measured observations and independently freeze physical and unit oracles for the accepted thermal, optical and acoustic families, with explicit reference/sign conventions, absolute versus interval temperature, domain/conditioning, exact versus finite response and unsupported regime refusals. Select bounded implementation architecture only after measured RED and reference decision. M13 and M15 stay blocked. Stable SDK servicing policy is unchanged. Canonical roadmap revision 0.1.399.
