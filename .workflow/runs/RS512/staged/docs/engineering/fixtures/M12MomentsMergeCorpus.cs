using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Dw.Tools.Math.Statistics;

internal static class M12MomentsMergeCorpus
{
    // Private derived summary, deliberately not a public streaming checkpoint.
    private readonly record struct Partial(int Count,double Origin,double Offset,double M2);
    internal sealed record Workload(string Name,int Operations,Func<StreamingMomentsResult64> Compute,Action<StreamingMomentsResult64> Verify);
    private static void Need(bool ok,string label){if(!ok)throw new InvalidDataException("M12 moments merge: "+label);}
    private static double Finite(double value)=>double.IsFinite(value)?value:throw new ArithmeticException("Nonfinite private merge intermediate.");
    private static Partial Capture(StreamingMoments64 stream)
    {
        var snapshot=stream.Snapshot();
        Need(snapshot.Algorithm==StreamingMoments64.AlgorithmId,"Existing checkpoint identity.");
        return new(snapshot.Count,snapshot.Origin,snapshot.MeanOffset,snapshot.M2);
    }
    private static Partial Merge(Partial a,Partial b,int budget)
    {
        if(budget is <1 or >StreamingMoments64.MaximumObservations || (long)a.Count+b.Count>budget)
            throw new ArgumentOutOfRangeException(nameof(budget));
        if(a.Count==0)return b;
        if(b.Count==0)return a;
        int count=a.Count+b.Count;
        double delta=Finite(Finite(b.Origin-a.Origin)+Finite(b.Offset-a.Offset));
        double offset=Finite(a.Offset+Finite(delta*((double)b.Count/count)));
        double weight=Finite((double)a.Count*b.Count/count);
        double between=Finite(Finite(delta*delta)*weight);
        double m2=Finite(Finite(a.M2+b.M2)+between);
        if(m2<0d)throw new ArithmeticException("Negative private merge moment.");
        _=Finite(a.Origin+offset);
        return new(count,a.Origin,offset,m2==0d?0d:m2);
    }
    private static StreamingMomentsResult64 Result(Partial value)
    {
        if(value.Count==0)return new(0,null,null,null);
        return new(value.Count,value.Count==1?value.Origin:Finite(value.Origin+value.Offset),
            value.M2/value.Count,value.Count>1?value.M2/(value.Count-1):null);
    }
    private static StreamingMoments64 Observe(double[] data,int start,int end)
    {
        var stream=new StreamingMoments64(global::System.Math.Max(1,end-start));
        for(int i=start;i<end;i++)stream.Add(data[i]);
        return stream;
    }
    private static StreamingMomentsResult64 Ordered(double[] data)=>Observe(data,0,data.Length).GetResult();
    private static StreamingMomentsResult64 Merged(double[] data,int partitions,bool reverse=false)
    {
        if(partitions is <1 or >8 || data.Length is <1 or >StreamingMoments64.MaximumObservations)
            throw new ArgumentOutOfRangeException(nameof(partitions));
        int blocks=global::System.Math.Min(partitions,data.Length);
        Partial summary=default;
        for(int step=0;step<blocks;step++)
        {
            int block=reverse?blocks-1-step:step;
            int start=(int)((long)block*data.Length/blocks);
            int end=(int)((long)(block+1)*data.Length/blocks);
            summary=Merge(summary,Capture(Observe(data,start,end)),data.Length);
        }
        return Result(summary);
    }
    private static (int[] Offsets,double Origin,double Scale) Data(int count,int pattern)
    {
        var offsets=Enumerable.Range(0,count).Select(i=>pattern switch
        {
            0=> (i*37)%19-9,
            1 or 2=> (i*37)%19-9,
            3=>3,
            4=>2*(i%4)-3,
            _=>throw new ArgumentOutOfRangeException(nameof(pattern))
        }).ToArray();
        if(pattern==2)Array.Reverse(offsets);
        return (offsets,pattern is 1 or 2?1099511627776d:0d,pattern is 1 or 2?1d/1024d:1d);
    }
    private static StreamingMomentsResult64 Reference(int count,long sum,long squares,double origin,double scale)
    {
        long n=count;
        long numerator=checked(n*squares-sum*sum);
        return new(count,origin+(double)sum/n*scale,(double)numerator/(n*n)*scale*scale,
            count>1?(double)numerator/(n*(n-1))*scale*scale:null);
    }
    private static bool Close(double? actual,double? expected,double absolute,double relative)
    {
        if(!actual.HasValue||!expected.HasValue)return actual.HasValue==expected.HasValue;
        return double.IsFinite(actual.Value) &&
            global::System.Math.Abs(actual.Value-expected.Value)<=absolute+relative*global::System.Math.Abs(expected.Value);
    }
    private static void Verify(StreamingMomentsResult64 actual,StreamingMomentsResult64 expected,double origin,string label)
    {
        Need(actual.Count==expected.Count && actual.Precision==DescriptivePrecisionKind.FiniteBinary64 &&
            Close(actual.Mean,expected.Mean,origin==0d?1e-10d:0.00025d,0d) &&
            Close(actual.PopulationVariance,expected.PopulationVariance,1e-15d,1e-11d) &&
            Close(actual.SampleVariance,expected.SampleVariance,1e-15d,1e-11d),label);
    }
    private static string Bits(StreamingMomentsResult64 value)
    {
        static string Part(double? x)=>x.HasValue?BitConverter.DoubleToInt64Bits(x.Value).ToString("x16",CultureInfo.InvariantCulture):"null";
        return value.Count+"|"+Part(value.Mean)+"|"+Part(value.PopulationVariance)+"|"+Part(value.SampleVariance);
    }
    public static void Check()
    {
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        var lines=new List<string>();
        int orderDifferences=0,orderedDifferences=0;
        foreach(int size in new[]{1,2,7,32,257,4096,65536})
        for(int pattern=0;pattern<4;pattern++)
        {
            var (offsets,origin,scale)=Data(size,pattern);
            var data=offsets.Select(x=>origin+x*scale).ToArray();
            var witness=data.Select(BitConverter.DoubleToInt64Bits).ToArray();
            long sum=offsets.Sum(x=>(long)x),squares=offsets.Sum(x=>(long)x*x);
            var expected=Reference(size,sum,squares,origin,scale);
            foreach(int partitions in new[]{1,4,8})
            {
                var ordered=Ordered(data);
                var forward=Merged(data,partitions);
                var reverse=Merged(data,partitions,true);
                Verify(ordered,expected,origin,"Ordered integer reference");
                Verify(forward,expected,origin,"Forward merge integer reference");
                Verify(reverse,expected,origin,"Reverse merge integer reference");
                if(Bits(forward)!=Bits(reverse))orderDifferences++;
                if(Bits(ordered)!=Bits(forward))orderedDifferences++;
                if(partitions==1)Need(Bits(ordered)==Bits(forward)&&Bits(forward)==Bits(reverse),"One partition identity.");
                Need(data.Select(BitConverter.DoubleToInt64Bits).SequenceEqual(witness),"Input mutation.");
                lines.Add("MATH-RS512-MERGE-CASE|"+JsonSerializer.Serialize(new{size,pattern,partitions,sum,squares,origin,scale,ordered,forward,reverse}));
            }
        }
        int controls=0;
        void Reject<T>(Action action) where T:Exception
        {
            try{action();}
            catch(T error) when(error.GetType()==typeof(T)){controls++;return;}
            throw new InvalidDataException("Expected merge refusal "+typeof(T).Name);
        }
        var empty=default(Partial);
        Need(Result(Merge(empty,empty,1))==new StreamingMomentsResult64(0,null,null,null),"Empty identity.");controls++;
        double negativeZero=BitConverter.Int64BitsToDouble(long.MinValue);
        var singleton=Capture(Observe([negativeZero],0,1));
        Need(Bits(Result(Merge(empty,singleton,1)))==Bits(Result(singleton)) &&
            BitConverter.DoubleToInt64Bits(Result(singleton).Mean!.Value)==long.MinValue,"Singleton signed zero.");controls++;
        Reject<ArgumentOutOfRangeException>(()=>Merge(singleton,singleton,1));
        Reject<ArithmeticException>(()=>Merged([double.MaxValue,-double.MaxValue],2));
        Reject<ArithmeticException>(()=>Merged([0d,1e155],2));
        Reject<ArithmeticException>(()=>Merged([0d,0d,0d,0d,1e154,1e154,1e154,1e154],2));
        var a=Observe([1d,3d],0,2);var b=Observe([5d,7d],0,2);
        var sa=a.Snapshot();var sb=b.Snapshot();
        var result=Result(Merge(Capture(a),Capture(b),4));
        Need(result==new StreamingMomentsResult64(4,4d,5d,20d/3d) && sa==a.Snapshot() && sb==b.Snapshot(),"Merge provenance and immutability.");controls++;
        var checkpointStream=new StreamingMoments64(3);checkpointStream.Add(1d);checkpointStream.Add(3d);
        var checkpoint=checkpointStream.Snapshot();
        var resumed=StreamingMoments64.FromSnapshot(checkpoint);
        checkpointStream.Add(5d);resumed.Add(5d);
        Need(checkpoint.Algorithm==StreamingMoments64.AlgorithmId &&
            Bits(checkpointStream.GetResult())==Bits(resumed.GetResult()),"Existing checkpoint replay.");controls++;
        Need(lines.Count==84 && controls==8,"Corpus roster.");
        foreach(var line in lines)Console.WriteLine(line);
        var digest=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",lines))));
        Console.WriteLine("MATH-RS512-MERGE-CORPUS|cases=84|outcomes=252|controls=8|orderDifferences="+orderDifferences+
            "|orderedDifferences="+orderedDifferences+"|sha256="+digest+"|PASS");
    }
    public static IEnumerable<Workload> Workloads(bool merged)
    {
        Workload Make(string name,int operations,int count,int pattern,int partitions)
        {
            var (offsets,origin,scale)=Data(count,pattern);
            var values=offsets.Select(x=>origin+x*scale).ToArray();
            var witness=values.Select(BitConverter.DoubleToInt64Bits).ToArray();
            var expected=Reference(count,offsets.Sum(x=>(long)x),offsets.Sum(x=>(long)x*x),origin,scale);
            Func<StreamingMomentsResult64> compute=merged?()=>Merged(values,partitions):()=>Ordered(values);
            void CheckResult(StreamingMomentsResult64 result)
            {
                Verify(result,expected,origin,"Measured workload "+name);
                Need(values.Select(BitConverter.DoubleToInt64Bits).SequenceEqual(witness),"Measured input mutation.");
            }
            CheckResult(compute());
            return new(name,operations,compute,CheckResult);
        }
        yield return Make("merge-small-four",128,32,0,4);
        yield return Make("merge-pattern-four",16,4096,4,4);
        yield return Make("merge-long-eight",2,65536,0,8);
        yield return Make("merge-shifted-four",16,4096,1,4);
        yield return Make("merge-shifted-reverse-four",16,4096,2,4);
        yield return Make("merge-uneven-four",32,257,1,4);
    }
}
