#:property PublishAot=false
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

if(args is ["--check-modernized-candidate-compatibility"])
{
    CheckModernizedCandidateCompatibility();
    return;
}
if(args is ["--check-retained-c03-compatibility"])
{
    CheckRetainedC03Compatibility();
    return;
}
if(args is ["--check-retained-kernel-compatibility"])
{
    CheckRetainedKernelCompatibility();
    return;
}
if(args is ["--check-retained-integrated-decoder-compatibility"])
{
    CheckRetainedIntegratedDecoderCompatibility();
    return;
}
if(args is ["--check-integrated-binary64-decoder"])
{
    CheckIntegratedBinary64Decoder();
    return;
}
if(args is ["--check-binary64-decode-forward-receipt"])
{
    var expected=CheckForwardOracleReceipt();
    Console.WriteLine("MATH-RS488-FORWARD-RECEIPT|markers="+expected.Length+"|PASS");
    return;
}
var irMode = args is ["--check-ir-replay"];
var streamingMode = args is ["--check-streaming-budget"];
var decodeCandidateMode = args is ["--check-binary64-decode-forward"];
var conversionMode = args is ["--check-binary64-conversion"] || decodeCandidateMode;
var linearMode = args is ["--check-linear-algebra-budget"];
var namingMode = args is ["--check-financial-naming-baseline"];
if (!irMode && !streamingMode && !conversionMode && !linearMode && !namingMode && args is not ["--check"]) throw new ArgumentException("Expected a supported compatibility check mode.");
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
var repo = Path.GetFullPath(".");
using var pinDoc = JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-pinned-assembly-evidence-rs440.json"));
using var currentDoc = JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-add-budget-evidence-rs458.json"));
var pin = pinDoc.RootElement;
var current = currentDoc.RootElement;
Need(Text(pin,"sourceCommit") == "155d0d9aa2c3b2237c5a2b30e44a504a710cc366" &&
    Text(pin,"workspace") == "build/artifacts/m12-rs440-f592afe88f61" &&
    Text(current,"sourceResultCommit") == "8eca0341521bdffc34f694eb7b8c5b22b4960f10" &&
    Text(current,"workspace") == "build/artifacts/m12-add-green-35cd48034ff9", "Evidence identity.");
var oldRoot = Path.Combine(repo,Text(pin,"workspace"));
var newRoot = Path.Combine(repo,Text(current,"workspace"));
var snapshot = Path.Combine(oldRoot,"source-snapshot.json");
var artifacts = new Dictionary<string,string>(StringComparer.Ordinal);
void Pin(string path,string hash)
{
    Need(Hash(path) == hash,"Artifact drift: "+path);
    artifacts.Add(path,hash);
}
Pin(snapshot,Text(pin,"sourceSnapshotSha256"));
Pin(Path.Combine(oldRoot,"assembly-identities.json"),Text(pin,"identityReportSha256"));
using var inputsDoc = JsonDocument.Parse(File.ReadAllText(snapshot));
var inputs = inputsDoc.RootElement.GetProperty("inputs").EnumerateObject()
    .ToDictionary(x=>x.Name,x=>x.Value.GetString()!,StringComparer.Ordinal);
Need(inputs.Count==294 && inputs.Keys.All(x=>!Path.IsPathRooted(x) && !x.Contains(':') &&
    !x.Contains('\\') && !x.Split('/').Any(p=>p is "" or "." or "..")),"Pinned input roster.");
var deltas = current.GetProperty("sourceDeltas").EnumerateArray().ToDictionary(x=>Text(x,"path"),StringComparer.Ordinal);
Need(deltas.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"src/projects/dw.quantities/ExactRationalBudget.cs",
    "tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"}),"Admitted delta roster.");
var oldRow = pin.GetProperty("assemblies").EnumerateArray().Single(x=>Text(x,"assemblyName")=="dw.quantities");
var oldDll = Path.Combine(oldRoot,Text(oldRow,"targetPath"));
var newDll = Path.Combine(newRoot,"build","artifacts","bin","dw.quantities","Release","net11.0","dw.quantities.dll");
var testDir = Path.Combine(newRoot,"build","artifacts","bin","dw.quantities.tests","Release","net11.0");
Pin(oldDll,Text(oldRow,"sha256"));
Pin(Path.Combine(oldRoot,"build","artifacts","obj","dw.quantities","project.assets.json"),Text(oldRow,"assetsSha256"));
Pin(newDll,Text(current,"dllSha256"));
Pin(Path.Combine(testDir,"dw.quantities.dll"),Text(current,"dllSha256"));
Pin(Path.Combine(testDir,"dw.quantities.tests.dll"),Text(current,"testDllSha256"));
Pin(Path.Combine(newRoot,"test-results","focused.trx"),Text(current,"trxSha256"));
string PinnedDependency(string name)
{
    var row=pin.GetProperty("assemblies").EnumerateArray().Single(x=>Text(x,"assemblyName")==name);
    var path=Path.Combine(oldRoot,Text(row,"targetPath"));
    Pin(path,Text(row,"sha256"));
    return path;
}
var irPath=(irMode||conversionMode||linearMode)?PinnedDependency("dw.tools.math.ir"):null;
var compositionPath=irMode?PinnedDependency("dw.tools.math.composition"):null;
var statisticsPath=streamingMode?PinnedDependency("dw.tools.math.statistics"):null;
var numericsPath=(conversionMode||linearMode)?PinnedDependency("dw.tools.math.numerics"):null;
var scientificPath=namingMode?PinnedDependency("dw.tools.math.scientific"):null;
Need(artifacts.Count==((irMode||conversionMode||linearMode)?10:(streamingMode||namingMode)?9:8) && Hash(oldDll)!=Hash(newDll),"Distinct qualified DLLs.");
void CheckInputs()
{
    foreach(var (path,oldHash) in inputs)
    {
        var newHash=oldHash;
        if(deltas.TryGetValue(path,out var delta))
        {
            Need(Text(delta,"oldSha256")==oldHash,"Delta baseline.");
            newHash=Text(delta,"currentSha256");
            Need(newHash!=oldHash,"Delta missing.");
        }
        Need(Hash(Path.Combine(oldRoot,path))==oldHash &&
            Hash(Path.Combine(repo,path))==newHash && Hash(Path.Combine(newRoot,path))==newHash,"Source drift: "+path);
    }
    Need(artifacts.All(x=>Hash(x.Key)==x.Value),"Artifact drift.");
}
CheckInputs();
if(decodeCandidateMode)
{
    // Reuse the original qualified forward oracle without changing its historical mode.
    using var candidateLedgerDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-binary64-decode-evidence-rs486.json"));
    var candidateLedger=candidateLedgerDoc.RootElement;
    Need(Text(candidateLedger,"sourceResultCommit")=="e5955f882094763542189765d32269a0b5fe0021" &&
        Text(candidateLedger,"workspace")=="build/artifacts/m12-binary64-decode-c3ea7bff5563" &&
        Text(candidateLedger,"reportSha256")=="22cedfef52c1329489f459592141955cfac760ef7de3a9aa07981e9b2e38b643" &&
        candidateLedger.GetProperty("eligible").GetBoolean() && candidateLedger.GetProperty("samples").GetInt32()==504 &&
        !candidateLedger.GetProperty("productionChanged").GetBoolean() && !candidateLedger.GetProperty("publication").GetBoolean(),
        "Exact eligible decoder ledger.");
    var candidateRoot=Path.Combine(repo,Text(candidateLedger,"workspace"));
    var experimentPath=Path.Combine(candidateRoot,"comparison-report.json");
    Pin(experimentPath,Text(candidateLedger,"reportSha256"));
    Need(new FileInfo(experimentPath).Length==candidateLedger.GetProperty("reportBytes").GetInt64(),"Experiment report size.");
    using var experimentDoc=JsonDocument.Parse(File.ReadAllText(experimentPath));
    var experiment=experimentDoc.RootElement;
    Need(experiment.GetProperty("eligible").GetBoolean() && experiment.GetProperty("auditEnabled").GetBoolean() &&
        experiment.GetProperty("lockedRestore").GetBoolean() && !experiment.GetProperty("productionChanged").GetBoolean() &&
        !experiment.GetProperty("publication").GetBoolean() && Text(experiment,"tfm")=="net11.0" &&
        Text(experiment,"configuration")=="Release" && Text(experiment,"experimentBaselineCommit")=="4de3381c91c393be74d2b7bea0f2d8ccf0ef2ac1",
        "Retained candidate scope.");
    const string decoder="src/projects/dw.quantities/ExactBinaryNumber.cs";
    var decoderInput=experiment.GetProperty("inputHashes").GetProperty(decoder).GetString()!;
    Need(decoderInput==Text(experiment,"baselineSourceSha256") && decoderInput!=Text(experiment,"candidateSourceSha256") &&
        Hash(Path.Combine(repo,decoder))==decoderInput,"Production decoder unchanged.");
    Pin(Path.Combine(candidateRoot,"baseline",decoder),decoderInput);
    Pin(Path.Combine(candidateRoot,"candidate",decoder),Text(experiment,"candidateSourceSha256"));

    var expected=CheckForwardOracleReceipt();

    var binaryHashes=experiment.GetProperty("binaryHashes");
    var baseHash=Text(binaryHashes.GetProperty("baseline"),"dw.quantities");
    var candidateHash=Text(binaryHashes.GetProperty("candidate"),"dw.quantities");
    Need(baseHash!=candidateHash,"Distinct experiment binaries.");
    foreach(var variant in new[]{"baseline","candidate"})
    {
        var hash=variant=="baseline"?baseHash:candidateHash;
        var dll=Path.Combine(candidateRoot,variant,"build","artifacts","bin","dw.quantities","Release","net11.0","dw.quantities.dll");
        var consumer=Path.Combine(candidateRoot,variant,"build","artifacts","bin","dw.tools.math.benchmarks","Release","net11.0","dw.quantities.dll");
        Pin(dll,hash);
        Pin(consumer,hash);
        var context=new AssemblyLoadContext("rs488-"+variant,isCollectible:true);
        try
        {
            var quantities=context.LoadFromAssemblyPath(dll);
            var ir=context.LoadFromAssemblyPath(irPath!);
            var numerics=context.LoadFromAssemblyPath(numericsPath!);
            Need(AssemblyLoadContext.GetLoadContext(quantities)==context && AssemblyLoadContext.GetLoadContext(ir)==context &&
                AssemblyLoadContext.GetLoadContext(numerics)==context && quantities.GetName().Name=="dw.quantities" &&
                quantities.FullName==AssemblyName.GetAssemblyName(newDll).FullName && Hash(quantities.Location)==hash &&
                Hash(ir.Location)==artifacts[irPath!] && Hash(numerics.Location)==artifacts[numericsPath!],
                "Exact isolated forward assembly bindings "+variant);
            using var capture=new StringWriter(CultureInfo.InvariantCulture);
            var saved=Console.Out;
            try
            {
                Console.SetOut(capture);
                Binary64Budget(numerics,ir,quantities);
            }
            finally { Console.SetOut(saved); }
            var observed=ForwardMarkerLines(capture.ToString());
            Need(observed.SequenceEqual(expected,StringComparer.Ordinal),"Exact forward oracle replay "+variant);
            var digest=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",observed))));
            Console.WriteLine("MATH-RS488-FORWARD|variant="+variant+"|quantitiesSha256="+hash+"|irSha256="+artifacts[irPath!]+
                "|numericsSha256="+artifacts[numericsPath!]+"|oracleSha256="+digest+"|markers="+observed.Length+"|finiteCases=20|typedRefusals=9|matrixCases=4|PASS");
        }
        finally { context.Unload(); }
    }
    CheckInputs();
    Console.WriteLine("MATH-RS488-FORWARD-QUALIFICATION|contexts=2|finiteCasesPerBuild=20|typedRefusalsPerBuild=9|matrixCasesPerBuild=4|exactMarkerParity=true|inputs=294|deltas=2|artifacts="+artifacts.Count+"|rebuild=false|productionChanged=false|publication=false|PASS");
    return;
}
var oldContext = new AssemblyLoadContext("rs440",isCollectible:true);
var newContext = new AssemblyLoadContext("rs458",isCollectible:true);
var oldAssembly = oldContext.LoadFromAssemblyPath(oldDll);
var newAssembly = newContext.LoadFromAssemblyPath(newDll);
Need(oldAssembly.FullName==newAssembly.FullName && oldAssembly.GetName().Name=="dw.quantities" &&
    AssemblyLoadContext.GetLoadContext(oldAssembly)==oldContext &&
    AssemblyLoadContext.GetLoadContext(newAssembly)==newContext &&
    Hash(oldAssembly.Location)==Text(oldRow,"sha256") && Hash(newAssembly.Location)==Text(current,"dllSha256"),"Loaded identities.");
if(namingMode)
{
    var scientific=newContext.LoadFromAssemblyPath(scientificPath!);
    Need(AssemblyLoadContext.GetLoadContext(scientific)==newContext && Hash(scientific.Location)==artifacts[scientificPath!],"Pinned Scientific identity.");
    FinancialNamingBaseline(scientific);
    CheckInputs();
    oldContext.Unload();
    newContext.Unload();
    Console.WriteLine("MATH-RS465-FINANCIAL-NAMING|legacyTypes=2|methods=4|constants=10|candidateNamesAbsent=2|successes=4|refusals=4|cancellations=4|discoveryIds=4|inputs=294|deltas=2|artifacts=9|rebuild=false|publication=false|PASS");
    return;
}
if(linearMode)
{
    var ir=newContext.LoadFromAssemblyPath(irPath!);
    var numerics=newContext.LoadFromAssemblyPath(numericsPath!);
    Need(AssemblyLoadContext.GetLoadContext(ir)==newContext && AssemblyLoadContext.GetLoadContext(numerics)==newContext &&
        Hash(ir.Location)==artifacts[irPath!] && Hash(numerics.Location)==artifacts[numericsPath!],"Pinned linear algebra dependencies.");
    LinearAlgebraBudget(numerics);
    CheckInputs();
    oldContext.Unload();
    newContext.Unload();
    Console.WriteLine("MATH-RS463-LINEAR-BUDGET|solveCases=6|luCases=6|qrCases=6|spectrumCases=3|typedRefusals=8|exceptionRefusals=3|thresholdControls=2|inputs=294|deltas=2|artifacts=10|rebuild=false|publication=false|PASS");
    return;
}
if(conversionMode)
{
    var ir=newContext.LoadFromAssemblyPath(irPath!);
    var numerics=newContext.LoadFromAssemblyPath(numericsPath!);
    Need(AssemblyLoadContext.GetLoadContext(ir)==newContext && AssemblyLoadContext.GetLoadContext(numerics)==newContext &&
        Hash(ir.Location)==artifacts[irPath!] && Hash(numerics.Location)==artifacts[numericsPath!],"Pinned conversion dependencies.");
    Binary64Budget(numerics,ir,newAssembly);
    CheckInputs();
    oldContext.Unload();
    newContext.Unload();
    Console.WriteLine("MATH-RS462-BINARY64-BUDGET|finiteCases=20|typedRefusals=9|matrixCases=4|inputs=294|deltas=2|artifacts=10|rebuild=false|publication=false|PASS");
    return;
}
if(streamingMode)
{
    var statistics=newContext.LoadFromAssemblyPath(statisticsPath!);
    Need(AssemblyLoadContext.GetLoadContext(statistics)==newContext &&
        Hash(statistics.Location)==artifacts[statisticsPath!],"Pinned Statistics identity.");
    StreamingBudget(statistics);
    CheckInputs();
    oldContext.Unload();
    newContext.Unload();
    Console.WriteLine("MATH-RS461-STREAMING-BUDGET|sequences=9|observations=2313|errorChecks=27|checkpointComparisons=9|addRefusals=6|constructorRefusals=2|inputs=294|deltas=2|artifacts=9|rebuild=false|publication=false|PASS");
    return;
}
if(irMode)
{
    string[] Observe(AssemblyLoadContext context,Assembly quantities)
    {
        var ir=context.LoadFromAssemblyPath(irPath!);
        var composition=context.LoadFromAssemblyPath(compositionPath!);
        Need(AssemblyLoadContext.GetLoadContext(ir)==context && AssemblyLoadContext.GetLoadContext(composition)==context &&
            Hash(ir.Location)==artifacts[irPath!] && Hash(composition.Location)==artifacts[compositionPath!],"Pinned dependency identity.");
        var scalar=ir.GetType("Dw.Tools.Math.Ir.IrExactScalar",throwOnError:true)!;
        Need(scalar.GetProperty("Value")!.PropertyType.Assembly==quantities,"IR dependency binding.");
        var step=composition.GetType("Dw.Tools.Math.Composition.ExactPipelineStep",throwOnError:true)!;
        Need(step.GetProperty("Amount")!.PropertyType.Assembly==quantities,"Composition dependency binding.");
        return IrReplay(ir,composition,quantities);
    }
    var oldGoldens=Observe(oldContext,oldAssembly);
    var newGoldens=Observe(newContext,newAssembly);
    Need(oldGoldens.SequenceEqual(newGoldens,StringComparer.Ordinal),"Cross-context golden differences.");
    foreach(var marker in oldGoldens) Console.WriteLine(marker);
    CheckInputs();
    oldContext.Unload();
    newContext.Unload();
    Console.WriteLine("MATH-RS460-IR-REPLAY|contexts=2|irFixtures=5|irRefusals=3|replayKeys=3|cacheHit=true|inputs=294|deltas=2|artifacts=10|differences=0|rebuild=false|publication=false|PASS");
    return;
}
var oldSurface = Surface(oldAssembly);
var newSurface = Surface(newAssembly);
Need(oldSurface.Length>0 && newSurface.Length>0,"Empty exported surface.");
if (!oldSurface.SequenceEqual(newSurface,StringComparer.Ordinal))
{
    foreach(var entry in oldSurface.Except(newSurface,StringComparer.Ordinal)) Console.WriteLine("REMOVED "+entry);
    foreach(var entry in newSurface.Except(oldSurface,StringComparer.Ordinal)) Console.WriteLine("ADDED "+entry);
    throw new InvalidDataException("Bounded public/protected signature mismatch.");
}
var surfaceHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",oldSurface))));
Console.WriteLine("MATH-RS459-QUANTITIES-SURFACE|types="+oldAssembly.GetExportedTypes().Length+"|entries="+oldSurface.Length+"|sha256="+surfaceHash+"|differences=0|completeApi=false|PASS");
var oldReplay = Replay(oldAssembly);
var newReplay = Replay(newAssembly);
Need(oldReplay.SequenceEqual(newReplay,StringComparer.Ordinal),"Exact replay mismatch.");
var replayHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",oldReplay))));
CheckInputs();
oldContext.Unload();
newContext.Unload();
Console.WriteLine("MATH-RS459-EXACT-REPLAY|cases="+oldReplay.Length+"|sha256="+replayHash+"|oracle=true|inputs=294|deltas=2|artifacts=8|rebuild=false|publication=false|PASS");

static void CheckRetainedIntegratedDecoderCompatibility()
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    CultureInfo.CurrentUICulture=CultureInfo.InvariantCulture;
    var repo=Path.GetFullPath(".");
    var oldRoot=Path.Combine(repo,"build","artifacts","m12-rs440-f592afe88f61");
    var newRoot=Path.Combine(repo,"build","artifacts","m12-decoder-integration-903b20459323");
    string Built(string root,string name)=>Path.Combine(root,"build","artifacts","bin",name,"Release","net11.0",name+".dll");
    var artifacts=new Dictionary<string,string>(StringComparer.Ordinal);
    string Pin(string path,string digest)
    {
        Need(Hash(path)==digest,"Retained assembly identity "+path);
        artifacts.Add(path,digest);
        return path;
    }
    var oldDll=Pin(Built(oldRoot,"dw.quantities"),"7dcbe41c68ac6829b47bcfdd665b1953043c90a3e2cddc40cc32f582276e4c48");
    var newDll=Pin(Built(newRoot,"dw.quantities"),"ebbf391ed1de551d95be0cb1bc79aa8b01712cce7a8d10dd52019f4353183094");
    var irDll=Pin(Built(newRoot,"dw.tools.math.ir"),"51e138c0bd39a483a5ac7cf061a564042d637a47f465b53dc296cdd314fb96b4");
    var numericsDll=Pin(Built(newRoot,"dw.tools.math.numerics"),"f8c65b8b9a267d8f67b28094f965189e34b8496517e46e88762712ddd65de0af");
    string Digest(string[] rows)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",rows))));
    var oldContext=new AssemblyLoadContext("rs492-baseline",isCollectible:true);
    var newContext=new AssemblyLoadContext("rs492-integrated",isCollectible:true);
    try
    {
        var oldAssembly=oldContext.LoadFromAssemblyPath(oldDll);
        var newAssembly=newContext.LoadFromAssemblyPath(newDll);
        var ir=newContext.LoadFromAssemblyPath(irDll);
        var numerics=newContext.LoadFromAssemblyPath(numericsDll);
        Need(oldAssembly.FullName==newAssembly.FullName && oldAssembly.GetName().Name=="dw.quantities" &&
            AssemblyLoadContext.GetLoadContext(oldAssembly)==oldContext &&
            AssemblyLoadContext.GetLoadContext(newAssembly)==newContext &&
            AssemblyLoadContext.GetLoadContext(ir)==newContext &&
            AssemblyLoadContext.GetLoadContext(numerics)==newContext &&
            new[]{oldAssembly,newAssembly,ir,numerics}.All(x=>artifacts.TryGetValue(x.Location,out var hash) && Hash(x.Location)==hash),
            "Loaded retained identities.");
        var oldSurface=Surface(oldAssembly);
        var newSurface=Surface(newAssembly);
        var surfaceHash=Digest(oldSurface);
        Need(oldAssembly.GetExportedTypes().Length==19 && newAssembly.GetExportedTypes().Length==19 &&
            oldSurface.Length==225 && oldSurface.SequenceEqual(newSurface,StringComparer.Ordinal) &&
            surfaceHash=="45f237b95101a51db076224d8c75daecada0774165e74a2e8cfac9efc120a778","Historical scoped surface parity.");
        var oldReplay=Replay(oldAssembly);
        var newReplay=Replay(newAssembly);
        var replayHash=Digest(oldReplay);
        Need(oldReplay.Length==8 && oldReplay.SequenceEqual(newReplay,StringComparer.Ordinal) &&
            replayHash=="76d152517e272a9c0b48a1caa61d40fcf4c5fb14c4fd2bf95f6c6d09b8a55b47","Historical exact replay parity.");
        var expected=CheckForwardOracleReceipt();
        using var capture=new StringWriter(CultureInfo.InvariantCulture);
        var saved=Console.Out;
        try{Console.SetOut(capture);Binary64Budget(numerics,ir,newAssembly);}
        finally{Console.SetOut(saved);}
        var observed=ForwardMarkerLines(capture.ToString());
        var oracleHash=Digest(observed);
        Need(observed.SequenceEqual(expected,StringComparer.Ordinal) && observed.Length==30 &&
            oracleHash=="f40bb537178a4981106f32ee259a1f7a3bb83272b1c916aff901a307d03c9b06","Retained integrated forward oracle.");
        Need(artifacts.All(x=>Hash(x.Key)==x.Value),"Retained assembly drift.");
        Console.WriteLine("MATH-RS492-RETAINED-DECODER-COMPATIBILITY|contexts=2|types=19|surfaceEntries=225|surfaceSha256="+surfaceHash+
            "|exactReplayCases=8|replaySha256="+replayHash+"|forwardMarkers=30|oracleSha256="+oracleHash+
            "|differences=0|completeApi=false|rebuild=false|publication=false|PASS");
    }
    finally{oldContext.Unload();newContext.Unload();}
}

static void CheckIntegratedBinary64Decoder()
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    CultureInfo.CurrentUICulture=CultureInfo.InvariantCulture;
    const string decoder="src/projects/dw.quantities/ExactBinaryNumber.cs";
    const string testPath="tests/projects/dw.quantities.tests/M12Binary64DecodeIntegrationTests.cs";
    var repo=Path.GetFullPath(".");
    string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    using var pinDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-pinned-assembly-evidence-rs440.json"));
    using var priorDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-add-budget-evidence-rs458.json"));
    using var ledgerDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-binary64-decode-evidence-rs486.json"));
    var pin=pinDoc.RootElement;
    var prior=priorDoc.RootElement;
    var ledger=ledgerDoc.RootElement;
    Need(Text(pin,"sourceCommit")=="155d0d9aa2c3b2237c5a2b30e44a504a710cc366" &&
        Text(prior,"sourceResultCommit")=="8eca0341521bdffc34f694eb7b8c5b22b4960f10" &&
        Text(ledger,"sourceResultCommit")=="e5955f882094763542189765d32269a0b5fe0021" &&
        ledger.GetProperty("eligible").GetBoolean() &&
        Text(ledger,"reportSha256")=="22cedfef52c1329489f459592141955cfac760ef7de3a9aa07981e9b2e38b643",
        "Pinned integration evidence.");
    var oldRoot=Path.Combine(repo,Text(pin,"workspace"));
    var priorRoot=Path.Combine(repo,Text(prior,"workspace"));
    var experimentRoot=Path.Combine(repo,Text(ledger,"workspace"));
    var historical=new Dictionary<string,string>(StringComparer.Ordinal);
    void Pin(string path,string digest)
    {
        Need(Hash(path)==digest,"Retained artifact drift: "+path);
        historical.Add(path,digest);
    }
    var snapshot=Path.Combine(oldRoot,"source-snapshot.json");
    Pin(snapshot,Text(pin,"sourceSnapshotSha256"));
    Pin(Path.Combine(oldRoot,"assembly-identities.json"),Text(pin,"identityReportSha256"));
    var reportPath=Path.Combine(experimentRoot,"comparison-report.json");
    Pin(reportPath,Text(ledger,"reportSha256"));
    using var snapshotDoc=JsonDocument.Parse(File.ReadAllText(snapshot));
    using var experimentDoc=JsonDocument.Parse(File.ReadAllText(reportPath));
    var experiment=experimentDoc.RootElement;
    var inputs=snapshotDoc.RootElement.GetProperty("inputs").EnumerateObject()
        .ToDictionary(x=>x.Name,x=>x.Value.GetString()!,StringComparer.Ordinal);
    Need(inputs.Count==294 && inputs.Keys.All(x=>!Path.IsPathRooted(x) && !x.Contains('\\') &&
        !x.Contains(':') && !x.Split('/').Any(p=>p is "" or "." or "..")),"Pinned input roster.");
    var deltas=prior.GetProperty("sourceDeltas").EnumerateArray().ToDictionary(x=>Text(x,"path"),StringComparer.Ordinal);
    Need(deltas.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"src/projects/dw.quantities/ExactRationalBudget.cs",
        "tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"}) &&
        deltas.All(x=>Text(x.Value,"oldSha256")==inputs[x.Key]),"Previously admitted deltas.");
    Need(experiment.GetProperty("eligible").GetBoolean() &&
        Text(experiment,"baselineSourceSha256")==inputs[decoder] &&
        Text(experiment,"candidateSourceSha256")!=inputs[decoder],"Exact decoder source lineage.");
    var candidateSource=Path.Combine(experimentRoot,"candidate",decoder);
    Pin(Path.Combine(experimentRoot,"baseline",decoder),inputs[decoder]);
    Pin(candidateSource,Text(experiment,"candidateSourceSha256"));
    Need(Normalize(File.ReadAllText(Path.Combine(repo,decoder)))==Normalize(File.ReadAllText(candidateSource)),
        "Current decoder differs from the exact retained candidate.");
    foreach(var variant in new[]{"baseline","candidate"})
    {
        var digest=Text(experiment.GetProperty("binaryHashes").GetProperty(variant),"dw.quantities");
        Pin(Path.Combine(experimentRoot,variant,"build","artifacts","bin","dw.quantities","Release","net11.0","dw.quantities.dll"),digest);
        Pin(Path.Combine(experimentRoot,variant,"build","artifacts","bin","dw.tools.math.benchmarks","Release","net11.0","dw.quantities.dll"),digest);
    }
    using var forwardDoc=JsonDocument.Parse(File.ReadAllText(".aura/workflow/reports/RS488/attempt-001.json"));
    var forward=forwardDoc.RootElement;
    var validation=forward.GetProperty("validations").EnumerateArray().Single(x=>Text(x,"Id")=="math-rs488-binary64-forward-qualified");
    var expected=CheckForwardOracleReceipt();
    var oracleHash=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",expected))));
    var candidateHash=Text(experiment.GetProperty("binaryHashes").GetProperty("candidate"),"dw.quantities");
    var baselineHash=Text(experiment.GetProperty("binaryHashes").GetProperty("baseline"),"dw.quantities");
    Need(Text(forward,"runId")=="RS488" && Text(forward,"outcome")=="succeeded" &&
        validation.GetProperty("ExitCode").GetInt32()==0 && new[]{("baseline",baselineHash),("candidate",candidateHash)}.All(x=>
        Text(validation,"StandardOutput").Split('\n').Any(line=>line.StartsWith("MATH-RS488-FORWARD|variant="+x.Item1+
            "|quantitiesSha256="+x.Item2+"|",StringComparison.Ordinal) && line.Contains("|oracleSha256="+oracleHash+
            "|markers=30|finiteCases=20|typedRefusals=9|matrixCases=4|PASS",StringComparison.Ordinal))),
        "Qualified exact candidate and oracle identity.");

    var currentHashes=new Dictionary<string,string>(StringComparer.Ordinal);
    foreach(var (path,digest) in inputs)
    {
        var priorHash=deltas.TryGetValue(path,out var delta)?Text(delta,"currentSha256"):digest;
        Need(Hash(Path.Combine(oldRoot,path))==digest && Hash(Path.Combine(priorRoot,path))==priorHash,"Historical input drift: "+path);
        var actual=Hash(Path.Combine(repo,path));
        if(path!=decoder) Need(actual==priorHash,"Unadmitted current input delta: "+path);
        else Need(actual!=priorHash,"Decoder integration missing.");
        currentHashes.Add(path,actual);
    }
    Need(!currentHashes.ContainsKey(testPath),"New test must not rewrite the historical roster.");
    currentHashes.Add(testPath,Hash(Path.Combine(repo,testPath)));
    string[] projectRoots=["src/projects/dw.quantities","src/projects/dw.quantities.standard",
        "src/projects/dw.quantities.expression","src/projects/dw.tools.math.ir",
        "src/projects/dw.tools.math.numerics","tests/projects/dw.quantities.tests"];
    foreach(var projectRoot in projectRoots)
    {
        var actual=Directory.EnumerateFiles(Path.Combine(repo,projectRoot),"*",SearchOption.AllDirectories)
            .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||
                Path.GetFileName(x)=="packages.lock.json")
            .Select(x=>Path.GetRelativePath(repo,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
        Need(actual.SetEquals(currentHashes.Keys.Where(x=>x.StartsWith(projectRoot+"/",StringComparison.Ordinal))),
            "Current project roster is not fully copied: "+projectRoot);
    }
    var root=Path.Combine(repo,"build","artifacts","m12-decoder-integration-"+Guid.NewGuid().ToString("N")[..12]);
    Directory.CreateDirectory(root);
    foreach(var (path,digest) in currentHashes)
    {
        var copy=Path.Combine(root,path);
        Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
        File.Copy(Path.Combine(repo,path),copy,overwrite:false);
        Need(Hash(copy)==digest,"Current isolated copy drift: "+path);
    }
    File.WriteAllText(Path.Combine(root,"Directory.Build.targets"),"<Project />\n");
    var sdk=RunDecoderBuild(root,30000,"--version").Trim();
    Need(sdk=="11.0.100","SDK pin.");
    var quantitiesProject=Path.Combine(root,"tests","projects","dw.quantities.tests","dw.quantities.tests.csproj");
    var numericsProject=Path.Combine(root,"src","projects","dw.tools.math.numerics","dw.tools.math.numerics.csproj");
    foreach(var project in new[]{quantitiesProject,numericsProject})
    {
        _=RunDecoderBuild(root,180000,"restore",project,"--locked-mode","--configfile",Path.Combine(root,"NuGet.config"),
            "--packages",Path.Combine(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
        _=RunDecoderBuild(root,180000,"build",project,"-c","Release","--no-restore","-warnaserror");
    }
    string[] classes=["M12Binary64DecodeIntegrationTests","M1W01C01BoundaryTests","M1W01C01BudgetTests"];
    var filter=string.Join("|",classes.Select(x=>"FullyQualifiedName~"+x+"."));
    var results=Path.Combine(root,"test-results");
    Directory.CreateDirectory(results);
    _=RunDecoderBuild(root,180000,"test",quantitiesProject,"-c","Release","--no-build","--no-restore","--filter",filter,
        "--results-directory",results,"--logger","trx;LogFileName=focused.trx");
    var trxPath=Path.Combine(results,"focused.trx");
    Need(new FileInfo(trxPath).Length is >0 and <=8388608,"TRX size.");
    using var xmlReader=XmlReader.Create(trxPath,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=16777216});
    var trx=XDocument.Load(xmlReader);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
    var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var tested=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).ToArray();
    Need((int?)counters.Attribute("total")==16 && (int?)counters.Attribute("executed")==16 &&
        (int?)counters.Attribute("passed")==16 && (int?)counters.Attribute("failed")==0 &&
        outcomes.Length==16 && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
        tested.Select(x=>((string)x.Attribute("className")!).Split('.').Last()).ToHashSet(StringComparer.Ordinal).SetEquals(classes) &&
        tested.Where(x=>((string)x.Attribute("className")!).EndsWith(".M12Binary64DecodeIntegrationTests",StringComparison.Ordinal))
            .Select(x=>(string)x.Attribute("name")!).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"SignedZerosRemainCanonical",
                "FiniteDyadicsAndBoundariesRemainExact","NonfiniteInputsRemainTypedRefusals"}),"Focused test roster.");
    string Built(string name)=>Path.Combine(root,"build","artifacts","bin",name,"Release","net11.0",name+".dll");
    var qdll=Built("dw.quantities");
    var irdll=Built("dw.tools.math.ir");
    var ndll=Built("dw.tools.math.numerics");
    var tdll=Built("dw.quantities.tests");
    var qhash=Hash(qdll);
    var irhash=Hash(irdll);
    var nhash=Hash(ndll);
    var thash=Hash(tdll);
    var trxhash=Hash(trxPath);
    Need(Hash(Path.Combine(Path.GetDirectoryName(tdll)!,"dw.quantities.dll"))==qhash &&
        Hash(Path.Combine(Path.GetDirectoryName(ndll)!,"dw.quantities.dll"))==qhash &&
        Hash(Path.Combine(Path.GetDirectoryName(ndll)!,"dw.tools.math.ir.dll"))==irhash,"Fresh consumer assembly copies.");
    var context=new AssemblyLoadContext("rs489-integrated",isCollectible:true);
    try
    {
        var quantities=context.LoadFromAssemblyPath(qdll);
        var ir=context.LoadFromAssemblyPath(irdll);
        var numerics=context.LoadFromAssemblyPath(ndll);
        Need(AssemblyLoadContext.GetLoadContext(quantities)==context && AssemblyLoadContext.GetLoadContext(ir)==context &&
            AssemblyLoadContext.GetLoadContext(numerics)==context &&
            Hash(quantities.Location)==qhash && Hash(ir.Location)==irhash && Hash(numerics.Location)==nhash,
            "Fresh isolated assembly identities.");
        using var capture=new StringWriter(CultureInfo.InvariantCulture);
        var saved=Console.Out;
        try{Console.SetOut(capture);Binary64Budget(numerics,ir,quantities);}
        finally{Console.SetOut(saved);}
        Need(ForwardMarkerLines(capture.ToString()).SequenceEqual(expected,StringComparer.Ordinal),"Fresh forward oracle parity.");
    }
    finally{context.Unload();}
    Need(inputs.All(x=>Hash(Path.Combine(oldRoot,x.Key))==x.Value) &&
        inputs.All(x=>Hash(Path.Combine(priorRoot,x.Key))==(deltas.TryGetValue(x.Key,out var delta)?Text(delta,"currentSha256"):x.Value)) &&
        historical.All(x=>Hash(x.Key)==x.Value) &&
        currentHashes.All(x=>Hash(Path.Combine(repo,x.Key))==x.Value && Hash(Path.Combine(root,x.Key))==x.Value) &&
        Hash(qdll)==qhash && Hash(irdll)==irhash && Hash(ndll)==nhash && Hash(tdll)==thash && Hash(trxPath)==trxhash,
        "Historical, current or fresh artifact drift.");
    Console.WriteLine("MATH-RS489-INTEGRATED-DECODER|workspace="+Path.GetRelativePath(repo,root).Replace('\\','/')+
        "|sourceSha256="+currentHashes[decoder]+"|candidateSourceSha256="+Text(experiment,"candidateSourceSha256")+
        "|testSourceSha256="+currentHashes[testPath]+"|quantitiesSha256="+qhash+"|irSha256="+irhash+"|numericsSha256="+nhash+
        "|testDllSha256="+thash+"|trxSha256="+trxhash+"|oracleSha256="+oracleHash+
        "|historicalInputs=294|currentInputs=295|priorDeltas=2|decoderDelta=1|newTestFiles=1|focusedPassed=16|forwardMarkers=30|lockedRestore=true|audit=true|publication=false|PASS");
}

static string RunDecoderBuild(string root,int timeout,params string[] arguments)
{
    var info=new ProcessStartInfo("dotnet"){WorkingDirectory=root,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
    info.Environment["NUGET_PACKAGES"]=Path.Combine(root,"packages");
    info.Environment["NUGET_HTTP_CACHE_PATH"]=Path.Combine(root,"http-cache");
    info.Environment["NUGET_PLUGINS_CACHE_PATH"]=Path.Combine(root,"plugins-cache");
    foreach(var argument in arguments)info.ArgumentList.Add(argument);
    using var process=Process.Start(info)??throw new InvalidOperationException("dotnet unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(timeout))
    {
        process.Kill(entireProcessTree:true);
        throw new TimeoutException("dotnet "+arguments[0]);
    }
    var output=stdout.GetAwaiter().GetResult();
    var errors=stderr.GetAwaiter().GetResult();
    Need(output.Length<=1048576 && errors.Length<=1048576,"Process output budget.");
    if(process.ExitCode!=0)throw new InvalidDataException("dotnet failed: "+arguments[0]+"\n"+output+"\n"+errors);
    if(arguments[0]!="--version")Console.WriteLine(output);
    if(!string.IsNullOrWhiteSpace(errors))Console.WriteLine(errors);
    return output;
}

static string[] ForwardMarkerLines(string output)=>output.Split('\n').Select(x=>x.TrimEnd('\r'))
    .Where(x=>x.StartsWith("MATH-RS462-",StringComparison.Ordinal)).ToArray();

static string[] CheckForwardOracleReceipt()
{
    using var forwardLedgerDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-binary64-conversion-evidence-rs462.json"));
    var forwardLedger=forwardLedgerDoc.RootElement;
    Need(Text(forwardLedger,"sourceResultCommit")=="59a75a12cd74a18a6ff78d2e0d9e28cff1688f3e" &&
        Text(forwardLedger,"reportPath")==".aura/workflow/reports/RS462/attempt-001.json" &&
        Text(forwardLedger,"validationId")=="math-rs462-binary64-conversion-budget-focused" &&
        forwardLedger.GetProperty("finiteCases").GetInt32()==20 &&
        forwardLedger.GetProperty("typedRefusals").GetInt32()==9 && forwardLedger.GetProperty("matrixCases").GetInt32()==4,
        "Historical forward oracle identity.");
    using var forwardReportDoc=JsonDocument.Parse(File.ReadAllText(Text(forwardLedger,"reportPath")));
    var forwardReport=forwardReportDoc.RootElement;
    Need(Text(forwardReport,"runId")=="RS462" && Text(forwardReport,"outcome")=="succeeded" &&
        forwardReport.GetProperty("attempt").GetInt32()==1 &&
        forwardReport.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean(),
        "Historical forward receipt.");
    var priorValidation=forwardReport.GetProperty("validations").EnumerateArray()
        .Single(x=>Text(x,"Id")==Text(forwardLedger,"validationId"));
    var expectedAll=forwardLedger.GetProperty("markers").EnumerateArray().Select(x=>x.GetString()!).ToArray();
    Need(priorValidation.GetProperty("ExitCode").GetInt32()==0 &&
        ForwardMarkerLines(Text(priorValidation,"StandardOutput")).SequenceEqual(expectedAll,StringComparer.Ordinal) &&
        expectedAll.Length==31 && expectedAll[^1].StartsWith("MATH-RS462-BINARY64-BUDGET|",StringComparison.Ordinal),
        "Immutable historical oracle projection.");
    var expected=expectedAll[..^1];
    Need(expected.Count(x=>x.StartsWith("MATH-RS462-SCALAR|",StringComparison.Ordinal))==20 &&
        expected.Count(x=>x.StartsWith("MATH-RS462-REFUSAL|",StringComparison.Ordinal))==9 &&
        expected.Count(x=>x.StartsWith("MATH-RS462-MATRIX|",StringComparison.Ordinal))==1,"Forward marker roster.");
    return expected;
}

static bool Visible(MethodBase method)=>method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly;
static bool VisibleField(FieldInfo field)=>field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly;
static string[] Surface(Assembly assembly)
{
    const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance|BindingFlags.DeclaredOnly;
    var result=new List<string>();
    foreach(var type in assembly.GetExportedTypes())
    {
        var prefix=type.FullName ?? throw new InvalidDataException("Unnamed exported type.");
        result.Add(prefix+"|type|"+type.Attributes+"|"+type.BaseType+"|"+string.Join(",",type.GetInterfaces().Select(x=>x.ToString()).Order(StringComparer.Ordinal)));
        foreach(var method in type.GetMethods(flags).Where(Visible))
            result.Add(prefix+"|method|"+method.Attributes+"|"+method+"|"+Parameters(method.GetParameters()));
        foreach(var ctor in type.GetConstructors(flags).Where(Visible))
            result.Add(prefix+"|constructor|"+ctor.Attributes+"|"+ctor+"|"+Parameters(ctor.GetParameters()));
        foreach(var field in type.GetFields(flags).Where(VisibleField))
            result.Add(prefix+"|field|"+field.Attributes+"|"+field+(field.IsLiteral?"|"+Convert.ToString(field.GetRawConstantValue(),CultureInfo.InvariantCulture):""));
        foreach(var property in type.GetProperties(flags).Where(x=>x.GetAccessors(true).Any(Visible)))
            result.Add(prefix+"|property|"+property.Attributes+"|"+property+"|"+Parameters(property.GetIndexParameters()));
        foreach(var evt in type.GetEvents(flags).Where(x=>(x.AddMethod is { } a && Visible(a)) || (x.RemoveMethod is { } d && Visible(d))))
            result.Add(prefix+"|event|"+evt.Attributes+"|"+evt);
    }
    return result.Order(StringComparer.Ordinal).ToArray();
}
static string Parameters(ParameterInfo[] parameters)=>string.Join(";",parameters.Select(x=>x.Position+":"+x.Name+":"+x.ParameterType+":"+x.Attributes+
    (x.HasDefaultValue?":"+Convert.ToString(x.RawDefaultValue,CultureInfo.InvariantCulture):"")));
static string[] Replay(Assembly assembly)
{
    var type=assembly.GetType("dw.quantities.ExactRational",throwOnError:true)!;
    var ctor=type.GetConstructor(new[]{typeof(BigInteger),typeof(BigInteger)}) ?? throw new InvalidDataException("Constructor missing.");
    var numerator=type.GetProperty("Numerator") ?? throw new InvalidDataException("Numerator missing.");
    var denominator=type.GetProperty("Denominator") ?? throw new InvalidDataException("Denominator missing.");
    var result=new List<string>();
    object Q(int n,int d)=>ctor.Invoke(new object[]{new BigInteger(n),new BigInteger(d)});
    void Case(string name,object value,int n,int d)
    {
        Need((BigInteger)numerator.GetValue(value)! ==new BigInteger(n) &&
            (BigInteger)denominator.GetValue(value)! ==new BigInteger(d),"Exact oracle: "+name);
        result.Add(name+"="+n+"/"+d);
    }
    object Op(string name,object a,object b)=>(type.GetMethod(name,new[]{type,type}) ??
        throw new InvalidDataException("Missing operator "+name)).Invoke(null,new[]{a,b})!;
    Case("normalize",Q(6,-8),-3,4);
    Case("zero",Activator.CreateInstance(type)!,0,1);
    Case("add",Op("op_Addition",Q(1,7),Q(1,5)),12,35);
    Case("cancel",Op("op_Addition",Q(1,7),Q(-1,7)),0,1);
    Case("multiply",Op("op_Multiply",Q(1,7),Q(1,7)),1,49);
    Case("subtract",Op("op_Subtraction",Q(5,6),Q(1,4)),7,12);
    Case("divide",Op("op_Division",Q(-2,3),Q(4,5)),-5,6);
    try { _=Op("op_Division",Q(1,1),Q(0,1)); }
    catch(TargetInvocationException error) when(error.InnerException?.GetType()==typeof(DivideByZeroException))
    { result.Add("divide-zero=DivideByZeroException"); return result.ToArray(); }
    throw new InvalidDataException("Division by zero did not refuse.");
}
static string[] IrReplay(Assembly ir,Assembly composition,Assembly quantities)
{
    var results=new List<string>();
    Type Ir(string name)=>ir.GetType("Dw.Tools.Math.Ir."+name,throwOnError:true)!;
    Type Co(string name)=>composition.GetType("Dw.Tools.Math.Composition."+name,throwOnError:true)!;
    Type Qu(string name)=>quantities.GetType("dw.quantities."+name,throwOnError:true)!;
    static object Invoke(MethodInfo method,params object?[] args)=>method.Invoke(null,args) ?? throw new InvalidDataException("Null invocation: "+method.Name);
    static MethodInfo Method(Type type,string name,params Type[] parameters)=>type.GetMethod(name,parameters) ?? throw new InvalidDataException("Missing "+type.Name+"."+name);
    static object Property(object instance,string name)=>instance.GetType().GetProperty(name)?.GetValue(instance) ?? throw new InvalidDataException("Missing "+name);
    var nodeType=Ir("IrNode");
    var decode=Method(Ir("IrCanonicalJsonCodec"),"Decode",typeof(string));
    var encode=Method(Ir("IrCanonicalJsonCodec"),"Encode",nodeType);
    var semantic=Method(Ir("IrCanonicalHashes"),"SemanticStructuralSha256",nodeType);
    var presentation=Method(Ir("IrCanonicalHashes"),"PresentationSha256",nodeType);
    (string Name,string Json,string Semantic,string Presentation)[] goldens=[
        ("rational","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"-3\",\"denominator\":\"4\"}}","be764c435511c0a2acc8e842949982564e03442e9dc18ece2e2510d5243c3d08","5724c990b31d9622f771dece45ee7064d15a14489f7d5b270085395096045917"),
        ("negative-zero","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}}","ff88a8b69c39288759253118335ec3f1fb9f79676f0b363cd8ae8c5fa3d4dcce","22d0b8997de0da80e0ee177057c05f2e3bce39e43d9d82a2e097aef74a81d8f4"),
        ("temperature","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"quantity\",\"value\":{\"kind\":\"exact\",\"numerator\":\"5463\",\"denominator\":\"20\"},\"unit\":\"si.kelvin\",\"system\":\"Si\",\"dimensions\":[0,0,0,0,1,0,0,0],\"temperature\":\"Absolute\"}}","a3ef1a9c8f44e6db44ba21126b1c30e5c32ef23b4cfc15c8a6c1909081f34514","5afa0a200632a702e2a5e9a2cc8cde390da122840f23f01d231cd56c0b304480"),
        ("scope","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"apply\",\"operator\":\"Add\",\"arguments\":[{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},{\"kind\":\"symbol\",\"identity\":\"bound:scope-a:0\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":\"scope-a\",\"slot\":0}]}}","a030a795d66af555882fec3308e3f374765dd7cc349e5d09aad52f45d1265664","d025ae2a450b20fcbe0785e75095138143bf539b80c8a3f7258430672042a8b6"),
        ("restriction","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"restricted\",\"expression\":{\"kind\":\"apply\",\"operator\":\"Add\",\"arguments\":[{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"1\"}]},\"assumptions\":[{\"symbol\":{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},\"relation\":\"NotEqual\",\"right\":{\"kind\":\"exact\",\"numerator\":\"0\",\"denominator\":\"1\"}}]}}","fe8403160420193b82899d70d02533e5f226c013709fbe9c474fe10de2f39197","cc2767a756c2fc3e04558658d11af13d8cabb09723a0447c51bb2224d5bd4041")
    ];
    foreach(var fixture in goldens)
    {
        var node=Invoke(decode,fixture.Json);
        Need((string)Invoke(encode,node)==fixture.Json &&
            (string)Invoke(semantic,node)==fixture.Semantic &&
            (string)Invoke(presentation,node)==fixture.Presentation,"IR golden "+fixture.Name);
        results.Add("MATH-RS460-IR-GOLDEN|case="+fixture.Name+"|semantic="+fixture.Semantic+"|presentation="+fixture.Presentation+"|PASS");
    }
    void Refuse<T>(string json) where T:Exception
    {
        try { _=Invoke(decode,json); }
        catch(TargetInvocationException error) when(error.InnerException?.GetType()==typeof(T)) { return; }
        throw new InvalidDataException("Expected "+typeof(T).Name);
    }
    var rationalJson=goldens[0].Json;
    Refuse<FormatException>(rationalJson.Replace("\"numerator\":\"-3\",\"denominator\":\"4\"","\"numerator\":\"-6\",\"denominator\":\"8\"",StringComparison.Ordinal));
    Refuse<FormatException>(rationalJson.Replace("\"numerator\":\"-3\"","\"numerator\":\"-3\",\"numerator\":\"-3\"",StringComparison.Ordinal));
    Refuse<NotSupportedException>(rationalJson.Replace("math-ir/1","math-ir/2",StringComparison.Ordinal));
    var rational=Qu("ExactRational");
    var dimension=Qu("DimensionVector");
    var unit=Qu("UnitDefinition");
    var step=Co("ExactPipelineStep");
    var contextType=Co("ExactReplayContext");
    var cacheType=Co("ExactReplayCache");
    var system=Qu("UnitSystem");
    var transform=Qu("UnitTransformKind");
    object Q(int n,int d)=>Activator.CreateInstance(rational,new object[]{new BigInteger(n),new BigInteger(d)})!;
    object D(int length,int time)=>Activator.CreateInstance(dimension,new object[]{length,0,time,0,0,0,0,0})!;
    object Unit(string id,int l,int t,int n,int d)=>Activator.CreateInstance(unit,new object[]{id,id,id,
        Enum.Parse(system,"Si"),D(l,t),Q(n,d),Q(0,1),Enum.Parse(transform,"Linear"),Array.Empty<string>()})!;
    var km=Unit("km",1,0,1000,1);
    var metre=Unit("m",1,0,1,1);
    var minute=Unit("min",0,1,60,1);
    var kmh=Unit("km/h",1,-1,5,18);
    var start=Method(step,"Start",rational,unit);
    var convert=Method(step,"Convert",unit);
    var divide=Method(step,"Divide",rational,unit);
    var create=Method(contextType,"Create",typeof(string),typeof(string),typeof(string),typeof(string),typeof(string));
    var run=Method(Co("ExactReplayRunner"),"Run",typeof(IEnumerable<>).MakeGenericType(step),contextType,cacheType,typeof(CancellationToken));
    var cache=Activator.CreateInstance(cacheType,new object[]{4})!;
    string Case(int amount,string catalog,string expectedKey,int expectedValue,bool hit)
    {
        var steps=Array.CreateInstance(step,4);
        steps.SetValue(Invoke(start,Q(amount,1),km),0);
        steps.SetValue(Invoke(convert,metre),1);
        steps.SetValue(Invoke(divide,Q(2,1),minute),2);
        steps.SetValue(Invoke(convert,kmh),3);
        var context=Invoke(create,"assumptions/a","policy/1",catalog,"exact","none/1");
        var receipt=Invoke(run,steps,context,cache,CancellationToken.None);
        var key=(string)Property(Property(receipt,"Key"),"Digest");
        var value=Property(Property(receipt,"Result"),"DisplayValue");
        Need(key==expectedKey && (bool)Property(receipt,"CacheHit")==hit &&
            (BigInteger)Property(value,"Numerator")==new BigInteger(expectedValue) &&
            (BigInteger)Property(value,"Denominator")==BigInteger.One,"Exact replay golden.");
        return key;
    }
    const string originalKey="7c8a076253eaf5190f04f0cefba7689130f0d400d28c446cda1434f3a56fce59";
    const string catalogKey="33d330ebf468276d34f06ae73a2afcbadf96374301985d1fdb5b58b45ad2f5a0";
    const string amountKey="45e95af03a1ede948b607f0487500d2c06e877f66f057e27dfb5573af338b216";
    var first=Case(5,"catalog/1",originalKey,150,false);
    var hit=Case(5,"catalog/1",originalKey,150,true);
    var catalog=Case(5,"catalog/2",catalogKey,150,false);
    var amount=Case(6,"catalog/1",amountKey,180,false);
    Need(first==hit && new[]{first,catalog,amount}.Distinct(StringComparer.Ordinal).Count()==3 &&
        (int)Property(cache,"Count")==3,"Replay cache and key separation.");
    results.Add("MATH-RS460-REPLAY-GOLDEN|base="+first+"|catalog="+catalog+"|amount="+amount+"|values=150,150,180|cacheHit=true|PASS");
    return results.ToArray();
}
static void StreamingBudget(Assembly assembly)
{
    var streamType=assembly.GetType("Dw.Tools.Math.Statistics.StreamingMoments64",throwOnError:true)!;
    var constructor=streamType.GetConstructor(new[]{typeof(int)}) ?? throw new InvalidDataException("Streaming constructor missing.");
    var add=streamType.GetMethod("Add",new[]{typeof(double)}) ?? throw new InvalidDataException("Add missing.");
    var snapshot=streamType.GetMethod("Snapshot",Type.EmptyTypes) ?? throw new InvalidDataException("Snapshot missing.");
    var getResult=streamType.GetMethod("GetResult",Type.EmptyTypes) ?? throw new InvalidDataException("GetResult missing.");
    var restore=streamType.GetMethod("FromSnapshot",new[]{snapshot.ReturnType}) ?? throw new InvalidDataException("Restore missing.");
    Need((int)streamType.GetField("MaximumObservations")!.GetRawConstantValue()! == 1_000_000,"Observation limit.");
    object New(int capacity)=>constructor.Invoke(new object[]{capacity});
    void Add(object instance,double value)=>add.Invoke(instance,new object[]{value});
    object Snapshot(object instance)=>snapshot.Invoke(instance,null)!;
    object Result(object instance)=>getResult.Invoke(instance,null)!;
    static object? Value(object instance,string name)=>(instance.GetType().GetProperty(name) ??
        throw new InvalidDataException("Missing "+name)).GetValue(instance);
    static long Bits(object instance,string name)=>BitConverter.DoubleToInt64Bits((double)Value(instance,name)!);
    void SameState(object left,object right)
    {
        Need(Equals(Value(left,"Algorithm"),Value(right,"Algorithm")) &&
            Equals(Value(left,"MaxObservations"),Value(right,"MaxObservations")) &&
            Equals(Value(left,"Count"),Value(right,"Count")) &&
            Bits(left,"Origin")==Bits(right,"Origin") && Bits(left,"MeanOffset")==Bits(right,"MeanOffset") &&
            Bits(left,"M2")==Bits(right,"M2"),"Streaming state bits differ.");
    }
    void Refuse<T>(Action action) where T:Exception
    {
        try { action(); }
        catch(TargetInvocationException error) when(error.InnerException?.GetType()==typeof(T)) { return; }
        throw new InvalidDataException("Expected "+typeof(T).Name);
    }
    void Atomic<T>(object instance,double value) where T:Exception
    {
        var before=Snapshot(instance);
        Refuse<T>(()=>Add(instance,value));
        SameState(before,Snapshot(instance));
    }
    var empty=Result(New(1));
    Need((int)Value(empty,"Count")! == 0 && Value(empty,"Mean") is null &&
        Value(empty,"PopulationVariance") is null && Value(empty,"SampleVariance") is null,"Empty result.");
    Refuse<ArgumentOutOfRangeException>(()=>_ = New(0));
    Refuse<ArgumentOutOfRangeException>(()=>_ = New(1_000_001));
    var nonfinite=New(2);
    Add(nonfinite,1d);
    Atomic<ArgumentOutOfRangeException>(nonfinite,double.NaN);
    Atomic<ArgumentOutOfRangeException>(nonfinite,double.PositiveInfinity);
    Atomic<ArgumentOutOfRangeException>(nonfinite,double.NegativeInfinity);
    var centeredOverflow=New(2);
    Add(centeredOverflow,-double.MaxValue);
    Atomic<ArithmeticException>(centeredOverflow,double.MaxValue);
    var momentOverflow=New(2);
    Add(momentOverflow,0d);
    Atomic<ArithmeticException>(momentOverflow,1e155);
    Add(momentOverflow,2d);
    var after=Result(momentOverflow);
    Need((int)Value(after,"Count")! == 2 && (double)Value(after,"Mean")! == 1d &&
        (double)Value(after,"PopulationVariance")! == 1d &&
        (double)Value(after,"SampleVariance")! == 2d,"Continuation after refusal.");
    Atomic<InvalidOperationException>(momentOverflow,3d);

    static (BigInteger N,BigInteger D) PowerOfTwo(int power)=>
        power>=0?(BigInteger.One<<power,BigInteger.One):(BigInteger.One,BigInteger.One<<-power);
    static string Error(double actual,BigInteger expectedN,BigInteger expectedD,int boundPower)
    {
        var dyadic=Dyadic(actual);
        var numerator=BigInteger.Abs(dyadic.N*expectedD-expectedN*dyadic.D);
        var denominator=dyadic.D*expectedD;
        var bound=PowerOfTwo(boundPower);
        Need(numerator*bound.D<=bound.N*denominator,"Operation-specific absolute error budget exceeded.");
        var gcd=BigInteger.GreatestCommonDivisor(numerator,denominator);
        return (numerator/gcd).ToString(CultureInfo.InvariantCulture)+"/"+(denominator/gcd).ToString(CultureInfo.InvariantCulture);
    }
    const int n=257;
    foreach(long origin in new long[]{0,1L<<40,-(1L<<40)})
    foreach(int power in new[]{-10,0,10})
    {
        var scale=PowerOfTwo(power);
        var continuous=New(n);
        var resumed=New(n);
        long sum=0,squares=0;
        for(int i=0;i<n;i++)
        {
            if(i==128)
            {
                var before=Snapshot(resumed);
                resumed=restore.Invoke(null,new[]{before})!;
                SameState(before,Snapshot(resumed));
            }
            int k=i*37%19-9;
            sum+=k;
            squares+=k*k;
            double observation=origin+Math.ScaleB((double)k,power);
            Add(continuous,observation);
            Add(resumed,observation);
        }
        SameState(Snapshot(continuous),Snapshot(resumed));
        var result=Result(continuous);
        var replay=Result(resumed);
        Need((int)Value(result,"Count")! == n && (int)Value(replay,"Count")! == n &&
            Value(result,"Precision")?.ToString()=="FiniteBinary64","Count or precision kind.");
        foreach(string name in new[]{"Mean","PopulationVariance","SampleVariance"})
            Need(Bits(result,name)==Bits(replay,name),"Checkpoint public bits differ: "+name);
        BigInteger meanD=n*scale.D;
        BigInteger meanN=origin*meanD+sum*scale.N;
        BigInteger varianceN=(n*squares-sum*sum)*scale.N*scale.N;
        BigInteger popD=n*n*scale.D*scale.D;
        BigInteger sampleD=n*(n-1)*scale.D*scale.D;
        int meanPower=origin==0?power-40:Math.Max(-12,power-40);
        int variancePower=2*power-38;
        var meanError=Error((double)Value(result,"Mean")!,meanN,meanD,meanPower);
        var popError=Error((double)Value(result,"PopulationVariance")!,varianceN,popD,variancePower);
        var sampleError=Error((double)Value(result,"SampleVariance")!,varianceN,sampleD,variancePower);
        Console.WriteLine("MATH-RS461-STREAMING-ERROR|origin="+origin+"|scalePower="+power+
            "|meanError="+meanError+"|meanBoundPower="+meanPower+"|populationError="+popError+
            "|sampleError="+sampleError+"|varianceBoundPower="+variancePower+"|PASS");
    }
}
// Independent exact representation of the returned finite IEEE-754 value.
static (BigInteger N,BigInteger D) Dyadic(double value)
{
    Need(double.IsFinite(value),"Nonfinite result.");
    ulong bits=BitConverter.DoubleToUInt64Bits(value);
    int exp=(int)((bits>>52)&0x7ffUL);
    BigInteger significand=bits&0xfffffffffffffUL;
    if(exp!=0) significand+=BigInteger.One<<52;
    if((bits>>63)!=0) significand=-significand;
    int power=exp==0?-1074:exp-1023-52;
    return power>=0?(significand<<power,BigInteger.One):(significand,BigInteger.One<<-power);
}
static void Binary64Budget(Assembly numerics,Assembly ir,Assembly quantities)
{
    var rational=quantities.GetType("dw.quantities.ExactRational",throwOnError:true)!;
    var scalarType=ir.GetType("Dw.Tools.Math.Ir.IrExactScalar",throwOnError:true)!;
    var matrixType=ir.GetType("Dw.Tools.Math.Ir.IrMatrix",throwOnError:true)!;
    var irScalarType=ir.GetType("Dw.Tools.Math.Ir.IrScalar",throwOnError:true)!;
    var scalarConversion=numerics.GetType("Dw.Tools.Math.Numerics.RationalBinary64Conversion",throwOnError:true)!;
    var matrixConversion=numerics.GetType("Dw.Tools.Math.Numerics.ExactMatrixBinary64Conversion",throwOnError:true)!;
    var policyType=numerics.GetType("Dw.Tools.Math.Numerics.RationalBinary64Policy",throwOnError:true)!;
    var convert=scalarConversion.GetMethod("TryConvert",new[]{rational}) ?? throw new InvalidDataException("Scalar conversion missing.");
    var matrixConvert=matrixConversion.GetMethod("TryConvert",new[]{matrixType,policyType}) ?? throw new InvalidDataException("Matrix conversion missing.");
    var createMatrix=matrixType.GetMethod("Create",new[]{typeof(int),typeof(int),typeof(IEnumerable<>).MakeGenericType(irScalarType)}) ??
        throw new InvalidDataException("Matrix constructor missing.");
    Need((int)scalarConversion.GetField("MaximumOperandBits")!.GetRawConstantValue()! ==4096 &&
        scalarType.GetProperty("Value")!.PropertyType.Assembly==quantities,"Conversion resource or dependency binding.");
    static object? P(object instance,string property)=>(instance.GetType().GetProperty(property) ??
        throw new InvalidDataException("Missing "+property)).GetValue(instance);
    object Q(BigInteger n,BigInteger d)=>Activator.CreateInstance(rational,new object[]{n,d})!;
    static (BigInteger N,BigInteger D) Difference(BigInteger n,BigInteger d,(BigInteger N,BigInteger D) value)
    {
        var en=BigInteger.Abs(n*value.D-value.N*d);
        var ed=d*value.D;
        var gcd=BigInteger.GreatestCommonDivisor(en,ed);
        return (en/gcd,ed/gcd);
    }
    static int Compare((BigInteger N,BigInteger D) a,(BigInteger N,BigInteger D) b)=>(a.N*b.D).CompareTo(b.N*a.D);
    static void ExactError(object actual,(BigInteger N,BigInteger D) expected)
    {
        Need((BigInteger)P(actual,"Numerator")! == expected.N &&
            (BigInteger)P(actual,"Denominator")! == expected.D,"Reported exact absolute error.");
    }
    var one=BigInteger.One;
    var max=( (one<<53)-one )<<971;
    (string Name,BigInteger N,BigInteger D,ulong Bits)[] finite=[
        ("zero",0,1,0x0000000000000000UL),
        ("half",1,2,0x3fe0000000000000UL),
        ("negative-half",-1,2,0xbfe0000000000000UL),
        ("tenth",1,10,0x3fb999999999999aUL),
        ("third",1,3,0x3fd5555555555555UL),
        ("negative-third",-1,3,0xbfd5555555555555UL),
        ("tie-lower",(one<<53)+1,1,0x4340000000000000UL),
        ("tie-upper",(one<<53)+3,1,0x4340000000000002UL),
        ("negative-tie",-((one<<53)+1),1,0xc340000000000000UL),
        ("min-subnormal",1,one<<1074,0x0000000000000001UL),
        ("negative-min-subnormal",-1,one<<1074,0x8000000000000001UL),
        ("subnormal-tie-upper",3,one<<1075,0x0000000000000002UL),
        ("subnormal-tie-lower",5,one<<1075,0x0000000000000002UL),
        ("normal-transition",(one<<53)-1,one<<1075,0x0010000000000000UL),
        ("max-finite",max,1,0x7fefffffffffffffUL),
        ("below-overflow-tie",max+(one<<969),1,0x7fefffffffffffffUL),
        ("min-normal",1,one<<1022,0x0010000000000000UL),
        ("below-one-midpoint",(one<<54)+1,one<<54,0x3ff0000000000000UL),
        ("above-one-midpoint",(one<<54)+3,one<<54,0x3ff0000000000001UL),
        ("operand-4096-bit-ratio",(one<<4095)+1,one<<4095,0x3ff0000000000000UL)
    ];
    foreach(var item in finite)
    {
        var result=convert.Invoke(null,new[]{Q(item.N,item.D)})!;
        Need(P(result,"IsFiniteResult") is true && P(result,"Value") is double,"Missing finite scalar: "+item.Name);
        var actual=(double)P(result,"Value")!;
        Need(BitConverter.DoubleToUInt64Bits(actual)==item.Bits,"Incorrect IEEE bits: "+item.Name);
        var error=Difference(item.N,item.D,Dyadic(actual));
        Need(P(result,"Status")?.ToString()==(error.N.IsZero?"Exact":"Rounded"),"Scalar status: "+item.Name);
        ExactError(P(result,"AbsoluteError")!,error);
        var magnitude=item.Bits&0x7fffffffffffffffUL;
        if(magnitude!=0)
        {
            var lower=Dyadic(BitConverter.UInt64BitsToDouble(magnitude-1));
            var upper=magnitude==0x7fefffffffffffffUL?(one<<1024,one):
                Dyadic(BitConverter.UInt64BitsToDouble(magnitude+1));
            int lowerComparison=Compare(error,Difference(BigInteger.Abs(item.N),item.D,lower));
            int upperComparison=Compare(error,Difference(BigInteger.Abs(item.N),item.D,upper));
            Need(lowerComparison<=0 && upperComparison<=0 &&
                ((lowerComparison<0 && upperComparison<0) || (magnitude&1UL)==0),"Nearest-even oracle: "+item.Name);
        }
        else Need(item.N.IsZero && error.N.IsZero,"Zero was invented.");
        Console.WriteLine("MATH-RS462-SCALAR|case="+item.Name+"|bits="+item.Bits.ToString("x16",CultureInfo.InvariantCulture)+
            "|status="+P(result,"Status")+"|error="+error.N+"/"+error.D+"|PASS");
    }
    (string Name,BigInteger N,BigInteger D,string Status)[] refused=[
        ("positive-half-subnormal",1,one<<1075,"Underflow"),
        ("negative-half-subnormal",-1,one<<1075,"Underflow"),
        ("below-half-subnormal",1,one<<1076,"Underflow"),
        ("overflow",one<<1024,1,"Overflow"),
        ("overflow-tie",max+(one<<970),1,"Overflow"),
        ("numerator-budget",one<<4096,1,"BudgetExceeded"),
        ("denominator-budget",1,one<<4096,"BudgetExceeded"),
        ("admitted-large-numerator",one<<4095,1,"Overflow"),
        ("admitted-large-denominator",1,one<<4095,"Underflow")
    ];
    foreach(var item in refused)
    {
        var result=convert.Invoke(null,new[]{Q(item.N,item.D)})!;
        Need(P(result,"Status")?.ToString()==item.Status && P(result,"IsFiniteResult") is false &&
            P(result,"Value") is null && P(result,"AbsoluteError") is null,"Typed refusal: "+item.Name);
        Console.WriteLine("MATH-RS462-REFUSAL|case="+item.Name+"|status="+item.Status+"|value=false|error=false|PASS");
    }
    object Matrix(params (BigInteger N,BigInteger D)[] entries)
    {
        var cells=Array.CreateInstance(irScalarType,entries.Length);
        for(int i=0;i<entries.Length;i++)
            cells.SetValue(Activator.CreateInstance(scalarType,new[]{Q(entries[i].N,entries[i].D)}),i);
        return createMatrix.Invoke(null,new object[]{1,entries.Length,cells})!;
    }
    object ConvertMatrix(object matrix,string policy)=>matrixConvert.Invoke(null,new[]{matrix,Enum.Parse(policyType,policy)})!;
    void Accepted(object outcome,string status,int rounded,ulong[] expectedBits,(BigInteger N,BigInteger D) maximum)
    {
        Need(P(outcome,"Accepted") is true && P(outcome,"Status")?.ToString()==status &&
            (int)P(outcome,"RoundedElements")! == rounded && P(outcome,"FirstRejectedIndex") is null,"Matrix success contract.");
        ExactError(P(outcome,"MaximumAbsoluteError")!,maximum);
        var matrix=P(outcome,"Matrix")!;
        Need((int)P(matrix,"Rows")! ==1 && (int)P(matrix,"Columns")! ==expectedBits.Length,"Matrix shape.");
        var at=matrix.GetType().GetMethod("At",new[]{typeof(int),typeof(int)}) ?? throw new InvalidDataException("Matrix At missing.");
        for(int i=0;i<expectedBits.Length;i++)
            Need(BitConverter.DoubleToUInt64Bits((double)at.Invoke(matrix,new object[]{0,i})!)==expectedBits[i],"Matrix cell bits.");
    }
    void Rejected(object outcome,string status)
    {
        Need(P(outcome,"Accepted") is false && P(outcome,"Status")?.ToString()==status &&
            P(outcome,"Matrix") is null && P(outcome,"MaximumAbsoluteError") is null &&
            P(outcome,"FirstRejectedIndex") is int index && index==1 && (int)P(outcome,"RoundedElements")! ==0,"Atomic matrix refusal.");
    }
    Accepted(ConvertMatrix(Matrix((1,2),(3,4)),"RequireExact"),"Exact",0,[0x3fe0000000000000UL,0x3fe8000000000000UL],(0,1));
    var thirdError=Difference(1,3,Dyadic(BitConverter.UInt64BitsToDouble(0x3fd5555555555555UL)));
    var tenthError=Difference(1,10,Dyadic(BitConverter.UInt64BitsToDouble(0x3fb999999999999aUL)));
    var maximumError=Compare(thirdError,tenthError)>=0?thirdError:tenthError;
    var mixed=Matrix((1,2),(1,3),(1,10));
    Accepted(ConvertMatrix(mixed,"AllowRounded"),"Rounded",2,[0x3fe0000000000000UL,0x3fd5555555555555UL,0x3fb999999999999aUL],maximumError);
    Rejected(ConvertMatrix(mixed,"RequireExact"),"Rounded");
    Rejected(ConvertMatrix(Matrix((1,2),(one<<1024,one)),"AllowRounded"),"Overflow");
    Console.WriteLine("MATH-RS462-MATRIX|exactSuccess=1|roundedSuccess=1|atomicRefusals=2|roundedElements=2|maxError="+maximumError.N+"/"+maximumError.D+"|PASS");
}
static void LinearAlgebraBudget(Assembly numerics)
{
    var matrixType=numerics.GetType("Dw.Tools.Math.Numerics.FiniteMatrix64",throwOnError:true)!;
    var vectorType=numerics.GetType("Dw.Tools.Math.Numerics.FiniteVector64",throwOnError:true)!;
    var algebra=numerics.GetType("Dw.Tools.Math.Numerics.BoundedLinearAlgebra64",throwOnError:true)!;
    static MethodInfo M(Type type,string name,params Type[] parameters)=>type.GetMethod(name,parameters) ??
        throw new InvalidDataException("Missing "+type.Name+"."+name);
    static object? P(object instance,string name)=>(instance.GetType().GetProperty(name) ??
        throw new InvalidDataException("Missing "+name)).GetValue(instance);
    var createMatrix=M(matrixType,"Create",typeof(int),typeof(int),typeof(IEnumerable<double>));
    var createVector=M(vectorType,"Create",typeof(IEnumerable<double>));
    var solve=M(algebra,"Solve",matrixType,vectorType,typeof(double));
    var lu=M(algebra,"FactorLu",matrixType,typeof(double));
    var qr=M(algebra,"FactorQr",matrixType,typeof(double));
    var spectrum=M(algebra,"SingularValues2x2",matrixType);
    var matrixCopy=M(matrixType,"ToProviderArrayCopy");
    var at=M(vectorType,"At",typeof(int));
    const double threshold=1e-12;
    Need((int)algebra.GetField("MaximumDimension")!.GetRawConstantValue()! ==16 &&
        (double)algebra.GetField("DefaultRelativeThreshold")!.GetRawConstantValue()! ==threshold,"Existing dimension and threshold contract.");
    object Matrix(int rows,int cols,double[] values)=>createMatrix.Invoke(null,new object[]{rows,cols,values})!;
    object Vector(double[] values)=>createVector.Invoke(null,new object[]{values})!;
    object Solve(object matrix,object rhs,double tolerance=threshold)=>solve.Invoke(null,new[]{matrix,rhs,(object)tolerance})!;
    object Lu(object matrix)=>lu.Invoke(null,new[]{matrix,(object)threshold})!;
    object Qr(object matrix,double tolerance=threshold)=>qr.Invoke(null,new[]{matrix,(object)tolerance})!;
    object Spectrum(object matrix)=>spectrum.Invoke(null,new[]{matrix})!;
    static (BigInteger N,BigInteger D) Reduced(BigInteger n,BigInteger d)
    {
        var gcd=BigInteger.GreatestCommonDivisor(BigInteger.Abs(n),d);
        return(n/gcd,d/gcd);
    }
    static (BigInteger N,BigInteger D) Plus((BigInteger N,BigInteger D) a,(BigInteger N,BigInteger D) b)=>
        Reduced(a.N*b.D+b.N*a.D,a.D*b.D);
    static (BigInteger N,BigInteger D) Product((BigInteger N,BigInteger D) a,(BigInteger N,BigInteger D) b)=>
        Reduced(a.N*b.N,a.D*b.D);
    static (BigInteger N,BigInteger D) Error((BigInteger N,BigInteger D) actual,double expected)
    {
        var target=Dyadic(expected);
        return Reduced(BigInteger.Abs(actual.N*target.D-target.N*actual.D),actual.D*target.D);
    }
    static (BigInteger N,BigInteger D) Max((BigInteger N,BigInteger D) a,(BigInteger N,BigInteger D) b)=>
        a.N*b.D>=b.N*a.D?a:b;
    static string Check((BigInteger N,BigInteger D) error,string label)
    {
        Need(error.N>=0 && error.D>0 && (error.N<<40)<=error.D,"Error budget exceeded: "+label);
        return error.N.ToString(CultureInfo.InvariantCulture)+"/"+error.D.ToString(CultureInfo.InvariantCulture);
    }
    static (BigInteger N,BigInteger D) Dot(double[] left,double[] right)
    {
        Need(left.Length==right.Length,"Oracle dot shape.");
        (BigInteger N,BigInteger D) result=(0,1);
        for(int i=0;i<left.Length;i++) result=Plus(result,Product(Dyadic(left[i]),Dyadic(right[i])));
        return result;
    }
    static double[] Scaled(double[] values,int power)=>values.Select(x=>Math.ScaleB(x,power)).ToArray();
    static double[] Row(double[,] values,int row)=>Enumerable.Range(0,values.GetLength(1)).Select(i=>values[row,i]).ToArray();
    static double[] Column(double[,] values,int col)=>Enumerable.Range(0,values.GetLength(0)).Select(i=>values[i,col]).ToArray();
    double[,] Copy(object result,string property,int rows,int cols)
    {
        var matrix=P(result,property) ?? throw new InvalidDataException("Missing result matrix "+property);
        var copy=(double[,])matrixCopy.Invoke(matrix,null)!;
        Need(copy.GetLength(0)==rows && copy.GetLength(1)==cols,"Result matrix shape.");
        return copy;
    }
    static void Status(object result,string expected)
    {
        Need(P(result,"Status")?.ToString()==expected,"Expected "+expected+"; observed "+P(result,"Status"));
    }
    static void NoResult(object result,string status,params string[] fields)
    {
        Status(result,status);
        foreach(var field in fields) Need(P(result,field) is null,"Refusal exposed "+field);
    }
    (string Name,double[] A,double[] X,double[] B,int[] Permutation)[] systems=[
        ("regular",[3,2,1,4],[1,-2],[-1,-7],[0,1]),
        ("pivot-swap",[0,2,3,1],[2,-1],[-2,5],[1,0])
    ];
    (string Name,int Rows,double[] A)[] qrCases=[
        ("square",2,[3,2,1,4]),
        ("tall",3,[1,2,3,-4,-2,5])
    ];
    foreach(int power in new[]{-100,0,100})
    {
        foreach(var fixture in systems)
        {
            var matrix=Matrix(2,2,Scaled(fixture.A,power));
            var result=Solve(matrix,Vector(Scaled(fixture.B,power)));
            Status(result,"Success");
            Need(P(result,"HasUniqueSolution") is true,"Missing unique solution.");
            var solution=P(result,"Solution")!;
            Need((int)P(solution,"Length")! ==2,"Solution shape.");
            var x=new[]{(double)at.Invoke(solution,new object[]{0})!,(double)at.Invoke(solution,new object[]{1})!};
            (BigInteger N,BigInteger D) forward=(0,1),residual=(0,1),reconstruction=(0,1);
            for(int i=0;i<2;i++)
            {
                forward=Max(forward,Error(Dyadic(x[i]),fixture.X[i]));
                residual=Max(residual,Error(Dot(fixture.A.Skip(2*i).Take(2).ToArray(),x),fixture.B[i]));
            }
            var reportedAbsolute=(double)P(result,"AbsoluteResidualInfinity")!;
            var reportedRelative=(double)P(result,"RelativeResidualInfinity")!;
            Need(reportedAbsolute>=0 && reportedRelative>=0,"Residual sign.");
            var forwardText=Check(forward,"forward");
            var residualText=Check(residual,"independent normalized residual");
            var reportedAbsText=Check(Reduced(Dyadic(Math.ScaleB(reportedAbsolute,-power)).N,Dyadic(Math.ScaleB(reportedAbsolute,-power)).D),"reported normalized residual");
            var reportedRelText=Check(Dyadic(reportedRelative),"reported relative residual");
            var factors=Lu(matrix);
            Status(factors,"Success");
            Need(P(factors,"Factored") is true,"LU incomplete.");
            var perm=(IEnumerable<int>)P(factors,"RowPermutation")!;
            var permutation=perm.ToArray();
            Need(permutation.SequenceEqual(fixture.Permutation),"Unexpected LU pivot permutation.");
            var lower=Copy(factors,"Lower",2,2);
            var upper=Copy(factors,"Upper",2,2);
            for(int i=0;i<2;i++)
            for(int j=0;j<2;j++)
            {
                Need((i!=j || lower[i,j]==1d) && (i<=j || upper[i,j]==0d) &&
                    (i>=j || lower[i,j]==0d),"LU triangular structure.");
                reconstruction=Max(reconstruction,Error(Dot(Row(lower,i),Scaled(Column(upper,j),-power)),fixture.A[2*permutation[i]+j]));
            }
            Console.WriteLine("MATH-RS463-SOLVE-LU|case="+fixture.Name+"|scalePower="+power+"|forward="+forwardText+
                "|residual="+residualText+"|reportedAbsolute="+reportedAbsText+"|reportedRelative="+reportedRelText+
                "|reconstruction="+Check(reconstruction,"LU reconstruction")+"|boundPower=-40|PASS");
        }
        foreach(var fixture in qrCases)
        {
            var result=Qr(Matrix(fixture.Rows,2,Scaled(fixture.A,power)));
            Status(result,"Success");
            Need(P(result,"Factored") is true,"QR incomplete.");
            var q=Copy(result,"Q",fixture.Rows,fixture.Rows);
            var r=Copy(result,"R",fixture.Rows,2);
            (BigInteger N,BigInteger D) reconstruction=(0,1),orthogonality=(0,1);
            for(int i=0;i<fixture.Rows;i++)
            {
                for(int j=0;j<2;j++)
                {
                    Need(i<=j || r[i,j]==0d,"QR triangular structure.");
                    reconstruction=Max(reconstruction,Error(Dot(Row(q,i),Scaled(Column(r,j),-power)),fixture.A[2*i+j]));
                }
                for(int j=0;j<fixture.Rows;j++)
                    orthogonality=Max(orthogonality,Error(Dot(Column(q,i),Column(q,j)),i==j?1d:0d));
            }
            Console.WriteLine("MATH-RS463-QR|case="+fixture.Name+"|scalePower="+power+
                "|reconstruction="+Check(reconstruction,"QR reconstruction")+"|orthogonality="+Check(orthogonality,"QR orthogonality")+"|boundPower=-40|PASS");
        }
        var spec=Spectrum(Matrix(2,2,Scaled([2,0,0,-1],power)));
        Status(spec,"Success");
        var largestError=Error(Dyadic(Math.ScaleB((double)P(spec,"LargestSingularValue")!,-power)),2d);
        var smallestError=Error(Dyadic(Math.ScaleB((double)P(spec,"SmallestSingularValue")!,-power)),1d);
        var ratioError=Error(Dyadic((double)P(spec,"ConditionRatio")!),2d);
        Console.WriteLine("MATH-RS463-SPECTRUM|scalePower="+power+"|largest="+Check(largestError,"largest singular value")+
            "|smallest="+Check(smallestError,"smallest singular value")+"|ratio="+Check(ratioError,"condition ratio")+"|boundPower=-40|PASS");
    }
    string[] solveFields=["Solution","AbsoluteResidualInfinity","RelativeResidualInfinity","TwoByTwoSpectralConditionEstimate"];
    string[] qrFields=["Q","R"];
    string[] spectrumFields=["LargestSingularValue","SmallestSingularValue","ConditionRatio"];
    var rankOne=Matrix(2,2,[1,2,2,4]);
    var nearValue=Math.ScaleB(1d,-44);
    var near=Matrix(2,2,[1,0,0,nearValue]);
    var nearRight=Vector([1,nearValue]);
    var tooLarge=Matrix(17,17,new double[289]);
    var overflow=Matrix(2,2,[double.MaxValue,double.MaxValue,-double.MaxValue,double.MaxValue]);
    NoResult(Solve(rankOne,Vector([3,6])),"Singular",solveFields);
    NoResult(Solve(near,nearRight),"Singular",solveFields);
    NoResult(Solve(tooLarge,Vector(new double[17])),"BudgetExceeded",solveFields);
    NoResult(Solve(overflow,Vector([1,1])),"NonFiniteIntermediate",solveFields);
    NoResult(Qr(rankOne),"RankDeficient",qrFields);
    NoResult(Qr(near),"RankDeficient",qrFields);
    NoResult(Qr(tooLarge),"BudgetExceeded",qrFields);
    NoResult(Spectrum(Matrix(2,2,[double.MaxValue,0,0,double.MaxValue])),"NonFiniteIntermediate",spectrumFields);
    static void Refuse<T>(Action action) where T:Exception
    {
        try { action(); }
        catch(TargetInvocationException error) when(error.InnerException?.GetType()==typeof(T)) { return; }
        throw new InvalidDataException("Expected "+typeof(T).Name);
    }
    Refuse<ArgumentOutOfRangeException>(()=>_ = Solve(near,nearRight,double.NaN));
    Refuse<ArgumentException>(()=>_ = Qr(Matrix(1,2,[1,2])));
    Refuse<NotSupportedException>(()=>_ = Spectrum(Matrix(1,1,[1])));
    var admittedSolve=Solve(near,nearRight,1e-15);
    Status(admittedSolve,"Success");
    var admittedVector=P(admittedSolve,"Solution")!;
    for(int i=0;i<2;i++)
        _=Check(Error(Dyadic((double)at.Invoke(admittedVector,new object[]{i})!),1d),"explicit threshold solution");
    var admittedQr=Qr(near,1e-15);
    Status(admittedQr,"Success");
    var admittedQ=Copy(admittedQr,"Q",2,2);
    var admittedR=Copy(admittedQr,"R",2,2);
    for(int i=0;i<2;i++)
    for(int j=0;j<2;j++)
        _=Check(Error(Dot(Row(admittedQ,i),Column(admittedR,j)),i==j?(i==0?1d:nearValue):0d),"explicit threshold QR");
    Console.WriteLine("MATH-RS463-REFUSALS|typed=8|exceptions=3|thresholdControls=2|noPartial=true|PASS");
}
static string Text(JsonElement node,string key)=>node.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing "+key);
static string Hash(string path){using var stream=File.OpenRead(path);return Convert.ToHexStringLower(SHA256.HashData(stream));}
static void Need(bool condition,string message){if(!condition)throw new InvalidDataException("M12 Quantities compatibility: "+message);}

static void FinancialNamingBaseline(Assembly assembly)
{
    const string ns="Dw.Tools.Math.Scientific.";
    Type T(string name)=>assembly.GetType(ns+name,throwOnError:true)!;
    var legacy=T("M6W02C04Contract");
    var dated=T("M6W02C04Boundary64");
    var outcome=T("FinancialMathOutcome64");
    var datedOutcome=T("FinancialDatedOutcome64");
    var dayCount=T("FinancialDayCountConvention64");
    Need(legacy.IsPublic && legacy.IsAbstract && legacy.IsSealed &&
        dated.IsPublic && dated.IsAbstract && dated.IsSealed,"Legacy static type identity.");
    Need(assembly.GetType(ns+"BoundedFinancialMath64",false) is null &&
        assembly.GetType(ns+"BoundedDatedFinancialMath64",false) is null,"Candidate names already exist.");
    const string legacyRule="dw-math-m6-w02-c04-effective-period-rate-1";
    const string datedRule="dw-math-m6-w02-c04-actual-day-finance-boundaries-1";
    void Constant(Type type,string name,object value)
    {
        var field=type.GetField(name,BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly);
        Need(field is {IsLiteral:true} && Equals(field.GetRawConstantValue(),value),"Legacy constant "+name);
    }
    Constant(legacy,"RuleId",legacyRule);
    Constant(legacy,"MaxPeriods",32);
    Constant(legacy,"MaxCashflows",16);
    Constant(legacy,"MinimumAdmittedRate",-0.9d);
    Constant(legacy,"MaximumAdmittedRate",4d);
    Constant(legacy,"MaxAbsCashflow",1e6d);
    Constant(legacy,"MaxAbsPresentValue",1e40d);
    Constant(dated,"RuleId",datedRule);
    Constant(dated,"MaxCalendarSpanDays",36500);
    Constant(dated,"MaxBisectionIterations",96);
    MethodInfo Method(Type type,string name,Type result,Type[] parameters,string[] names)
    {
        var method=type.GetMethod(name,parameters) ?? throw new InvalidDataException("Missing "+name);
        var actual=method.GetParameters();
        Need(method.IsPublic && method.IsStatic && method.DeclaringType==type && method.ReturnType==result &&
            actual.Select(x=>x.Name).SequenceEqual(names,StringComparer.Ordinal) &&
            actual[^1].IsOptional && actual[^1].ParameterType==typeof(CancellationToken) &&
            actual.Take(actual.Length-1).All(x=>!x.IsOptional),"Legacy signature "+name);
        return method;
    }
    var discount=Method(legacy,"Discount",outcome,[typeof(double),typeof(double),typeof(int),typeof(CancellationToken)],
        ["amount","effectiveRate","periods","cancellationToken"]);
    var solve=Method(legacy,"SolveIrr",outcome,[typeof(double[]),typeof(double),typeof(double),typeof(CancellationToken)],
        ["cashflows","minRate","maxRate","cancellationToken"]);
    var discountDated=Method(dated,"DiscountDated",datedOutcome,[typeof(double),typeof(double),typeof(DateOnly),typeof(DateOnly),dayCount,typeof(CancellationToken)],
        ["amount","effectiveAnnualRate","valuationDate","paymentDate","dayCount","cancellationToken"]);
    var solveDated=Method(dated,"SolveDatedIrr",datedOutcome,[typeof(double[]),typeof(DateOnly[]),typeof(double),typeof(double),dayCount,typeof(CancellationToken)],
        ["cashflows","dates","minRate","maxRate","dayCount","cancellationToken"]);
    Need(legacy.GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly).Length==2 &&
        dated.GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly).Length==2,"Legacy method roster.");
    object? P(object o,string property)=>o.GetType().GetProperty(property)!.GetValue(o);
    var origin=new DateOnly(2025,1,1);
    var end=origin.AddDays(365);
    var act365=Enum.Parse(dayCount,"Actual365Fixed");
    var none=Enum.Parse(dayCount,"Unspecified");
    var ok=CancellationToken.None;
    var cancelled=new CancellationToken(true);
    double[] flows=[-100d,150d];
    DateOnly[] dates=[origin,end];
    void Check(MethodInfo method,object?[] arguments,string status,double? value,bool isDated,string tag)
    {
        var result=method.Invoke(null,arguments)!;
        var actual=P(result,"Value");
        Need(P(result,"Status")?.ToString()==status &&
            P(result,"Succeeded") is bool succeeded && succeeded==(status=="Success") &&
            P(result,"ErrorBoundGuaranteed") is false &&
            P(result,"RuleId")?.ToString()==(isDated?datedRule:legacyRule),"Legacy outcome "+tag);
        if(value is double expected)
            Need(actual is double number && BitConverter.DoubleToInt64Bits(number)==BitConverter.DoubleToInt64Bits(expected),"Legacy numeric bits "+tag);
        else Need(actual is null,"Legacy partial value "+tag);
        if(isDated)
        {
            Need(value.HasValue ? P(result,"ElapsedDays") is int days && days==365 : P(result,"ElapsedDays") is null,"Dated elapsed days "+tag);
            Need(Equals(P(result,"DayCount"),value.HasValue?arguments[^2]:none),"Dated policy "+tag);
        }
        Console.WriteLine("MATH-RS465-LEGACY|case="+tag+"|status="+status+"|PASS");
    }
    Check(discount,[120d,0.5d,1,ok],"Success",80d,false,"discount");
    Check(solve,[flows,0d,1d,ok],"Success",0.5d,false,"irr");
    Check(discountDated,[120d,0.5d,origin,end,act365,ok],"Success",80d,true,"dated-discount");
    Check(solveDated,[flows,dates,0d,1d,act365,ok],"Success",0.5d,true,"dated-irr");
    Check(discount,[120d,0.5d,-1,ok],"InvalidPeriod",null,false,"discount-refusal");
    Check(solve,[null,0d,1d,ok],"InvalidCashflows",null,false,"irr-refusal");
    Check(discountDated,[120d,0.5d,origin,end,none,ok],"DayCountRequired",null,true,"dated-discount-refusal");
    Check(solveDated,[flows,null,0d,1d,act365,ok],"MissingDates",null,true,"dated-irr-refusal");
    Check(discount,[120d,0.5d,1,cancelled],"Cancelled",null,false,"discount-cancelled");
    Check(solve,[flows,0d,1d,cancelled],"Cancelled",null,false,"irr-cancelled");
    Check(discountDated,[120d,0.5d,origin,end,act365,cancelled],"Cancelled",null,true,"dated-discount-cancelled");
    Check(solveDated,[flows,dates,0d,1d,act365,cancelled],"Cancelled",null,true,"dated-irr-cancelled");
    using var manifest=JsonDocument.Parse(File.ReadAllText(".agents/skills/dw-tools-math/references/manifest.json"));
    var caps=manifest.RootElement.GetProperty("capabilities").EnumerateArray().ToArray();
    Need(caps.Length==4 && caps.Select(x=>Text(x,"capabilityId")).ToHashSet(StringComparer.Ordinal).SetEquals(
        new[]{"math.quantity.exact-pipeline.evaluate","math.replay.try-evaluate","math.ir.canonical.encode","math.ir.hash.semantic"}) &&
        caps.All(x=>!Text(x.GetProperty("binding"),"type").StartsWith(ns,StringComparison.Ordinal)) &&
        manifest.RootElement.GetProperty("brokerCandidateIds").GetArrayLength()==0,"Selected Discovery boundary.");
}

static void CheckRetainedKernelCompatibility()
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    CultureInfo.CurrentUICulture=CultureInfo.InvariantCulture;
    const string oldRoot="build/artifacts/m12-rs440-f592afe88f61";
    const string baselineRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    const string currentRoot="build/artifacts/m12-integrated-kernels-verification-b4075c45489d";
    const string baselineHash="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf";
    const string currentHash="fe31b941567b78b8ba1214d845ba82e71a55dcb3be7315e6be5e0d6752e1c3f5";
    var pins=new Dictionary<string,string>(StringComparer.Ordinal);
    string Pin(string path,string digest)
    {
        path=Path.GetFullPath(path);
        Need(digest.Length==64 && Hash(path)==digest,"Retained artifact identity "+path);
        if(pins.TryGetValue(path,out var prior))Need(prior==digest,"Conflicting artifact identity.");
        else pins.Add(path,digest);
        return path;
    }
    using var historicalDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-pinned-assembly-evidence-rs440.json"));
    var historical=historicalDoc.RootElement;
    Need(Text(historical,"sourceCommit")=="155d0d9aa2c3b2237c5a2b30e44a504a710cc366" &&
        Text(historical,"workspace")==oldRoot && Text(historical,"identityReportSha256")=="d1e2328544af37a821d153134126e1283c4abb8805c2dc4e270b20e00002a4ba",
        "Historical assembly authority.");
    Pin(Path.Combine(oldRoot,"assembly-identities.json"),Text(historical,"identityReportSha256"));
    using var baselineDoc=JsonDocument.Parse(File.ReadAllText(Pin(Path.Combine(baselineRoot,"measurement-report.json"),baselineHash)));
    using var currentDoc=JsonDocument.Parse(File.ReadAllText(Pin(Path.Combine(currentRoot,"verification-report.json"),currentHash)));
    var baseline=baselineDoc.RootElement;
    var current=currentDoc.RootElement;
    foreach(var report in new[]{baseline,current})
        Need(Text(report,"sdk")=="11.0.100" && Text(report,"tfm")=="net11.0" && Text(report,"configuration")=="Release" &&
            report.GetProperty("auditEnabled").GetBoolean() && !report.GetProperty("publication").GetBoolean(),"Retained graph scope.");
    Need(Text(current,"sourceCommit")=="29c08e1edec98e2d791bd06a94a92ff6842dce4c" &&
        current.GetProperty("lockedRestore").GetBoolean() && !current.GetProperty("productionChanged").GetBoolean() &&
        !current.GetProperty("newMeasurements").GetBoolean() &&
        current.GetProperty("focusedStatistics").GetInt32()==12 && current.GetProperty("focusedNumerics").GetInt32()==25 &&
        Text(current,"exactSourceSha256")=="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e" &&
        Text(current,"outputSourceSha256")=="e11b5d200880e7e2796011e47b140da3e21cc1e1dc938e9600d772c1e0e41bfe",
        "Combined verified source lineage.");
    const string statisticsPath="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string numericsPath="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    Pin(statisticsPath,Text(current,"exactSourceSha256"));
    Pin(numericsPath,Text(current,"outputSourceSha256"));
    foreach(var path in new[]{statisticsPath,numericsPath,"src/projects/dw.tools.math.statistics/StreamingMoments64.cs"})
        Need(Hash(path)==Text(current.GetProperty("currentInputHashes"),path),"Current kernel source identity.");

    string[] names=["dw.quantities","dw.tools.math.ir","dw.tools.math.statistics","dw.tools.math.numerics"];
    string[] targets=["dw.tools.math.statistics","dw.tools.math.numerics"];
    string Built(string root,string assembly,string file)=>Path.Combine(root,"build/artifacts/bin",assembly,"Release/net11.0",file+".dll");
    var oldPaths=new Dictionary<string,string>(StringComparer.Ordinal);
    var baselinePaths=new Dictionary<string,string>(StringComparer.Ordinal);
    var currentPaths=new Dictionary<string,string>(StringComparer.Ordinal);
    foreach(var name in names)
    {
        var row=historical.GetProperty("assemblies").EnumerateArray().Single(x=>Text(x,"assemblyName")==name);
        Need(Text(row,"targetFramework")=="net11.0","Historical assembly framework.");
        var oldPath=Path.Combine(oldRoot,Text(row,"targetPath"));
        Need(Path.GetFullPath(oldPath)==Path.GetFullPath(Built(oldRoot,name,name)),"Historical producer path.");
        oldPaths.Add(name,Pin(oldPath,Text(row,"sha256")));
        var baselineDigest=Text(baseline.GetProperty("binaryHashes"),name);
        var currentDigest=Text(current.GetProperty("binaryHashes"),name);
        baselinePaths.Add(name,Pin(Built(baselineRoot,name,name),baselineDigest));
        currentPaths.Add(name,Pin(Built(currentRoot,name,name),currentDigest));
        Pin(Built(baselineRoot,"dw.tools.math.benchmarks",name),baselineDigest);
        Pin(Built(currentRoot,"dw.tools.math.benchmarks",name),currentDigest);
    }
    var oldContext=new AssemblyLoadContext("rs527-historical",isCollectible:true);
    var baselineContext=new AssemblyLoadContext("rs527-pre-green",isCollectible:true);
    var currentContext=new AssemblyLoadContext("rs527-combined",isCollectible:true);
    string Digest(string[] rows)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",rows))));
    void CheckSurface(string[] expected,string[] actual,string label)
    {
        Need(expected.Length>0 && expected.SequenceEqual(actual,StringComparer.Ordinal),"Scoped surface mismatch "+label);
    }
    void Reject(Action action,string label)
    {
        try{action();}catch(InvalidDataException){Console.WriteLine("MATH-RS527-NEGATIVE|"+label+"|PASS");return;}
        throw new InvalidDataException("Negative control accepted: "+label);
    }
    try
    {
        Dictionary<string,Assembly> Load(AssemblyLoadContext context,Dictionary<string,string> paths)
        {
            var result=new Dictionary<string,Assembly>(StringComparer.Ordinal);
            foreach(var name in names)
            {
                var assembly=context.LoadFromAssemblyPath(paths[name]);
                Need(assembly.GetName().Name==name && AssemblyLoadContext.GetLoadContext(assembly)==context &&
                    Path.GetFullPath(assembly.Location)==paths[name] && Hash(assembly.Location)==pins[paths[name]],"Loaded identity "+name);
                result.Add(name,assembly);
            }
            return result;
        }
        var old=Load(oldContext,oldPaths);
        var before=Load(baselineContext,baselinePaths);
        var after=Load(currentContext,currentPaths);
        int totalTypes=0,totalEntries=0;
        foreach(var name in targets)
        {
            Need(old[name].FullName==before[name].FullName && before[name].FullName==after[name].FullName,
                "Scoped assembly identity "+name);
            var expected=Surface(old[name]);
            var baselineSurface=Surface(before[name]);
            var actual=Surface(after[name]);
            CheckSurface(expected,baselineSurface,name+"/pre-green");
            CheckSurface(expected,actual,name+"/combined");
            int types=old[name].GetExportedTypes().Length;
            Need(types>0 && before[name].GetExportedTypes().Length==types && after[name].GetExportedTypes().Length==types,"Exported type roster.");
            totalTypes+=types;totalEntries+=expected.Length;
            Console.WriteLine("MATH-RS527-SURFACE|assembly="+name+"|types="+types+"|entries="+expected.Length+
                "|sha256="+Digest(expected)+"|differences=0|PASS");
        }
        var control=Surface(after[targets[0]]);
        Reject(()=>CheckSurface(control,control[..^1],"missing member"),"altered-surface");
        var wrong=Text(current.GetProperty("binaryHashes"),"dw.tools.math.statistics");
        Reject(()=>Pin(currentPaths["dw.tools.math.numerics"],wrong),"substituted-binary");
        Console.WriteLine("MATH-RS527-API|contexts=3|scopedAssemblies=2|types="+totalTypes+"|surfaceEntries="+totalEntries+
            "|differences=0|completeApi=false|abi=false|PASS");
    }
    finally{oldContext.Unload();baselineContext.Unload();currentContext.Unload();}

    string[] ids=["math.quantity.exact-pipeline.evaluate","math.replay.try-evaluate","math.ir.canonical.encode","math.ir.hash.semantic"];
    string[] fingerprints=["2d0a6e50c25ec8a6fe0fd66c57480c62af20ebeb8552a7c8f52579de2e228fff",
        "8aa8781f285cb4b36bdd7eda6bedada37ee9bba5095de72f564e95b99e50e5ce",
        "ec4026982c019292a25cf8a683210890ce30d6cd3da8bc0c58c069a324345676",
        "bee43baf778153e5d26959e8c803de9fc25df0026c65aa40f55f16dd189a621c"];
    void CheckDiscovery(JsonElement manifest)
    {
        var capabilities=manifest.GetProperty("capabilities").EnumerateArray().ToArray();
        Need(capabilities.Length==4 && capabilities.Select(x=>Text(x,"capabilityId")).ToHashSet(StringComparer.Ordinal).SetEquals(ids) &&
            manifest.GetProperty("brokerCandidateIds").GetArrayLength()==0,"Admitted Discovery roster.");
        for(int i=0;i<ids.Length;i++)
        {
            var capability=capabilities.Single(x=>Text(x,"capabilityId")==ids[i]);
            var binding=capability.GetProperty("binding");
            var signature=Text(binding,"canonicalSignature");
            Need(Text(capability,"exposure")=="AgentCallable" && capability.GetProperty("legacyIds").GetArrayLength()==0 &&
                Text(binding,"assembly")==(i<2?"dw.tools.math.composition":"dw.tools.math.ir") &&
                Text(binding,"fingerprint")==fingerprints[i] &&
                Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(signature)))==fingerprints[i],
                "Admitted binding fingerprint "+ids[i]);
        }
    }
    const string canonicalPath="docs/discovery/qualification/m8-discovery-manifest.json";
    const string bundlePath=".agents/skills/dw-tools-math/references/manifest.json";
    var canonicalText=File.ReadAllText(canonicalPath);
    using var canonical=JsonDocument.Parse(canonicalText);
    using var bundle=JsonDocument.Parse(File.ReadAllText(bundlePath));
    CheckDiscovery(canonical.RootElement);
    CheckDiscovery(bundle.RootElement);
    Need(JsonElement.DeepEquals(canonical.RootElement,bundle.RootElement),"Canonical and bundled Discovery parity.");
    using var candidates=JsonDocument.Parse(File.ReadAllText("docs/discovery/agent-surface-candidates.json"));
    var policy=candidates.RootElement;
    Need(policy.GetProperty("proposed_agent_callable_seed").EnumerateArray().Select(x=>Text(x,"capabilityId"))
        .ToHashSet(StringComparer.Ordinal).SetEquals(ids),"Existing selected seed.");
    var deferred=policy.GetProperty("deferred_agent_operations").EnumerateArray().Select(x=>Text(x,"capabilityId")).ToHashSet(StringComparer.Ordinal);
    Need(deferred.SetEquals(new[]{"math.numerics.matrix.multiply","math.numerics.vector.dot","math.numerics.matrix.solve"}),
        "Existing deferred numerical operations.");
    using var substituted=JsonDocument.Parse(canonicalText.Replace(ids[0],"math.numerics.matrix.multiply",StringComparison.Ordinal));
    Reject(()=>CheckDiscovery(substituted.RootElement),"substituted-discovery-id");
    Need(pins.All(x=>Hash(x.Key)==x.Value),"Retained artifact drift.");
    Console.WriteLine("MATH-RS527-KERNEL-COMPATIBILITY|contexts=3|scopedAssemblies=2|differences=0|admittedCapabilities=4|addedAgentCallable=0|brokerReady=0|deferredNumerics=3|negativeControls=3|completeApi=false|abi=false|rebuild=false|productionChanged=false|publication=false|PASS");
}

static void CheckRetainedC03Compatibility()
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    CultureInfo.CurrentUICulture=CultureInfo.InvariantCulture;
    var pins=new Dictionary<string,string>(StringComparer.Ordinal);
    string Pin(string path,string digest)
    {
        path=Path.GetFullPath(path);
        Need(digest.Length==64 && Hash(path)==digest,"Retained artifact identity "+path);
        if(pins.TryGetValue(path,out var prior))Need(prior==digest,"Conflicting artifact identity.");
        else pins.Add(path,digest);
        return path;
    }
    const string irOld="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
    const string irNew="build/artifacts/m12-integrated-generated-json-9c2734522601";
    const string codecsOld="build/artifacts/m12-codecs-red-585714a508a3";
    const string randomOld="build/artifacts/m12-splitmix64-red-5040a22ac243";
    using var historicalIr=JsonDocument.Parse(File.ReadAllText(Pin(Path.Combine(irOld,"baseline-report.json"),"e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e")));
    using var integratedIr=JsonDocument.Parse(File.ReadAllText(Pin(Path.Combine(irNew,"json-report.json"),"a2a29e8dbb06c025d0cf0d86480354127b0416903c9ca0f004535ccfa0dea0f0")));
    using var historicalCodecs=JsonDocument.Parse(File.ReadAllText(Pin(Path.Combine(codecsOld,"baseline-report.json"),"20f868e96e3b1bd9b90767e4646cff478d4f18af34c8704ab230a6a495419025")));
    using var historicalRandom=JsonDocument.Parse(File.ReadAllText(Pin(Path.Combine(randomOld,"baseline-report.json"),"7bfbb8e9c48553babc9d0d244316f6e3232faf3add930f0d0e9745ca9aa5a63c")));
    foreach(var doc in new[]{historicalIr,integratedIr,historicalCodecs,historicalRandom})
    {
        var report=doc.RootElement;
        Need(Text(report,"sdk")=="11.0.100" && Text(report,"tfm")=="net11.0" &&
            report.GetProperty("lockedRestore").GetBoolean() && report.GetProperty("auditEnabled").GetBoolean() &&
            !report.GetProperty("publication").GetBoolean(),"Retained graph scope.");
    }
    foreach(var row in integratedIr.RootElement.GetProperty("sourceHashes").EnumerateObject())
        Pin(row.Name,row.Value.GetString()!);
    string Built(string root,string assembly,string file)=>Path.Combine(root,"build/artifacts/bin",assembly,"Release/net11.0",file+".dll");
    string Digest(string[] rows)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",rows))));
    void CheckSurface(string[] expected,string[] actual,string label)
    {
        Need(expected.Length>0 && expected.SequenceEqual(actual,StringComparer.Ordinal),"Scoped surface mismatch "+label);
    }
    void Reject(Action action,string label)
    {
        try{action();}catch(InvalidDataException){Console.WriteLine("MATH-RS559-NEGATIVE|"+label+"|PASS");return;}
        throw new InvalidDataException("Negative control accepted: "+label);
    }
    string[]? control=null;
    foreach(var scope in new[]{"ir","codecs","statistics"})
    {
        string target="dw.tools.math."+scope;
        string[] names=scope=="codecs"?["dw.quantities","dw.tools.math.ir",target]:["dw.quantities",target];
        var oldReport=scope=="ir"?historicalIr.RootElement:scope=="codecs"?historicalCodecs.RootElement:historicalRandom.RootElement;
        var oldRoot=scope=="ir"?irOld:scope=="codecs"?codecsOld:randomOld;
        var oldPaths=new Dictionary<string,string>(StringComparer.Ordinal);
        var currentPaths=new Dictionary<string,string>(StringComparer.Ordinal);
        foreach(var name in names)
        {
            var oldDigest=Text(oldReport.GetProperty("binaryHashes"),name);
            oldPaths.Add(name,Pin(Built(oldRoot,name,name),oldDigest));
            if(scope=="ir")
            {
                var digest=Text(integratedIr.RootElement.GetProperty("binaryHashes"),name);
                currentPaths.Add(name,Pin(Path.Combine(irNew,"qualified",name+".dll"),digest));
                Pin(Built(irNew,"probe",name),digest);
                if(name==target)Need(digest!=oldDigest,"Integrated IR binary differs.");
            }
            else
            {
                var path=Built(".",name,name);
                var digest=Hash(path);
                currentPaths.Add(name,Pin(path,digest));
                Pin(Built(".",target+".tests",name),digest);
            }
        }
        var oldContext=new AssemblyLoadContext("rs559-old-"+scope,isCollectible:true);
        var currentContext=new AssemblyLoadContext("rs559-current-"+scope,isCollectible:true);
        try
        {
            Assembly Load(AssemblyLoadContext context,Dictionary<string,string> paths)
            {
                Assembly? result=null;
                foreach(var name in names)
                {
                    var assembly=context.LoadFromAssemblyPath(paths[name]);
                    Need(assembly.GetName().Name==name && AssemblyLoadContext.GetLoadContext(assembly)==context &&
                        Path.GetFullPath(assembly.Location)==paths[name] && Hash(assembly.Location)==pins[paths[name]],"Loaded identity "+name);
                    result=assembly;
                }
                return result!;
            }
            var before=Load(oldContext,oldPaths);
            var after=Load(currentContext,currentPaths);
            Need(before.FullName==after.FullName,"Scoped assembly identity "+target);
            var expected=Surface(before);
            var actual=Surface(after);
            CheckSurface(expected,actual,target);
            int types=before.GetExportedTypes().Length;
            Need(types>0 && after.GetExportedTypes().Length==types,"Exported type roster.");
            control??=actual;
            Console.WriteLine("MATH-RS559-SURFACE|assembly="+target+"|types="+types+"|entries="+expected.Length+
                "|sha256="+Digest(expected)+"|differences=0|PASS");
        }
        finally{oldContext.Unload();currentContext.Unload();}
    }
    Need(control is {Length:>0},"Negative control roster.");
    Reject(()=>CheckSurface(control!,control![..^1],"missing member"),"altered-surface");
    Reject(()=>Pin(Path.Combine(irNew,"qualified/dw.tools.math.ir.dll"),Text(historicalIr.RootElement.GetProperty("binaryHashes"),"dw.tools.math.ir")),"substituted-binary");
    string[] ids=["math.quantity.exact-pipeline.evaluate","math.replay.try-evaluate","math.ir.canonical.encode","math.ir.hash.semantic"];
    string[] fingerprints=["2d0a6e50c25ec8a6fe0fd66c57480c62af20ebeb8552a7c8f52579de2e228fff",
        "8aa8781f285cb4b36bdd7eda6bedada37ee9bba5095de72f564e95b99e50e5ce",
        "ec4026982c019292a25cf8a683210890ce30d6cd3da8bc0c58c069a324345676",
        "bee43baf778153e5d26959e8c803de9fc25df0026c65aa40f55f16dd189a621c"];
    void CheckDiscovery(JsonElement manifest)
    {
        var capabilities=manifest.GetProperty("capabilities").EnumerateArray().ToArray();
        Need(capabilities.Length==4 && capabilities.Select(x=>Text(x,"capabilityId")).ToHashSet(StringComparer.Ordinal).SetEquals(ids) &&
            manifest.GetProperty("brokerCandidateIds").GetArrayLength()==0,"Admitted Discovery roster.");
        for(int i=0;i<ids.Length;i++)
        {
            var capability=capabilities.Single(x=>Text(x,"capabilityId")==ids[i]);
            var binding=capability.GetProperty("binding");
            var signature=Text(binding,"canonicalSignature");
            Need(Text(capability,"exposure")=="AgentCallable" && capability.GetProperty("legacyIds").GetArrayLength()==0 &&
                Text(binding,"assembly")==(i<2?"dw.tools.math.composition":"dw.tools.math.ir") &&
                Text(binding,"fingerprint")==fingerprints[i] &&
                Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(signature)))==fingerprints[i],
                "Admitted binding fingerprint "+ids[i]);
        }
    }
    const string canonicalPath="docs/discovery/qualification/m8-discovery-manifest.json";
    const string bundlePath=".agents/skills/dw-tools-math/references/manifest.json";
    var canonicalText=File.ReadAllText(canonicalPath);
    using var canonical=JsonDocument.Parse(canonicalText);
    using var bundle=JsonDocument.Parse(File.ReadAllText(bundlePath));
    CheckDiscovery(canonical.RootElement);
    CheckDiscovery(bundle.RootElement);
    Need(JsonElement.DeepEquals(canonical.RootElement,bundle.RootElement),"Canonical and bundled Discovery parity.");
    using var candidates=JsonDocument.Parse(File.ReadAllText("docs/discovery/agent-surface-candidates.json"));
    var policy=candidates.RootElement;
    Need(policy.GetProperty("proposed_agent_callable_seed").EnumerateArray().Select(x=>Text(x,"capabilityId"))
        .ToHashSet(StringComparer.Ordinal).SetEquals(ids),"Existing selected seed.");
    var deferred=policy.GetProperty("deferred_agent_operations").EnumerateArray().Select(x=>Text(x,"capabilityId")).ToHashSet(StringComparer.Ordinal);
    Need(deferred.SetEquals(new[]{"math.numerics.matrix.multiply","math.numerics.vector.dot","math.numerics.matrix.solve"}),
        "Existing deferred numerical operations.");
    using var substituted=JsonDocument.Parse(canonicalText.Replace(ids[0],"math.numerics.matrix.multiply",StringComparison.Ordinal));
    Reject(()=>CheckDiscovery(substituted.RootElement),"substituted-discovery-id");
    Need(pins.All(x=>Hash(x.Key)==x.Value),"Retained artifact drift.");
    Console.WriteLine("MATH-RS559-C03-COMPATIBILITY|contexts=6|scopedAssemblies=3|differences=0|admittedCapabilities=4|addedAgentCallable=0|brokerReady=0|deferredNumerics=3|negativeControls=3|completeApi=false|abi=false|rebuild=false|productionChanged=false|publication=false|PASS");
}

static void CheckModernizedCandidateCompatibility()
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    CultureInfo.CurrentUICulture=CultureInfo.InvariantCulture;
    const string candidateRoot="build/artifacts/m12-rs573-f5991b07b064";
    const string version="20260.20261202.1001-rs573";
    var expected=new (string Id,string SolutionHash,string CandidateHash,string ArchiveHash)[]
    {
        ("dw.quantities","a4ac110dd1cb39901ca463dfc69592de39c99835437c509a5377f74e1d652891","fd7b8266638fc71132e7f3b9cc6846f2a40bd69d838e0ace556fb65798a19be2","4fcef1c3519f66af63be245e52d2dabc6993026a9a804d86aeddf8e22654f9b7"),
        ("dw.quantities.expression","dfd58bfb154223ce6a4873a23448a9c5c95b161a16d73e9ddc43f05cdb5bd8c1","c685ffb414aa432604b262347615fcab1faecaf54370e0d70b9b8b0bdff581ba","f4f63e0d227734a7eb71b6959a8a3f15cd5bfbbf3079cd5e829da400302820fd"),
        ("dw.quantities.standard","29227a3a999d3a254a2bcf4d7692d695649d40f847031db196c454c0137d9b19","a4e86180f07557751ff3fc6db448d4881f84fe7b439018d4fa6974a376b6b825","afeec005891050d12076163887397442a8d78f8a31c9882104cb4b24b8f2cf48"),
        ("dw.tools.math.analysis","8c6f5bd9c9076d0162914296e063f6a07022310eaa20e3a57cf377644d962b76","6b78fbaf3f9c083417be04316820d980db3a74cd56b8dc10eeb65a87fd91f3a6","f735bd721810b1a1515a495382f882e85da783f385400ee920a64b07e0686057"),
        ("dw.tools.math.ir","cef01f5be10978bfc6ba3908e33d7c299689e8061ef89c94ff12d35c94779d8c","52699c6d320ae1e39e3127e5be14d1b43af34c6e34e323f467a70629c5946cc6","eedb75c3d8bba107772fb297719aa5941ac7f7a5def44fa03f84333bc489eb32"),
        ("dw.tools.math.codecs","6ebdf8553faecc02dc4b8f86d0527e29c8d3d3b21f7ba409a70a39e0dfd033bc","6896061f6bf2cdd9c6f8b0d400f0a9ace07bed675028f57a50a6c8d38ef3b86b","f2f2e751c40f254b9d8e80b8784e2322d7f3a0c83605952b685651a680958935"),
        ("dw.tools.math.composition","8f8dda2fce0ac2e0b766e87a113eec3048cefd024f08a69e2fdfc7da6fe6e0de","e81e22321d18baf8a227ca6bef80909593e74c47c403b7a8b305cfbd4c052ce4","39221ec04092f25daea2510f086696713e2257a460aa385eb75d3d3e88b3f711"),
        ("dw.tools.math.numerics","06616a9142b679a2f5d8f427e8ca2678a23620b27f84251665021bbbad441a0b","d4e2a813038e37332e55e6539666cdca491c0b81a5cb6bf4548477abaed60ce8","b25a004ea61f0d1ecaff109f050822bb4966411f49d237bf02481ead87efdc98"),
        ("dw.tools.math.symbolics","9a2666e0d5e6e6f43e2d04aa5b4ed95e4c30b9cd4d78cf1bd957ef3de44cbc5b","132b6a01a0b052c1408f3677db496fb10f8eb8f937149de258880c0a16517e9e","9023038620c834065130003983ca0fc92db66e13978068e9b052caee9b25ef86"),
        ("dw.tools.math.distribution","00aabadc579e5382bda682102150d700770c6f351fcb2bad368bf9fd65c9d30b","1644e236b10481cd35ac75b0756ade72dd500d842a7214ae65bfccdcb8761d29","b46ddead4d9e6679e7c1c23427b8964a64eb5a896e21561a5865055973c1bea0"),
        ("dw.tools.math.foundation","0cb3cba035be2f356ffea38dfff5c4e5f8625c17ae279470b31ed2d8ac04ff5a","6e014b70916e242cf125467eec17b72e81514c3a6828e03e7b9fc01fdb366079","55398acc892de5b9d20682b4c751f0aae0c08bb135f2074bf1a4d8eb436760f7"),
        ("dw.tools.math.scientific","ccd639113754cc1f671742b65a3d5d6e01261d9d2d56dfd857d5b2b05e0c51c6","9f3e0d68530d043614d55f1fe6e6cf10dd9fc30eae7b840d97ed3c2aa1a110d3","d6b9176c38663636b4073997bc9158b36bc04ec7c16c0a8c3aa3961191b96b70"),
        ("dw.tools.math.statistics","688a0590195a2e5fba2682b11305698c5115f6eec07c890d1c65d8bad7e696a0","f04ef802fdc197a8ad2f30be14331e38aca49071e808f40568e8f288543de8d9","3f5dc4888447324bcee21e7dacd646ac9755e5f7b106b76af7d692568f6d884f")
    };
    var historical=new Dictionary<string,(int Types,int Entries,string Hash)>(StringComparer.Ordinal)
    {
        ["dw.quantities"]=(19,225,"45f237b95101a51db076224d8c75daecada0774165e74a2e8cfac9efc120a778"),
        ["dw.tools.math.statistics"]=(23,333,"dd0692b03eef7298940529d41a05fea784b1443c7d3670296e28e8202f54c02e"),
        ["dw.tools.math.numerics"]=(18,244,"645a1eed87f279a22e5c1321061d7786b6085fb58a90b24777ae9ee3f6eea03e"),
        ["dw.tools.math.ir"]=(19,235,"8f08070488cba206dc1c241de71b15e625c77d645a4a805311062262401c1cf3"),
        ["dw.tools.math.codecs"]=(31,509,"63e08e114d32203dee1df842e9debea7c7dc8f616916674e88549558e705085d")
    };
    string Digest(string[] rows)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",rows))));
    string Built(string root,string id)=>Path.GetFullPath(Path.Combine(root,"build/artifacts/bin",id,"Release/net11.0",id+".dll"));
    string Pin(string path,string digest)
    {
        Need(Hash(path)==digest,"Retained binary/archive identity "+path);
        return path;
    }
    void Reject(Action action,string label)
    {
        try{action();}catch(InvalidDataException){Console.WriteLine("MATH-RS575-NEGATIVE|"+label+"|PASS");return;}
        throw new InvalidDataException("Negative control accepted: "+label);
    }
    void CheckSurface(string[] left,string[] right,string label)
    {
        Need(left.SequenceEqual(right,StringComparer.Ordinal),"Surface mismatch "+label);
    }
    var solutionContext=new AssemblyLoadContext("rs575-solution",isCollectible:true);
    var candidateContext=new AssemblyLoadContext("rs575-candidate",isCollectible:true);
    var solution=new Dictionary<string,Assembly>(StringComparer.Ordinal);
    var candidateAssemblies575=new Dictionary<string,Assembly>(StringComparer.Ordinal);
    string[]? control=null;
    try
    {
        foreach(var row in expected)
        {
            var solutionPath=Pin(Built(".",row.Id),row.SolutionHash);
            var candidatePath=Pin(Built(Path.Combine(candidateRoot,"producer"),row.Id),row.CandidateHash);
            Pin(Path.Combine(candidateRoot,"feed",row.Id+"."+version+".nupkg"),row.ArchiveHash);
            var before=solutionContext.LoadFromAssemblyPath(solutionPath);
            var after=candidateContext.LoadFromAssemblyPath(candidatePath);
            Need(before.GetName().Name==row.Id&&after.GetName().Name==row.Id&&
                AssemblyLoadContext.GetLoadContext(before)==solutionContext&&AssemblyLoadContext.GetLoadContext(after)==candidateContext&&
                before.Location==solutionPath&&after.Location==candidatePath,"Loaded assembly identity "+row.Id);
            solution.Add(row.Id,before);candidateAssemblies575.Add(row.Id,after);
        }
        foreach(var row in expected)
        {
            var before=solution[row.Id];var after=candidateAssemblies575[row.Id];
            var left=Surface(before);var right=Surface(after);
            CheckSurface(left,right,row.Id);
            int types=before.GetExportedTypes().Length;
            Need(types==after.GetExportedTypes().Length,"Exported type roster "+row.Id);
            var digest=Digest(left);
            if(historical.TryGetValue(row.Id,out var prior))
                Need(types==prior.Types&&left.Length==prior.Entries&&digest==prior.Hash,"Historical scoped surface "+row.Id);
            if(left.Length>0)control??=left;
            Console.WriteLine("MATH-RS575-SURFACE|assembly="+row.Id+"|types="+types+"|entries="+left.Length+
                "|sha256="+digest+"|historical="+(historical.ContainsKey(row.Id)?"true":"false")+"|differences=0|PASS");
        }
        Need(control is {Length:>0},"Negative control roster.");
        Reject(()=>CheckSurface(control!,control![..^1],"missing member"),"altered-surface");
        var first=expected[0];
        Reject(()=>Pin(Built(".",first.Id),new string('0',64)),"substituted-binary");
    }
    finally{solutionContext.Unload();candidateContext.Unload();}
    string[] ids=["math.quantity.exact-pipeline.evaluate","math.replay.try-evaluate","math.ir.canonical.encode","math.ir.hash.semantic"];
    string[] fingerprints=["2d0a6e50c25ec8a6fe0fd66c57480c62af20ebeb8552a7c8f52579de2e228fff",
        "8aa8781f285cb4b36bdd7eda6bedada37ee9bba5095de72f564e95b99e50e5ce",
        "ec4026982c019292a25cf8a683210890ce30d6cd3da8bc0c58c069a324345676",
        "bee43baf778153e5d26959e8c803de9fc25df0026c65aa40f55f16dd189a621c"];
    void CheckDiscovery(JsonElement manifest)
    {
        var capabilities=manifest.GetProperty("capabilities").EnumerateArray().ToArray();
        Need(capabilities.Length==4 && capabilities.Select(x=>Text(x,"capabilityId")).ToHashSet(StringComparer.Ordinal).SetEquals(ids) &&
            manifest.GetProperty("brokerCandidateIds").GetArrayLength()==0,"Admitted Discovery roster.");
        for(int i=0;i<ids.Length;i++)
        {
            var capability=capabilities.Single(x=>Text(x,"capabilityId")==ids[i]);
            var binding=capability.GetProperty("binding");
            var signature=Text(binding,"canonicalSignature");
            Need(Text(capability,"exposure")=="AgentCallable" && capability.GetProperty("legacyIds").GetArrayLength()==0 &&
                Text(binding,"assembly")==(i<2?"dw.tools.math.composition":"dw.tools.math.ir") &&
                Text(binding,"fingerprint")==fingerprints[i] &&
                Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(signature)))==fingerprints[i],
                "Admitted binding fingerprint "+ids[i]);
        }
    }
    const string canonicalPath="docs/discovery/qualification/m8-discovery-manifest.json";
    const string bundlePath=".agents/skills/dw-tools-math/references/manifest.json";
    var canonicalText=File.ReadAllText(canonicalPath);
    using var canonical=JsonDocument.Parse(canonicalText);
    using var bundle=JsonDocument.Parse(File.ReadAllText(bundlePath));
    CheckDiscovery(canonical.RootElement);
    CheckDiscovery(bundle.RootElement);
    Need(JsonElement.DeepEquals(canonical.RootElement,bundle.RootElement),"Canonical and bundled Discovery parity.");
    using var discoveryCandidates575=JsonDocument.Parse(File.ReadAllText("docs/discovery/agent-surface-candidates.json"));
    var policy=discoveryCandidates575.RootElement;
    Need(policy.GetProperty("proposed_agent_callable_seed").EnumerateArray().Select(x=>Text(x,"capabilityId"))
        .ToHashSet(StringComparer.Ordinal).SetEquals(ids),"Existing selected seed.");
    var deferred=policy.GetProperty("deferred_agent_operations").EnumerateArray().Select(x=>Text(x,"capabilityId")).ToHashSet(StringComparer.Ordinal);
    Need(deferred.SetEquals(new[]{"math.numerics.matrix.multiply","math.numerics.vector.dot","math.numerics.matrix.solve"}),
        "Existing deferred numerical operations.");
    using var substituted=JsonDocument.Parse(canonicalText.Replace(ids[0],"math.numerics.matrix.multiply",StringComparison.Ordinal));
    Reject(()=>CheckDiscovery(substituted.RootElement),"substituted-discovery-id");

    foreach(var row in expected)
    {
        Pin(Built(".",row.Id),row.SolutionHash);
        Pin(Built(Path.Combine(candidateRoot,"producer"),row.Id),row.CandidateHash);
    }
    Console.WriteLine("MATH-RS575-CANDIDATE-COMPATIBILITY|contexts=2|assemblies=13|historicalAssemblies=5|differences=0|admittedCapabilities=4|addedAgentCallable=0|brokerReady=0|deferredNumerics=3|negativeControls=3|completeApi=false|abi=false|rebuild=false|publication=false|PASS");
}
