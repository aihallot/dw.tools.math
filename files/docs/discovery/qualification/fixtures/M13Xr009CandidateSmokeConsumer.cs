using System.Security.Cryptography;
using Dw.Tools.NuGet;

static void Need(bool condition,string message)
{
    if(!condition)throw new InvalidDataException("MATH-RS1031: "+message);
}
var assembly=typeof(DotNetAssemblyMetadataReader).Assembly;
using(var file=File.OpenRead(assembly.Location))
    Need(Convert.ToHexStringLower(SHA256.HashData(file))=="7223117f1582a81f87b8cfbca5c1974d125b996ecbaed1a7a5d8b853f8684db5","Loaded provider identity.");
var policy=DotNetApiAccountingPolicy.Default;
var selector=new DotNetApiMethodAttributeSelector(new DotNetApiAssemblyScope("dw.discovery","1.0.0.0","",null,true),"Dw.Discovery","DiscoveryCandidateAttribute");
ReadOnlyMemory<byte> invalid=ReadOnlyMemory<byte>.Empty;
Need(DotNetAssemblyMetadataReader.ReadApiAccounting(invalid,policy,CancellationToken.None) is DotNetApiAccountingOutcome.Failure,"Legacy invalid input refusal.");
Need(DotNetAssemblyMetadataReader.ReadApiAccounting(invalid,policy,selector,CancellationToken.None) is DotNetApiAccountingOutcome.Failure,"Additive selector invalid input refusal.");
// Compile against the additive inventory property and typed fact contract.
static string? First(DotNetApiAccountingInventory inventory) => inventory.MethodAttributeFacts?.FirstOrDefault()?.FirstArgument;
Need(typeof(DotNetApiMethodAttributeFact).Assembly==assembly && ((Func<DotNetApiAccountingInventory,string?>)First).Method.ReturnType==typeof(string),"Typed additive contract.");
using var cancelled=new CancellationTokenSource();
cancelled.Cancel();
var refused=false;
try { _=DotNetAssemblyMetadataReader.ReadApiAccounting(invalid,policy,selector,cancelled.Token); }
catch(OperationCanceledException) { refused=true; }
Need(refused,"Pre-cancellation.");
Need(AppDomain.CurrentDomain.GetAssemblies().All(a=>a.GetName().Name!="dw.discovery"),"No Discovery dependency loaded.");
Console.WriteLine("MATH-RS1031-API|legacy=true|selector=true|preCancelled=true|fixtureLoaded=false|PASS");
