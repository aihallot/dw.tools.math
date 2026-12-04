using System.Security.Cryptography;
using System.Text.Json;
using Dw.Tools.NuGet;

// Build-time Math projection only. The shared reader owns metadata decoding;
// the caller must independently verify source, package and assembly witnesses.
internal sealed record MathInventoryProvenance(
    string SourceCommit, string SourceSnapshotSha256, string AssemblyIdentitiesSha256,
    string EvaluatedProjectsSha256, string ResolvedDependenciesSha256,
    string ProviderPackage, string ProviderVersion, string ProviderArchiveSha256,
    string ProviderDllSha256, string ProviderLockSha256, string Sdk, string TargetFramework,
    string Configuration);
internal sealed record MathInventoryWitness(string Name, string Version, Guid Mvid,
    string Sha256, int ByteCount, string AssetsSha256);
internal sealed record MathInventoryObservation(string AssemblyName, DotNetApiVisibility Visibility,
    DotNetApiAccountingOutcome Outcome);

internal static class M13BuildTimeInventoryProjection
{
    internal static byte[] Build(MathInventoryProvenance provenance,
        IEnumerable<MathInventoryWitness> expected, IEnumerable<MathInventoryObservation> observations)
    {
        Need(Hex(provenance.SourceCommit,40) &&
            new[]{provenance.SourceSnapshotSha256,provenance.AssemblyIdentitiesSha256,
                provenance.EvaluatedProjectsSha256,provenance.ResolvedDependenciesSha256,
                provenance.ProviderArchiveSha256,provenance.ProviderDllSha256,provenance.ProviderLockSha256}
                .All(x=>Hex(x,64)) &&
            !string.IsNullOrWhiteSpace(provenance.ProviderPackage) &&
            !string.IsNullOrWhiteSpace(provenance.ProviderVersion) &&
            !string.IsNullOrWhiteSpace(provenance.Sdk) &&
            !string.IsNullOrWhiteSpace(provenance.TargetFramework) &&
            !string.IsNullOrWhiteSpace(provenance.Configuration),"provenance");
        var roster=expected.OrderBy(x=>x.Name,StringComparer.Ordinal).ToArray();
        Need(roster.Length is > 0 and <= 256 &&
            roster.Select(x=>x.Name).Distinct(StringComparer.Ordinal).Count()==roster.Length &&
            roster.All(x=>!string.IsNullOrWhiteSpace(x.Name)&&!string.IsNullOrWhiteSpace(x.Version)&&
                x.Mvid!=Guid.Empty&&Hex(x.Sha256,64)&&Hex(x.AssetsSha256,64)&&
                x.ByteCount is > 0 and <= 67_108_864),"expected-roster");
        var index=roster.ToDictionary(x=>x.Name,StringComparer.Ordinal);
        var policies=new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected};
        var expectedKeys=roster.SelectMany(x=>policies.Select(p=>(x.Name,p))).ToHashSet();
        var input=observations.OrderBy(x=>x.AssemblyName,StringComparer.Ordinal)
            .ThenBy(x=>x.Visibility.ToString(),StringComparer.Ordinal).ToArray();
        var actualKeys=input.Select(x=>(x.AssemblyName,x.Visibility)).ToArray();
        Need(actualKeys.Length==expectedKeys.Count&&actualKeys.Distinct().Count()==actualKeys.Length&&
            expectedKeys.SetEquals(actualKeys),"observation-roster");
        var entries=new List<object>();
        foreach(var item in input)
        {
            Need(item.Outcome is DotNetApiAccountingOutcome.Success,"hard-refusal");
            var inv=((DotNetApiAccountingOutcome.Success)item.Outcome).Inventory;
            var witness=index[item.AssemblyName];
            Need(inv.SchemaVersion==1&&!inv.IsComplete&&inv.Visibility==item.Visibility&&
                inv.SourceSha256==witness.Sha256&&inv.SourceBytes==witness.ByteCount&&
                inv.Assembly.Name==witness.Name&&inv.Assembly.Version==witness.Version&&
                inv.ModuleVersionId==witness.Mvid,"scope-drift");
            CheckLedger(inv);
            // Preserve the entire provider result, including raw signatures, scopes,
            // generic/override relations, attributes, and every explicit unsupported fact.
            // Neither declaration presence nor an absent gap authorizes semantic use.
            entries.Add(new
            {
                assemblyName=item.AssemblyName, policy=item.Visibility.ToString(),
                witness, semanticUseAuthorized=false, inventory=inv
            });
        }
        var result=JsonSerializer.SerializeToUtf8Bytes(new
        {
            schemaVersion=1, kind="math-build-time-declaration-inventory",
            isComplete=false, semanticUseAuthorized=false, runtimeAdmission=false,
            provenance, assemblies=roster.Length, observations=entries.Count, entries
        });
        Need(result.Length<=134_217_728,"output-budget");
        return result;
    }

    private static void CheckLedger(DotNetApiAccountingInventory inv)
    {
        Need(inv.TableCounts.All(x=>!string.IsNullOrWhiteSpace(x.Table)&&x.Rows>=0)&&
            inv.TableCounts.Select(x=>x.Table).Distinct(StringComparer.Ordinal).Count()==inv.TableCounts.Count,
            "table-roster");
        var tableCounts=inv.TableCounts.Where(x=>x.InLedger).ToDictionary(x=>x.Table,x=>x.Rows,StringComparer.Ordinal);
        var groups=inv.Rows.GroupBy(x=>x.Table,StringComparer.Ordinal).ToDictionary(x=>x.Key,x=>x.ToArray(),StringComparer.Ordinal);
        Need(groups.Keys.All(tableCounts.ContainsKey)&&tableCounts.All(kv=>
            kv.Value==0 ? !groups.ContainsKey(kv.Key) :
            groups.TryGetValue(kv.Key,out var rows)&&rows.Select(x=>x.Row).Order().SequenceEqual(Enumerable.Range(1,kv.Value)))&&
            inv.Rows.All(x=>Enum.IsDefined(x.Disposition)&&!string.IsNullOrWhiteSpace(x.Reason)),"row-roster");
        void Declarations(string table,IEnumerable<int> actual)
        {
            Need(tableCounts.ContainsKey(table),"table-roster");
            var tokens=actual.ToArray();
            var included=inv.Rows.Where(x=>x.Table==table&&x.Disposition==DotNetApiRowDisposition.Included)
                .Select(x=>x.MetadataToken??throw new InvalidDataException("M13 inventory projection: declaration-token"));
            Need(tokens.Distinct().Count()==tokens.Length&&tokens.Order().SequenceEqual(included.Order()),"declaration-roster");
        }
        Declarations("TypeDef",inv.Types.Select(x=>x.MetadataToken));
        Declarations("MethodDef",inv.Methods.Select(x=>x.MetadataToken));
        Declarations("Field",inv.Fields.Select(x=>x.MetadataToken));
        Declarations("Property",inv.Properties.Select(x=>x.MetadataToken));
        Declarations("Event",inv.Events.Select(x=>x.MetadataToken));
        var keys=inv.Types.Select(x=>x.CanonicalKey).Concat(inv.Methods.Select(x=>x.CanonicalKey))
            .Concat(inv.Fields.Select(x=>x.CanonicalKey)).Concat(inv.Properties.Select(x=>x.CanonicalKey))
            .Concat(inv.Events.Select(x=>x.CanonicalKey)).ToArray();
        Need(keys.All(x=>!string.IsNullOrWhiteSpace(x))&&keys.Distinct(StringComparer.Ordinal).Count()==keys.Length,
            "canonical-key");
    }

    internal static byte[] VerifyAndBuild(MathInventoryProvenance provenance,
        MathInventoryWitness[] expected, MathInventoryObservation[] observations)
    {
        var first=Build(provenance,expected,observations);
        var reversed=Build(provenance,expected.Reverse(),observations.Reverse());
        Need(first.SequenceEqual(reversed),"determinism");
        void Refuse(string reason,Action action)
        {
            try { action(); }
            catch(InvalidDataException e) when(e.Message=="M13 inventory projection: "+reason) { return; }
            throw new InvalidDataException("M13 inventory projection: missing negative control "+reason);
        }
        Refuse("expected-roster",()=>Build(provenance,expected.Append(expected[0]),observations));
        Refuse("observation-roster",()=>Build(provenance,expected,observations.Skip(1)));
        Refuse("observation-roster",()=>Build(provenance,expected,observations.Skip(1).Append(observations[1])));
        Refuse("provenance",()=>Build(provenance with {SourceCommit="unverified"},expected,observations));
        var chosen=observations.First(x=>x.Outcome is DotNetApiAccountingOutcome.Success s&&s.Inventory.Types.Count>0);
        var original=((DotNetApiAccountingOutcome.Success)chosen.Outcome).Inventory;
        IEnumerable<MathInventoryObservation> Replace(DotNetApiAccountingOutcome outcome)=>
            observations.Select(x=>ReferenceEquals(x,chosen)?x with {Outcome=outcome}:x);
        void RejectInventory(string reason,DotNetApiAccountingInventory changed)=>
            Refuse(reason,()=>Build(provenance,expected,Replace(new DotNetApiAccountingOutcome.Success(changed))));
        RejectInventory("scope-drift",original with {SourceSha256=new string('0',64)});
        RejectInventory("scope-drift",original with {IsComplete=true});
        RejectInventory("row-roster",original with {Rows=original.Rows.Skip(1).ToArray()});
        RejectInventory("row-roster",original with {Rows=original.Rows.Skip(1).Append(original.Rows[1]).ToArray()});
        RejectInventory("declaration-roster",original with {Types=original.Types.Skip(1).ToArray()});
        var refused=DotNetAssemblyMetadataReader.ReadApiAccounting(new byte[]{1,2,3},
            DotNetApiAccountingPolicy.Ceiling,CancellationToken.None);
        Need(refused is DotNetApiAccountingOutcome.Failure,"malformed-control");
        Refuse("hard-refusal",()=>Build(provenance,expected,Replace(refused)));
        // A digest is reported only for the complete bounded aggregate, after all controls.
        Console.WriteLine("MATH-RS601-PROJECTION-CONTROLS|missing=refused|duplicate=refused|scopeDrift=refused|completeness=refused|rows=refused|declarations=refused|malformed=refused|reverseOrder=identical|PASS");
        Console.WriteLine("MATH-RS601-PROJECTION|assemblies="+expected.Length+"|observations="+observations.Length+
            "|bytes="+first.Length+"|sha256="+Convert.ToHexStringLower(SHA256.HashData(first))+
            "|isComplete=false|semanticUseAuthorized=false|runtimeAdmission=false|PASS");
        return first;
    }

    private static bool Hex(string value,int length)=>value.Length==length&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static void Need(bool condition,string reason)
    {
        if(!condition)throw new InvalidDataException("M13 inventory projection: "+reason);
    }
}
