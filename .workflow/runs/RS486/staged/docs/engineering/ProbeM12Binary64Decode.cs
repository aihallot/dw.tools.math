#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string tool="tools/dw.tools.math.benchmarks";
const string product="src/projects/dw.quantities/ExactBinaryNumber.cs";
const string fixturePath="docs/engineering/fixtures/M12Binary64DecodeCorpus.cs";
const string driverPath="docs/engineering/ProbeM12Binary64Decode.cs";
const string originalReportSha="2d9ba912d9720a3049a2cee1782802f7be7161e31ed7661a9da7dceaa7675fdc";
const string retained="build/artifacts/m12-rational-red-3bc848aee565";
const string originalMethod="""
    public static ExactRational FromDouble(double value)
    {
        if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value));
        var bits = BitConverter.DoubleToUInt64Bits(value);
        var exponent = (int)((bits >> 52) & 0x7ff);
        var fraction = bits & 0x000f_ffff_ffff_ffff;
        var significand = new BigInteger(exponent == 0 ? fraction : fraction | (1UL << 52));
        if ((bits >> 63) != 0) significand = -significand;
        var power = exponent == 0 ? -1074 : exponent - 1023 - 52;
        return power >= 0
            ? new ExactRational(significand << power, BigInteger.One)
            : new ExactRational(significand, BigInteger.One << -power);
    }
""";
const string candidateMethod="""
    public static ExactRational FromDouble(double value)
    {
        if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value));
        var bits = BitConverter.DoubleToUInt64Bits(value);
        var exponent = (int)((bits >> 52) & 0x7ff);
        var fraction = bits & 0x000f_ffff_ffff_ffff;
        var magnitude = exponent == 0 ? fraction : fraction | (1UL << 52);
        if (magnitude == 0) return ExactRational.Zero;
        var power = exponent == 0 ? -1074 : exponent - 1023 - 52;
        if (power < 0)
        {
            var removable = Math.Min(-power, BitOperations.TrailingZeroCount(magnitude));
            magnitude >>= removable;
            power += removable;
        }
        var significand = new BigInteger(magnitude);
        if ((bits >> 63) != 0) significand = -significand;
        return power >= 0
            ? new ExactRational(significand << power, BigInteger.One)
            : new ExactRational(significand, BigInteger.One << -power);
    }
""";
var referencePath=Under(retained,"measurement-report.json");
Need(Hash(referencePath)==originalReportSha,"Retained RS478 report identity.");
var reference=Read(referencePath);
Need(S(reference,"sdk")=="11.0.100" && S(reference,"tfm")=="net11.0" && S(reference,"configuration")=="Release" &&
    B(reference,"auditEnabled") && !B(reference,"publication") && !B(reference,"performanceImprovementClaimed"),"Reference scope.");
var inputs=reference["inputHashes"]!.AsObject().ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(inputs.Count==31 && inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs"),"Input roster.");
foreach(var (path,digest) in inputs)
    Need(Hash(Under(".",path))==digest && Hash(Under(retained,path))==digest,"Reference input "+path);
const string protocolPath="docs/engineering/m12-rational-hot-paths-protocol-rs478.json";
Need(Hash(protocolPath)==S(reference,"protocolSha256") &&
    Hash("docs/engineering/ProbeM12BenchmarkMeasurements.cs")==S(reference,"driverSha256"),"Reference protocol/driver identity.");
var protocol=Read(protocolPath);
var workloads=Arr(protocol,"workloads").ToDictionary(x=>S(x,"id"),x=>I(x,"operationsPerBatch"),StringComparer.Ordinal);
Need(workloads.Count==8 && workloads["rational-compare-long"]==256,"Pinned workload roster.");
workloads.Add("binary64-decode-small-ordinary",2000);
workloads.Add("binary64-decode-subnormal-ordinary",256);
workloads.Add("binary64-decode-integer-ordinary",256);
workloads.Add("binary64-decode-dyadic-long",256);
var root=Path.GetFullPath(Path.Combine("build","artifacts","m12-binary64-decode-"+Guid.NewGuid().ToString("N")[..12]));
Directory.CreateDirectory(root);
var baseline=Path.Combine(root,"baseline");
var candidate=Path.Combine(root,"candidate");
var originalSource=File.ReadAllText(product);
var newline=originalSource.Contains("\r\n",StringComparison.Ordinal)?"\r\n":"\n";
string NativeLineEndings(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal).Replace("\n",newline,StringComparison.Ordinal);
var oldMethod=NativeLineEndings(originalMethod);
var newMethod=NativeLineEndings(candidateMethod);
Need(originalSource.Split(oldMethod,StringSplitOptions.None).Length==2,"Exact binary64 decoding anchor.");
var candidateSource=originalSource.Replace(oldMethod,newMethod,StringComparison.Ordinal);
Need(candidateSource.Replace(newMethod,oldMethod,StringComparison.Ordinal)==originalSource,"Only binary64 decode candidate delta.");
var program=File.ReadAllText(tool+"/Program.cs");
const string modeAnchor="if (args is [\"--startup\"])";
Need(program.Split(modeAnchor,StringSplitOptions.None).Length==2,"Benchmark startup anchor.");
var corpusMode="if (args is [\"--self-test-binary64-decode-corpus\"]){M12Binary64DecodeCorpus.Check();return;}\n";
var experimentProgram=program.Replace(modeAnchor,corpusMode+modeAnchor,StringComparison.Ordinal);
string PatchProgram(string text,string before,string after)
{
    before=before.Replace("\r\n","\n",StringComparison.Ordinal);
    after=after.Replace("\r\n","\n",StringComparison.Ordinal);
    Need(text.Split(before,StringSplitOptions.None).Length==2,"Decode workload anchor.");
    return text.Replace(before,after,StringComparison.Ordinal);
}
experimentProgram=experimentProgram.Replace("\r\n","\n",StringComparison.Ordinal);
experimentProgram=PatchProgram(experimentProgram,"""
    int LongCompare()=>longLeft.CompareTo(compareRight);
""","""
    int LongCompare()=>longLeft.CompareTo(compareRight);
    ExactRational SmallDecode()=>ExactBinaryNumber.FromDouble(1.1d);
    ExactRational SubnormalDecode()=>ExactBinaryNumber.FromDouble(double.Epsilon);
    ExactRational IntegerDecode()=>ExactBinaryNumber.FromDouble(Math.ScaleB(1d,900));
    ExactRational DyadicDecode()=>ExactBinaryNumber.FromDouble(Math.ScaleB(1d,-1000));
""");
experimentProgram=PatchProgram(experimentProgram,"""
    static void CheckCompare(int result)=>Need(result>0,"long-comparison");
""","""
    static void CheckCompare(int result)=>Need(result>0,"long-comparison");
    void CheckSmallDecode(ExactRational value)=>Check(value,2476979795053773L,2251799813685248L,"small-decode");
    void CheckSubnormalDecode(ExactRational value)=>Check(value,one,one<<1074,"subnormal-decode");
    void CheckIntegerDecode(ExactRational value)=>Check(value,one<<900,one,"integer-decode");
    void CheckDyadicDecode(ExactRational value)=>Check(value,one,one<<1000,"dyadic-decode");
""");
experimentProgram=PatchProgram(experimentProgram,"""
    CheckSmall(SmallProduct());CheckCancel(CancelProduct());CheckLong(LongProduct());CheckCompare(LongCompare());
""","""
    CheckSmall(SmallProduct());CheckCancel(CancelProduct());CheckLong(LongProduct());CheckCompare(LongCompare());
    CheckSmallDecode(SmallDecode());CheckSubnormalDecode(SubnormalDecode());CheckIntegerDecode(IntegerDecode());CheckDyadicDecode(DyadicDecode());
""");
experimentProgram=PatchProgram(experimentProgram,"""
    Measure("rational-compare-long",256,LongCompare,CheckCompare);
""","""
    Measure("rational-compare-long",256,LongCompare,CheckCompare);
    Measure("binary64-decode-small-ordinary",2000,SmallDecode,CheckSmallDecode);
    Measure("binary64-decode-subnormal-ordinary",256,SubnormalDecode,CheckSubnormalDecode);
    Measure("binary64-decode-integer-ordinary",256,IntegerDecode,CheckIntegerDecode);
    Measure("binary64-decode-dyadic-long",256,DyadicDecode,CheckDyadicDecode);
""");
experimentProgram=PatchProgram(experimentProgram,"""
MATH-RATIONAL-HOT-SELFTEST|workloads=8|additionalExactCases=6|negativeControls=11|PASS
""","""
MATH-RATIONAL-HOT-SELFTEST|workloads=12|additionalExactCases=6|negativeControls=11|PASS
""");
experimentProgram=PatchProgram(experimentProgram,"""
MATH-RATIONAL-HOT-MEASURE|workloads=8|warmupBatches=3|measuredBatches=7|samples=56|PASS
""","""
MATH-RATIONAL-HOT-MEASURE|workloads=12|warmupBatches=3|measuredBatches=7|samples=84|PASS
""");
var fixtureHash=Hash(fixturePath);
var identities=new Dictionary<string,Dictionary<string,string>>(StringComparer.Ordinal);
var built=new Dictionary<string,string>(StringComparer.Ordinal);
var sdks=new Dictionary<string,string>(StringComparer.Ordinal);
foreach(var (name,workspace) in new[]{("baseline",baseline),("candidate",candidate)})
{
    foreach(var (path,digest) in inputs)
    {
        var destination=Under(workspace,path);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(Under(retained,path),destination,overwrite:false);
        Need(Hash(destination)==digest,"Isolated copy "+path);
    }
    File.WriteAllText(Under(workspace,"Directory.Build.targets"),"<Project />\n");
    if(name=="candidate")File.WriteAllText(Under(workspace,product),candidateSource);
    File.WriteAllText(Under(workspace,tool+"/Program.cs"),experimentProgram);
    File.Copy(fixturePath,Under(workspace,tool+"/M12Binary64DecodeCorpus.cs"),overwrite:false);
    Need(Hash(Under(workspace,tool+"/M12Binary64DecodeCorpus.cs"))==fixtureHash,"Corpus copy.");
    var project=Under(workspace,tool+"/dw.tools.math.benchmarks.csproj");
    var sdk=Run(workspace,30000,"--version").Trim();
    Need(sdk=="11.0.100","Exact SDK.");sdks.Add(name,sdk);
    _=Run(workspace,180000,"restore",project,"--locked-mode","--configfile",Under(workspace,"NuGet.config"),
        "--packages",Under(workspace,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
    _=Run(workspace,180000,"build",project,"-c","Release","--no-restore","--no-incremental","-warnaserror");
    var binaries=new Dictionary<string,string>(StringComparer.Ordinal);
    foreach(var assembly in new[]{"dw.quantities","dw.tools.math.statistics","dw.tools.math.benchmarks"})
    {
        var producer=Under(workspace,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+assembly+".dll");
        var consumer=Under(workspace,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+assembly+".dll");
        var digest=Hash(producer);
        Need(Hash(consumer)==digest,"Producer/consumer binary identity.");
        binaries.Add(assembly,digest);
    }
    identities.Add(name,binaries);
    var executable=Under(workspace,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/dw.tools.math.benchmarks.dll");
    built.Add(name,executable);
    var oracle=Run(workspace,90000,executable,"--self-test-binary64-decode-corpus").Trim();
    Need(oracle=="MATH-RS486-DECODE-CORPUS|finite=24564|refused=6|PASS","Independent decode corpus "+name);
    Console.WriteLine("MATH-RS486-ORACLE|variant="+name+"|"+oracle);
    Need(Run(workspace,90000,executable,"--self-test-rational-hot-paths").Contains(
        "MATH-RATIONAL-HOT-SELFTEST|workloads=12|additionalExactCases=6|negativeControls=11|PASS",StringComparison.Ordinal),"Existing exact/refusal corpus "+name);
}
Need(Hash(Under(baseline,product))==inputs[product] &&
    Hash(Under(candidate,product))!=inputs[product] &&
    File.ReadAllText(Under(candidate,product))==candidateSource &&
    identities["baseline"]["dw.quantities"]!=identities["candidate"]["dw.quantities"],"Candidate source/binary delta.");
var measurementClock=Stopwatch.StartNew();
var samples=new List<Observation>();
var launches=new List<Launch>();
for(int pair=0;pair<3;pair++)
{
    var order=pair%2==0?new[]{"baseline","candidate"}:new[]{"candidate","baseline"};
    foreach(var variant in order)
    {
        var workspace=variant=="baseline"?baseline:candidate;
        int remaining=(int)(180000-measurementClock.ElapsedMilliseconds);
        Need(remaining>0,"Aggregate measurement budget.");
        var output=Run(workspace,Math.Min(90000,remaining),built[variant],"--measure-rational-hot-paths");
        Need(output.Contains("MATH-RATIONAL-HOT-SELFTEST|workloads=12|additionalExactCases=6|negativeControls=11|PASS",StringComparison.Ordinal) &&
            output.Contains("MATH-RATIONAL-HOT-MEASURE|workloads=12|warmupBatches=3|measuredBatches=7|samples=84|PASS",StringComparison.Ordinal),"Measured oracle "+variant);
        var host=Rows(output,"MATH-BENCH-HOST|").Single();
        var memory=Rows(output,"MATH-BENCH-MEMORY|").Single();
        Need(L(host,"stopwatchFrequency")>0 && I(host,"logicalProcessors")>0 && !string.IsNullOrWhiteSpace(S(host,"cpu")) &&
            L(memory,"workingSetBytes")>0 && L(memory,"peakWorkingSetBytes")>=L(memory,"workingSetBytes"),"Host/memory observation.");
        if(launches.Count!=0)
            foreach(var key in new[]{"framework","runtimeVersion","rid","os","architecture","cpu","logicalProcessors","stopwatchFrequency","gcServer","gcLatency","tieredCompilation","tieredPgo"})
                Need(JsonNode.DeepEquals(host[key],launches[0].Host[key]),"Paired host policy drift "+key);
        launches.Add(new(pair,variant,host,memory));
        var rows=Rows(output,"MATH-BENCH-SAMPLE|");
        Need(rows.Length==84,"Measurement sample roster.");
        foreach(var (workload,operations) in workloads)
        {
            var group=rows.Where(x=>S(x,"workload")==workload).ToArray();
            Need(group.Length==7 && group.Select(x=>I(x,"batch")).Order().SequenceEqual(Enumerable.Range(0,7)),"Batch roster "+workload);
            foreach(var row in group)
            {
                Need(I(row,"operations")==operations && L(row,"elapsedTicks")>0 && L(row,"allocatedBytes")>=0 &&
                    L(row,"frequency")==L(host,"stopwatchFrequency"),"Sample bounds.");
                samples.Add(new(pair,variant,workload,I(row,"batch"),operations,L(row,"elapsedTicks"),L(row,"frequency"),L(row,"allocatedBytes")));
            }
        }
    }
}
Need(measurementClock.ElapsedMilliseconds<=180000 && launches.Count==6 && samples.Count==504,"Paired measurement total.");
foreach(var (path,digest) in inputs)
{
    Need(Hash(Under(".",path))==digest && Hash(Under(retained,path))==digest,"Original input drift.");
    if(path!=tool+"/Program.cs")Need(Hash(Under(baseline,path))==digest,"Baseline drift.");
    if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(candidate,path))==digest,"Candidate unrelated drift.");
}
Need(File.ReadAllText(Under(candidate,product))==candidateSource &&
    File.ReadAllText(Under(baseline,tool+"/Program.cs"))==experimentProgram &&
    File.ReadAllText(Under(candidate,tool+"/Program.cs"))==experimentProgram &&
    Hash(Under(baseline,tool+"/M12Binary64DecodeCorpus.cs"))==fixtureHash &&
    Hash(Under(candidate,tool+"/M12Binary64DecodeCorpus.cs"))==fixtureHash,"Experiment source integrity.");
foreach(var (variant,workspace) in new[]{("baseline",baseline),("candidate",candidate)})
    foreach(var (assembly,digest) in identities[variant])
        Need(Hash(Under(workspace,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+assembly+".dll"))==digest &&
            Hash(Under(workspace,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+assembly+".dll"))==digest,"Measured binary drift.");
var comparisons=workloads.Keys.Select(workload=>
{
    var baselineRows=samples.Where(x=>x.Variant=="baseline" && x.Workload==workload).ToArray();
    var candidateRows=samples.Where(x=>x.Variant=="candidate" && x.Workload==workload).ToArray();
    Need(baselineRows.Length==21 && candidateRows.Length==21,"Paired workload roster.");
    var paired=Enumerable.Range(0,3).Select(pair=>
        Median(candidateRows.Where(x=>x.Pair==pair).Select(Ns))/Median(baselineRows.Where(x=>x.Pair==pair).Select(Ns))).ToArray();
    var baseAlloc=Median(baselineRows.Select(Bytes));var candAlloc=Median(candidateRows.Select(Bytes));
    Need(paired.All(x=>double.IsFinite(x)&&x>0) && double.IsFinite(baseAlloc) && double.IsFinite(candAlloc),"Finite comparison.");
    return new Comparison(workload,paired,Median(paired),Median(baselineRows.Select(Ns)),Median(candidateRows.Select(Ns)),baseAlloc,candAlloc);
}).ToArray();
var target=comparisons.Single(x=>x.Workload=="binary64-decode-dyadic-long");
var small=comparisons.Single(x=>x.Workload=="binary64-decode-small-ordinary");
var subnormal=comparisons.Single(x=>x.Workload=="binary64-decode-subnormal-ordinary");
var integer=comparisons.Single(x=>x.Workload=="binary64-decode-integer-ordinary");
static bool NonRegression(Comparison c)=>c.MedianPairedRatio<=1.15 && c.CandidateBytes<=c.BaselineBytes;
bool material=(target.BaselineBytes>0 && target.CandidateBytes<=target.BaselineBytes*0.75) || target.MedianPairedRatio<=0.80;
bool targetSafe=NonRegression(target);
bool smallSafe=NonRegression(small);
bool subnormalSafe=NonRegression(subnormal);
bool integerSafe=NonRegression(integer);
bool eligible=material && targetSafe && smallSafe && subnormalSafe && integerSafe;
var report=new
{
    schemaVersion=1,sourceReferenceSha256=originalReportSha,sourceCommit="b8faeefa286ad3081f067cd2d07e2477b1f17cba",
    sdk=sdks,tfm="net11.0",configuration="Release",inputHashes=inputs,fixtureSha256=fixtureHash,driverSha256=Hash(driverPath),
    baselineSourceSha256=Hash(Under(baseline,product)),candidateSourceSha256=Hash(Under(candidate,product)),
    experimentProgramSha256=Hash(Under(baseline,tool+"/Program.cs")),binaryHashes=identities,launches,samples,comparisons,
    experimentBaselineCommit="4de3381c91c393be74d2b7bea0f2d8ccf0ef2ac1",workloadPlan=workloads,oracleFinitePerBuild=24564,oracleRefusedPerBuild=6,
    material,targetSafe,smallSafe,subnormalSafe,integerSafe,eligible,measurementElapsedMilliseconds=measurementClock.ElapsedMilliseconds,
    lockedRestore=true,auditEnabled=true,productionChanged=false,publication=false
};
var bytes=JsonSerializer.SerializeToUtf8Bytes(report,new JsonSerializerOptions{WriteIndented=true});
Need(bytes.Length<=1048576,"Report size.");
var reportPath=Under(root,"comparison-report.json");
File.WriteAllBytes(reportPath,bytes);
foreach(var comparison in comparisons)Console.WriteLine("MATH-RS486-WORKLOAD|"+JsonSerializer.Serialize(comparison));
Console.WriteLine("MATH-RS486-DECODE|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Hash(reportPath)+"|reportBytes="+bytes.Length+"|pairs=3|samples=504|oracleFinitePerBuild=24564|oracleRefusedPerBuild=6"+
    "|material="+material.ToString().ToLowerInvariant()+"|targetSafe="+targetSafe.ToString().ToLowerInvariant()+
    "|smallSafe="+smallSafe.ToString().ToLowerInvariant()+"|subnormalSafe="+subnormalSafe.ToString().ToLowerInvariant()+"|integerSafe="+integerSafe.ToString().ToLowerInvariant()+
    "|eligible="+eligible.ToString().ToLowerInvariant()+"|productionChanged=false|audit=true|publication=false|PASS");

static string Under(string root,string path)
{
    Need(!Path.IsPathRooted(path) && !path.Contains('\\') && !path.Contains(':') &&
        !path.Split('/').Any(x=>x is "" or "." or ".."),"Unsafe relative path.");
    return Path.Combine(root,path);
}
static JsonObject Read(string path)=>JsonNode.Parse(File.ReadAllText(path))!.AsObject();
static JsonNode[] Arr(JsonNode n,string key)=>n[key]!.AsArray().Select(x=>x!).ToArray();
static string S(JsonNode n,string key)=>n[key]!.GetValue<string>();
static int I(JsonNode n,string key)=>n[key]!.GetValue<int>();
static long L(JsonNode n,string key)=>n[key]!.GetValue<long>();
static bool B(JsonNode n,string key)=>n[key]!.GetValue<bool>();
static JsonObject[] Rows(string output,string prefix)=>output.Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
    .Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).Select(x=>JsonNode.Parse(x[prefix.Length..])!.AsObject()).ToArray();
static string Hash(string path){using var stream=File.OpenRead(path);return Convert.ToHexStringLower(SHA256.HashData(stream));}
static void Need(bool condition,string reason){if(!condition)throw new InvalidDataException("RS486: "+reason);}
static double Median(IEnumerable<double> values)
{
    var sorted=values.Order().ToArray();
    Need(sorted.Length>0 && sorted.Length%2==1 && sorted.All(double.IsFinite),"Median roster.");
    return sorted[sorted.Length/2];
}
static double Ns(Observation row)=>(double)row.ElapsedTicks*1e9/row.Frequency/row.Operations;
static double Bytes(Observation row)=>(double)row.AllocatedBytes/row.Operations;
static string Run(string directory,int timeout,params string[] arguments)
{
    var info=new ProcessStartInfo("dotnet"){WorkingDirectory=directory,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
    info.Environment["NUGET_PACKAGES"]=Under(directory,"packages");
    info.Environment["NUGET_HTTP_CACHE_PATH"]=Under(directory,"http-cache");
    info.Environment["NUGET_PLUGINS_CACHE_PATH"]=Under(directory,"plugins-cache");
    foreach(var argument in arguments)info.ArgumentList.Add(argument);
    using var process=Process.Start(info)??throw new InvalidOperationException("dotnet unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(timeout)){process.Kill(entireProcessTree:true);throw new TimeoutException("dotnet "+arguments[0]);}
    var output=stdout.GetAwaiter().GetResult();var errors=stderr.GetAwaiter().GetResult();
    Need(output.Length<=1048576 && errors.Length<=1048576,"Process output bound.");
    if(process.ExitCode!=0)throw new InvalidDataException("dotnet failed: "+arguments[0]+"\n"+output+"\n"+errors);
    if(!arguments[0].EndsWith(".dll",StringComparison.Ordinal) && arguments[0]!="--version")Console.WriteLine(output);
    if(!string.IsNullOrWhiteSpace(errors))Console.WriteLine(errors);
    return output;
}
sealed record Observation(int Pair,string Variant,string Workload,int Batch,int Operations,long ElapsedTicks,long Frequency,long AllocatedBytes);
sealed record Launch(int Pair,string Variant,JsonObject Host,JsonObject Memory);
sealed record Comparison(string Workload,double[] PairedRatios,double MedianPairedRatio,double BaselineMedianNs,double CandidateMedianNs,double BaselineBytes,double CandidateBytes);
