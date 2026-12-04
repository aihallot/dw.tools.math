using System.Globalization;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Dw.Tools.NuGet;

// Fixture-only consumer of the same Math aggregate, not a second metadata parser.
// The legacy and independent delivered fixture oracles execute first.
internal static class M13FixtureInventoryProjection
{
    internal static void Verify(string[] args)
    {
        Need(args.Length is 2 or 3,"fixture arguments");
        bool signatures=args.Length==3;
        var kind=signatures?"signatures":"accounting";
        var root=Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(),".."));
        const string sourceCommit="4413ce61816f21fecf7a303f5d690a1a84cc7d57";
        const string archiveSha="fac0b73151e55cbd8fbdbaa72a2fef16fb189bf23fa18d553141b950540b3db7";
        const string dllSha="4050d684a8f3691af76c11da544bfbae7e83dfe54ac3e4a6dd72d61187b9fffe";
        const string lockSha="84f0b577fee5292626e61ff5f800d986747bb1a919a36bb16ac7c788edd4be81";
        string PathAt(string path)=>Path.Combine(root,path);
        var consumerLock=PathAt("consumer/packages.lock.json");
        Need(args[1]==dllSha&&Hash(typeof(DotNetAssemblyMetadataReader).Assembly.Location)==dllSha&&
            Hash(consumerLock)==lockSha,"provider identity");
        var names=signatures?new[]{"fixture","forwardtarget"}:new[]{"fixture"};
        var binaryPaths=signatures?new[]{args[0],args[2]}:new[]{args[0]};
        var output=PathAt("fixture-projection");
        Directory.CreateDirectory(output);
        var hashes=new Dictionary<string,string>(StringComparer.Ordinal);
        void Pin(string path)
        {
            Need(hashes.TryAdd(path,Hash(path)),"duplicate provenance path");
        }
        foreach(var path in new[]{"global.json","Directory.Build.props","Directory.Build.targets",
            "Directory.Packages.props","NuGet.config","consumer/consumer.csproj","consumer/packages.lock.json","fixture/Fixture.cs","fixture/fixture.csproj"})
            Pin(PathAt(path));
        if(signatures){Pin(PathAt("forwardtarget/Target.cs"));Pin(PathAt("forwardtarget/forwardtarget.csproj"));}
        var sourceFiles=hashes.OrderBy(x=>x.Key,StringComparer.Ordinal).Select(x=>new
        {
            path=Path.GetRelativePath(root,x.Key).Replace('\\','/'),sha256=x.Value
        }).ToArray();
        var witnesses=new List<MathInventoryWitness>();
        var observations=new List<MathInventoryObservation>();
        var projects=new List<object>();
        var dependencies=new List<object>();
        var limits=DotNetApiAccountingPolicy.Default;
        Need(limits.Visibility==DotNetApiVisibility.PublicOnly,"default visibility");
        for(int i=0;i<names.Length;i++)
        {
            var name=names[i];
            var binary=PathAt("out/bin/"+name+"/Release/net11.0/"+name+".dll");
            Need(Path.GetFullPath(binaryPaths[i])==Path.GetFullPath(binary),"fixture binary path");
            var asset=PathAt("out/obj/"+name+"/project.assets.json");
            Pin(binary);Pin(asset);
            var bytes=ReadBounded(binary);
            Need(Sha(bytes)==hashes[binary],"binary digest");
            using var pe=new PEReader(new MemoryStream(bytes,writable:false));
            var md=pe.GetMetadataReader();
            var scope=md.GetAssemblyDefinition();
            Need(md.IsAssembly&&md.GetString(scope.Name)==name&&scope.PublicKey.IsNil,"fixture scope");
            witnesses.Add(new MathInventoryWitness(name,scope.Version.ToString(),md.GetGuid(md.GetModuleDefinition().Mvid),
                hashes[binary],bytes.Length,hashes[asset]));
            using var assets=JsonDocument.Parse(ReadBounded(asset));
            var ar=assets.RootElement;
            projects.Add(new {name,assetsSha256=hashes[asset],project=ar.GetProperty("project").Clone(),
                projectFileDependencyGroups=ar.GetProperty("projectFileDependencyGroups").Clone()});
            dependencies.Add(new {name,targets=ar.GetProperty("targets").Clone(),libraries=ar.GetProperty("libraries").Clone()});
            foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
            {
                var outcome=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,limits with {Visibility=visibility},CancellationToken.None);
                Need(outcome is DotNetApiAccountingOutcome.Success,"fixture hard refusal");
                var inventory=((DotNetApiAccountingOutcome.Success)outcome).Inventory;
                DeliveredMetadataOracle.CheckPhysicalRoster(md,bytes,inventory,visibility==DotNetApiVisibility.PublicAndProtected);
                observations.Add(new MathInventoryObservation(name,visibility,outcome));
            }
        }
        string Evidence(string filename,object value)
        {
            var path=Path.Combine(output,filename);
            var bytes=JsonSerializer.SerializeToUtf8Bytes(value);
            using(var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(bytes);
            Need(Hash(path)==Sha(bytes),"fixture evidence digest");
            Pin(path);
            return hashes[path];
        }
        // Fixture evidence is scoped to the generated fixture project and its
        // actual restore assets, not an evaluated production Math project census.
        var provenance=new MathInventoryProvenance(sourceCommit,
            Evidence("fixture-source-snapshot.json",new{kind,sourceCommit,inputs=sourceFiles}),
            Evidence("fixture-assembly-identities.json",witnesses),
            Evidence("fixture-restore-projects.json",projects),
            Evidence("fixture-resolved-dependencies.json",dependencies),
            "dw.tools.nuget","20260.20261203.1001",archiveSha,dllSha,lockSha,"11.0.100","net11.0","Release");
        var first=M13BuildTimeInventoryProjection.Build(provenance,witnesses,observations);
        var reversed=M13BuildTimeInventoryProjection.Build(provenance,witnesses.AsEnumerable().Reverse(),observations.AsEnumerable().Reverse());
        Need(first.SequenceEqual(reversed),"reversed aggregate");
        var culture=CultureInfo.CurrentCulture;var ui=CultureInfo.CurrentUICulture;
        try
        {
            foreach(var locale in new[]{"","fr-BE","tr-TR"})
            {
                CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo(locale);
                CultureInfo.CurrentUICulture=CultureInfo.CurrentCulture;
                Need(first.SequenceEqual(M13BuildTimeInventoryProjection.Build(provenance,witnesses,observations)),"culture aggregate");
            }
        }
        finally{CultureInfo.CurrentCulture=culture;CultureInfo.CurrentUICulture=ui;}
        using var aggregate=JsonDocument.Parse(first);
        var pr=aggregate.RootElement;
        Need(pr.GetProperty("schemaVersion").GetInt32()==1&&
            pr.GetProperty("kind").GetString()=="math-build-time-declaration-inventory"&&
            !pr.GetProperty("isComplete").GetBoolean()&&!pr.GetProperty("semanticUseAuthorized").GetBoolean()&&
            !pr.GetProperty("runtimeAdmission").GetBoolean()&&pr.GetProperty("assemblies").GetInt32()==names.Length&&
            pr.GetProperty("observations").GetInt32()==observations.Count,"fixture aggregate header");
        Need(pr.GetProperty("provenance").GetRawText()==JsonSerializer.Serialize(provenance),"fixture aggregate provenance");
        var entries=pr.GetProperty("entries").EnumerateArray().ToArray();
        var ordered=observations.OrderBy(x=>x.AssemblyName,StringComparer.Ordinal).ThenBy(x=>x.Visibility.ToString(),StringComparer.Ordinal).ToArray();
        Need(entries.Length==ordered.Length,"fixture aggregate roster");
        long rows=0;int forwarders=0;
        for(int i=0;i<ordered.Length;i++)
        {
            var item=ordered[i];var entry=entries[i];
            var inv=((DotNetApiAccountingOutcome.Success)item.Outcome).Inventory;
            Need(entry.GetProperty("assemblyName").GetString()==item.AssemblyName&&entry.GetProperty("policy").GetString()==item.Visibility.ToString()&&
                !entry.GetProperty("semanticUseAuthorized").GetBoolean()&&
                entry.GetProperty("witness").GetRawText()==JsonSerializer.Serialize(witnesses.Single(x=>x.Name==item.AssemblyName))&&
                entry.GetProperty("inventory").GetRawText()==JsonSerializer.Serialize(inv)&&
                !entry.GetProperty("inventory").GetProperty("IsComplete").GetBoolean(),"fixture exact inventory");
            rows+=inv.Rows.Count;forwarders+=inv.ExportedTypes.Count;
        }
        Need(rows>0&&(!signatures||forwarders>=2),"fixture physical rows/forwarders");
        void Refuse(string reason,Action action)
        {
            try{action();}
            catch(InvalidDataException e) when(e.Message=="M13 inventory projection: "+reason){return;}
            throw new InvalidDataException("M13 fixture projection: missing negative control "+reason);
        }
        Refuse("observation-roster",()=>M13BuildTimeInventoryProjection.Build(provenance,witnesses,observations.Skip(1)));
        Refuse("observation-roster",()=>M13BuildTimeInventoryProjection.Build(provenance,witnesses,observations.Skip(1).Append(observations[1])));
        Refuse("expected-roster",()=>M13BuildTimeInventoryProjection.Build(provenance,witnesses.Append(witnesses[0]),observations));
        var selected=observations[0];
        var selectedInv=((DotNetApiAccountingOutcome.Success)selected.Outcome).Inventory;
        IEnumerable<MathInventoryObservation> Replace(DotNetApiAccountingOutcome outcome)=>
            observations.Select(x=>ReferenceEquals(x,selected)?x with{Outcome=outcome}:x);
        Refuse("scope-drift",()=>M13BuildTimeInventoryProjection.Build(provenance,witnesses,
            Replace(new DotNetApiAccountingOutcome.Success(selectedInv with{SourceSha256=new string('0',64)}))));
        var malformed=DotNetAssemblyMetadataReader.ReadApiAccounting(new byte[]{1,2,3,4},limits,CancellationToken.None);
        Need(malformed is DotNetApiAccountingOutcome.Failure f&&f.Kind==DotNetApiAccountingFailureKind.InvalidDocument,"malformed fixture control");
        Refuse("hard-refusal",()=>M13BuildTimeInventoryProjection.Build(provenance,witnesses,Replace(malformed)));
        var budget=DotNetAssemblyMetadataReader.ReadApiAccounting(ReadBounded(binaryPaths[0]),limits with{MaximumSourceBytes=1},CancellationToken.None);
        Need(budget is DotNetApiAccountingOutcome.Failure b&&b.Kind==DotNetApiAccountingFailureKind.SourceLimitExceeded,"budget fixture control");
        Refuse("hard-refusal",()=>M13BuildTimeInventoryProjection.Build(provenance,witnesses,Replace(budget)));
        Need(hashes.All(x=>Hash(x.Key)==x.Value),"fixture provenance drift");
        var artifact=Path.Combine(output,"inventory.json");
        using(var stream=new FileStream(artifact,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(first);
        Need(Hash(artifact)==Sha(first),"fixture aggregate digest");
        Console.WriteLine("MATH-RS603-FIXTURE-CONTROLS|missing=refused|duplicate=refused|scopeDrift=refused|hardRefusal=refused|budgetRefusal=refused|reversed=identical|culture=identical|PASS");
        Console.WriteLine("MATH-RS603-FIXTURE-PROJECTION|fixture="+kind+"|assemblies="+names.Length+"|observations="+observations.Count+
            "|rows="+rows+"|forwarders="+forwarders+"|bytes="+first.Length+"|sha256="+Sha(first)+
            "|exactInventories=true|isComplete=false|semanticUseAuthorized=false|runtimeAdmission=false|PASS");
    }

    private static byte[] ReadBounded(string path)
    {
        Need(File.Exists(path)&&new FileInfo(path).Length is >0 and <=16_777_216,"fixture file budget");
        var bytes=File.ReadAllBytes(path);
        Need(bytes.Length is >0 and <=16_777_216,"fixture read budget");
        return bytes;
    }
    private static string Sha(byte[] bytes)=>Convert.ToHexStringLower(SHA256.HashData(bytes));
    private static string Hash(string path)
    {
        using var stream=File.OpenRead(path);
        return Convert.ToHexStringLower(SHA256.HashData(stream));
    }
    private static void Need(bool condition,string reason)
    {
        if(!condition)throw new InvalidDataException("M13 fixture projection: "+reason);
    }
}
