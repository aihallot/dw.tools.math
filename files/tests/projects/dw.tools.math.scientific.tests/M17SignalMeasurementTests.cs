using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M17SignalMeasurementTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public void ObserveBoundedFftAndDftWithoutTimingThreshold()
    {
        const int calls=1000;
        using var sdk=Process.Start(new ProcessStartInfo("dotnet","--version")
        {
            UseShellExecute=false, RedirectStandardOutput=true
        }) ?? throw new InvalidOperationException("SDK process unavailable.");
        string version=sdk.StandardOutput.ReadToEnd().Trim();
        sdk.WaitForExit();
        Assert.AreEqual(0,sdk.ExitCode);
        TestContext.WriteLine($"SIGNAL_META source=93a32a77ed88bb66f9d9f95a69c5214543c118e3 sdk={version} runtime={RuntimeInformation.FrameworkDescription} os={RuntimeInformation.OSDescription} arch={RuntimeInformation.ProcessArchitecture} cpu={Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "unreported"} logicalCpu={Environment.ProcessorCount} configuration=Release frequency={Stopwatch.Frequency} calls={calls} warmup=100");
        foreach(int n in new[]{1,2,4,8,16,32})
        foreach(bool inverse in new[]{false,true})
        foreach(string fixture in new[]{"impulse","tone","mixed"})
        {
            var input=Enumerable.Range(0,n).Select(i=>fixture switch
            {
                "impulse" => i==0?Complex.One:Complex.Zero,
                "tone" => Complex.FromPolarCoordinates(1,2*global::System.Math.PI*i/n),
                _ => new Complex(i%5-2,i%7-3)
            }).ToArray();
            var fft=FiniteRadix2Fft64.Transform(input,inverse);
            var dft=FiniteSignal64.DirectDft(input,inverse);
            Assert.IsTrue(fft.Succeeded);
            Assert.IsTrue(dft.Succeeded);
            for(int k=0;k<n;k++)
            {
                Assert.AreEqual(dft.Bins![k].Real,fft.Bins![k].Real,1e-10);
                Assert.AreEqual(dft.Bins![k].Imaginary,fft.Bins![k].Imaginary,1e-10);
            }
            for(int i=0;i<100;i++)
            {
                GC.KeepAlive(FiniteRadix2Fft64.Transform(input,inverse));
                GC.KeepAlive(FiniteSignal64.DirectDft(input,inverse));
            }
            var observations=new (long Ticks,long Bytes)[2,7];
            for(int batch=0;batch<7;batch++)
            for(int slot=0;slot<2;slot++)
            {
                int algorithm=(batch+slot)%2;
                long bytes=GC.GetAllocatedBytesForCurrentThread();
                long start=Stopwatch.GetTimestamp();
                if(algorithm==0)
                    for(int i=0;i<calls;i++) GC.KeepAlive(FiniteRadix2Fft64.Transform(input,inverse));
                else
                    for(int i=0;i<calls;i++) GC.KeepAlive(FiniteSignal64.DirectDft(input,inverse));
                long ticks=Stopwatch.GetTimestamp()-start;
                bytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
                observations[algorithm,batch]=(ticks,bytes);
                TestContext.WriteLine($"SIGNAL_RAW n={n} inverse={inverse} fixture={fixture} batch={batch} algorithm={(algorithm==0?"fft":"dft")} ticks={ticks} bytes={bytes}");
            }
            Assert.IsTrue(FiniteRadix2Fft64.Transform(input,inverse).Succeeded);
            Assert.IsTrue(FiniteSignal64.DirectDft(input,inverse).Succeeded);
            for(int algorithm=0;algorithm<2;algorithm++)
            {
                var times=Enumerable.Range(0,7).Select(i=>observations[algorithm,i].Ticks*1e9/Stopwatch.Frequency/calls).Order().ToArray();
                var allocations=Enumerable.Range(0,7).Select(i=>(double)observations[algorithm,i].Bytes/calls).Order().ToArray();
                TestContext.WriteLine(FormattableString.Invariant($"SIGNAL_SUMMARY n={n} inverse={inverse} fixture={fixture} algorithm={(algorithm==0?"fft":"dft")} ns_min={times[0]:F3} ns_median={times[3]:F3} ns_max={times[6]:F3} bytes_min={allocations[0]:F3} bytes_median={allocations[3]:F3} bytes_max={allocations[6]:F3}"));
            }
        }
    }
}
