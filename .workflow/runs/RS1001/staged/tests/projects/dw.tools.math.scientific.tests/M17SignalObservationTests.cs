using System.Diagnostics;
using System.Numerics;
using System.Text.Json;
using Dw.Tools.Math.Scientific;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M17SignalObservationTests
{
    private const string Ledger = "docs/planning/evidence/m17-signal-oracles-rs1001.json";
    private static string Root()
    {
        DirectoryInfo? d = new(AppContext.BaseDirectory);
        while (d is not null)
        {
            if (File.Exists(Path.Combine(d.FullName, "global.json")) && File.Exists(Path.Combine(d.FullName, Ledger))) return d.FullName;
            d = d.Parent;
        }
        throw new InvalidOperationException("Signal RED oracle ledger is required.");
    }

    private static JsonDocument Read() => JsonDocument.Parse(File.ReadAllText(Path.Combine(Root(), Ledger)));
    private static double[] Real(JsonElement e) => e.EnumerateArray().Select(v => v.GetDouble()).ToArray();
    private static Complex[] Pairs(JsonElement e) => e.EnumerateArray().Select(v => new Complex(v[0].GetDouble(), v[1].GetDouble())).ToArray();
    private static void Near(double expected, double observed, double tolerance)
    {
        Assert.IsTrue(double.IsFinite(observed));
        Assert.IsTrue(global::System.Math.Abs(expected - observed) <= tolerance, $"Expected {expected:R}, observed {observed:R}");
    }
    private static void NearComplex(Complex[] expected, Complex[] observed, double tolerance)
    {
        Assert.AreEqual(expected.Length, observed.Length);
        for (var k = 0; k < expected.Length; k++)
        {
            Near(expected[k].Real, observed[k].Real, tolerance);
            Near(expected[k].Imaginary, observed[k].Imaginary, tolerance);
        }
    }

    [TestMethod]
    public void RetainedSourcePinsResolveAtObservationCommit()
    {
        using var doc = Read();
        var e = doc.RootElement;
        string commit = e.GetProperty("sourceResultCommit").GetString()!;
        foreach (var pin in e.GetProperty("sourcePins").EnumerateArray())
        {
            using var process = new Process { StartInfo = new ProcessStartInfo { FileName = "git", WorkingDirectory = Root(), UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true } };
            foreach (var arg in new[] { "rev-parse", commit + ":" + pin.GetProperty("path").GetString() }) process.StartInfo.ArgumentList.Add(arg);
            Assert.IsTrue(process.Start());
            var output = process.StandardOutput.ReadToEndAsync();
            var errors = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(30000)) { process.Kill(entireProcessTree: true); throw new TimeoutException("Read-only Git inspection timed out."); }
            Assert.AreEqual(0, process.ExitCode, errors.GetAwaiter().GetResult());
            Assert.AreEqual(pin.GetProperty("blob").GetString(), output.GetAwaiter().GetResult().Trim());
        }
    }

    [TestMethod]
    public void IndependentAnalyticBinsAndInverseObserveDirectContract()
    {
        using var doc = Read();
        var e = doc.RootElement;
        double tolerance = e.GetProperty("tolerance").GetDouble();
        foreach (var fixture in e.GetProperty("dft").EnumerateArray())
        {
            var input = Pairs(fixture.GetProperty("input"));
            var expected = Pairs(fixture.GetProperty("expected"));
            var forward = FiniteSignal64.DirectDft(input);
            Assert.IsTrue(forward.Succeeded);
            Assert.IsFalse(forward.Inverse);
            Assert.IsFalse(forward.ErrorBoundGuaranteed);
            NearComplex(expected, forward.Bins!, tolerance);
            var inverse = FiniteSignal64.DirectDft(expected, inverse: true);
            Assert.IsTrue(inverse.Succeeded);
            Assert.IsTrue(inverse.Inverse);
            NearComplex(input, inverse.Bins!, tolerance);
        }
    }

    [TestMethod]
    public void RetainedBoundAndNonpartialCancellationAreNotExtended()
    {
        // Inspect the compiled public constants rather than comparing two compile-time literals.
        var signalType = typeof(FiniteSignal64);
        Assert.AreEqual(32, (int)signalType.GetField(nameof(FiniteSignal64.MaxSamplesPerInput))!.GetRawConstantValue()!);
        Assert.AreEqual(1e6d, (double)signalType.GetField(nameof(FiniteSignal64.MaxAbsInputComponent))!.GetRawConstantValue()!);
        Assert.AreEqual(4e13d, (double)signalType.GetField(nameof(FiniteSignal64.MaxAbsResultComponent))!.GetRawConstantValue()!);
        var oversized = FiniteSignal64.DirectDft(new Complex[33]);
        Assert.AreEqual(FiniteSignalStatus64.InvalidLength, oversized.Status);
        Assert.IsNull(oversized.Bins);
        var cancelled = FiniteSignal64.DirectDft([Complex.One], cancellationToken: new CancellationToken(true));
        Assert.AreEqual(FiniteSignalStatus64.Cancelled, cancelled.Status);
        Assert.IsNull(cancelled.Bins);
    }

    [TestMethod]
    public void ZeroExtendedConvolutionReferenceObservesRetainedKernel()
    {
        using var doc = Read();
        var e = doc.RootElement.GetProperty("convolution");
        var observed = FiniteSignal64.LinearConvolution(Real(e.GetProperty("first")), Real(e.GetProperty("second")));
        Assert.IsTrue(observed.Succeeded);
        Assert.IsFalse(observed.ErrorBoundGuaranteed);
        CollectionAssert.AreEqual(Real(e.GetProperty("expected")), observed.Samples!);
    }

    [TestMethod]
    public void CandidateCausalFirUsesZeroInitialStateAndInputLength()
    {
        using var doc = Read();
        var e = doc.RootElement.GetProperty("fir");
        var samples = Real(e.GetProperty("sample"));
        var taps = Real(e.GetProperty("coefficients"));
        var actual = Enumerable.Range(0, samples.Length).Select(n => Enumerable.Range(0, global::System.Math.Min(n + 1, taps.Length)).Sum(k => taps[k] * samples[n-k])).ToArray();
        CollectionAssert.AreEqual(Real(e.GetProperty("expected")), actual);
    }

    [TestMethod]
    public void CandidateUnshiftedSquaredMagnitudeIsNotPowerSpectralDensity()
    {
        using var doc = Read();
        var e = doc.RootElement.GetProperty("spectrum");
        var observed = FiniteSignal64.DirectDft(Pairs(e.GetProperty("sample")));
        Assert.IsTrue(observed.Succeeded);
        var expected = Real(e.GetProperty("squaredMagnitude"));
        Assert.AreEqual(expected.Length, observed.Bins!.Length);
        for (int k = 0; k < expected.Length; k++)
        {
            var bin = observed.Bins![k];
            Near(expected[k], bin.Real * bin.Real + bin.Imaginary * bin.Imaginary, 1e-10d);
        }
    }

    [TestMethod]
    public void CandidateRawAutocorrelationDoesNotImplyNormalization()
    {
        using var doc = Read();
        var e = doc.RootElement.GetProperty("autocorrelation");
        var samples = Real(e.GetProperty("sample"));
        var actual = Enumerable.Range(0, samples.Length).Select(lag => Enumerable.Range(0, samples.Length-lag).Sum(n => samples[n] * samples[n+lag])).ToArray();
        CollectionAssert.AreEqual(Real(e.GetProperty("nonnegativeLagRaw")), actual);
    }
}
