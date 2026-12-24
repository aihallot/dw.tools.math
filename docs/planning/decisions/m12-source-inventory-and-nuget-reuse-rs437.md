# M12 — Source roster and shared metadata-reader reuse (RS437)

Status: bounded source inventory and Observation activation, not binary/API qualification.

## Pinned evidence and transition

RS436 succeeded first-pass, attempt 001, DWF 0.1.81, ten preparation validations, no boundary violations, result `ac1066c52d83b86e80c58e0278e800e03eee4021`. Canonical 0.1.200 reconciles Question done and Observation ready from that receipt. Native Observation transitions ready to in-progress; Decision remains not-ready. The [Question protocol](m12-source-api-evidence-inventory-protocol-rs436.md) remains authoritative for full Observation acceptance.

The [tracked roster](../../engineering/m12-tracked-source-inventory-rs437.json) records 391 Git blob identities at the RS435 source pin `155d0d9aa2c3b2237c5a2b30e44a504a710cc366`: 123 tracked csproj files, 88 production and 151 maintained test C# files, 24 maintained locks and five root inputs. The maintained solution has 13 libraries and 11 test projects. The other 99 projects are 49 historical consumers, seven provider projects, 40 tools, two Discovery fixtures and one sample. The same scoped blob roster was observed remotely at RS436. Local validation compares exact Git tree paths/blob identities, rejects tracked source changes and relevant untracked non-ignored files, checks the solution/lock roster, and corroborates declared dependency and test-reference graphs with existing inspectors. The source roster is a selected tracked-input baseline, not an evaluated MSBuild Compile inventory or a package/API/coverage result. No historical consumer is executed.

## Shared provider review (remote source evidence only)

The owning repository is `aihallot/dw.tools`, subdirectory `dw.tools.nuget`, reviewed at `96fbad542ec63e275a9712e44ff1bfcb4bab53f2`. Relevant source and release record:

- [Assembly metadata reader](https://github.com/aihallot/dw.tools/blob/96fbad542ec63e275a9712e44ff1bfcb4bab53f2/dw.tools.nuget/src/dw.tools.nuget/inspection/DotNetAssemblyMetadataReader.cs)
- [Public method reader](https://github.com/aihallot/dw.tools/blob/96fbad542ec63e275a9712e44ff1bfcb4bab53f2/dw.tools.nuget/src/dw.tools.nuget/inspection/DotNetPublicMethodMetadataReader.cs)
- [Public field/property reader](https://github.com/aihallot/dw.tools/blob/96fbad542ec63e275a9712e44ff1bfcb4bab53f2/dw.tools.nuget/src/dw.tools.nuget/inspection/DotNetPublicMemberMetadataReader.cs)
- [Inspection limits](https://github.com/aihallot/dw.tools/blob/96fbad542ec63e275a9712e44ff1bfcb4bab53f2/dw.tools.nuget/src/dw.tools.nuget/inspection/DotNetAssemblyInspectionPolicy.cs)
- [Owner release record](https://github.com/aihallot/dw.tools/blob/96fbad542ec63e275a9712e44ff1bfcb4bab53f2/dw.tools.nuget/docs/current-release.json)

The public DotNetAssemblyMetadataReader.Read accepts bounded bytes, explicit limits and cancellation, uses PEReader/MetadataReader without executing inspected code, reports assembly name/version/MVID/references/types and optional public methods/fields/properties including raw signatures. The method reader handles public nested declaring types and generic arity. These are promising reusable contracts, not proof of full coverage: explicit event declarations, forwarding, generic constraints, protected surface disposition, complete inheritance classification and independent stable key/accounting checks are not established by the inspected output. Type declarations alone do not encode full nested identity; public member records use metadata tokens as evidence, not stable agent capability IDs. Per-assembly output and other inspection ceilings must be respected.

The owner's release record identifies dw.tools.nuget 20260.20261026.1010, archive SHA-256 60836cc1feb3b468f8e9c991059458d79f3f575789da5a7a81042327427972bf. Current physical availability, binary API parity with reviewed source, dependency closure and net11 isolated consumption are unverified by Math. Do not assume the current source is byte-identical to the released package.

Reuse-first disposition: qualify the exact available provider in an isolated engineering consumer before choosing an implementation. Compare against independent fixtures for the protocol's six control categories and account for uncovered metadata shapes. If a generic gap exists, request the NuGet owner to address it or document a bounded evidence disposition; do not implement a competing general-purpose metadata reader or introduce a production Math dependency. A Math-specific orchestration/report layer may compose qualified provider observations and evaluated source inputs. No cross-repository source reference or sibling filesystem scan. No actual package promotion or M11 change.

## Remaining Observation work

The evaluated MSBuild project/compile/package graph, all 13 assembly identities, metadata signatures and full protocol negative controls remain pending. Next qualify the exact released metadata provider on small fixtures, including events/forwarders/generic constraints and overload/nonpublic controls. Refine the observation implementation only from measured capabilities and explicit gaps. Keep NuGet Audit enabled for any package restore; do not mutate feed, cache policy or shared release state. No production build, full test suite, benchmark or Discovery generation in RS437.
