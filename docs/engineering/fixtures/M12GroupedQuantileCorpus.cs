using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Dw.Tools.Math.Statistics;

internal static class M12GroupedQuantileCorpus
{
    public static void Check()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        int[] sizes = [1,32,255,256,257,1024,4096];
        double[] probabilities = [0d,double.Epsilon,0.125d,0.25d,0.375d,0.5d,
            double.BitIncrement(0.5d),0.75d,double.BitDecrement(1d),1d];
        double negativeZero = BitConverter.Int64BitsToDouble(long.MinValue);
        var markers = new List<string>();
        int groups = 0, groupRefusals = 0;
        int refused = 0;
        foreach (int size in sizes)
        {
            var permutation = Enumerable.Range(0,size).Select(i => (double)(i-size/2)).ToArray();
            uint state = 502;
            for (int i=permutation.Length-1;i>0;i--)
            {
                state = unchecked(1664525u*state+1013904223u);
                int j=(int)(state%(uint)(i+1));
                (permutation[i],permutation[j])=(permutation[j],permutation[i]);
            }
            double[][] datasets =
            [
                Enumerable.Range(0,size).Select(i=>(double)(i-size/2)).ToArray(),
                Enumerable.Range(0,size).Select(i=>(double)(size/2-i)).ToArray(),
                Enumerable.Range(0,size).Select(i=>(double)((i*17)%13-6)).ToArray(),
                Enumerable.Repeat(7d,size).ToArray(),
                Enumerable.Repeat(negativeZero,size).ToArray(),
                Enumerable.Range(0,size).Select(i=>i%2==0?0d:negativeZero).ToArray(),
                Enumerable.Range(0,size).Select(i=>i%4 switch {0=>negativeZero,1=>0d,2=>-1d,_=>1d}).ToArray(),
                Enumerable.Range(0,size).Select(i=>i%2==0?-double.MaxValue:double.MaxValue).ToArray(),
                permutation,
                Enumerable.Range(0,size).Select(i=>(double)global::System.Math.Min(i,size-i)).ToArray(),
                Enumerable.Range(0,size).Select(i=>double.Epsilon*((i*7)%17-8)).ToArray()
            ];
            for (int dataset=0;dataset<datasets.Length;dataset++)
            {
                var values=datasets[dataset];
                var witness=values.Select(BitConverter.DoubleToInt64Bits).ToArray();
                var ordered=(double[])values.Clone();
                Array.Sort(ordered);
                var queries = probabilities.SelectMany(p=>new[]{new Query(p,QuantileConvention64.Type7),new Query(p,QuantileConvention64.NearestRank)}).ToArray();
                var groupedOutcome = VectorOutcome(()=>Grouped(values,queries));
                var independentOutcome = VectorOutcome(()=>Independent(values,queries));
                Need(groupedOutcome==independentOutcome,"group outcome and first refusal parity");
                if(groupedOutcome=="ArithmeticException")groupRefusals++;
                groups++;
                foreach(var query in queries)
                {
                    var p=query.Probability;
                    var convention=query.Convention;
                    var expected=Outcome(()=>Reference(ordered,p,convention));
                    var actual=Outcome(()=>QuantileStatistics64.Evaluate(values,p,convention,size));
                    var grouped=Outcome(()=>EvaluateSorted(ordered,query));
                    Need(expected==actual && expected==grouped,"grouped quantile parity "+size+"/"+dataset+"/"+p.ToString("R",CultureInfo.InvariantCulture)+"/"+convention);
                    Need(values.Select(BitConverter.DoubleToInt64Bits).SequenceEqual(witness),"caller input changed");
                    if(actual=="ArithmeticException")refused++;
                    markers.Add(size+"|"+dataset+"|"+BitConverter.DoubleToInt64Bits(p).ToString("x16")+"|"+convention+"|"+actual);
                }
            }
        }
        Need(markers.Count==1540 && refused>0 && groups==77 && groupRefusals>0,"corpus roster or overflow witness");
        var digest=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",markers))));
        Console.WriteLine("MATH-RS504-GROUPED-CORPUS|cases="+markers.Count+"|refusals="+refused+"|groups="+groups+"|groupRefusals="+groupRefusals+"|sha256="+digest+"|PASS");
    }

    internal readonly record struct Query(double Probability,QuantileConvention64 Convention);
    internal sealed record Workload(string Name,int Operations,Func<double[]> Compute,Action<double[]> Verify);
    private static double[] Independent(double[] input,Query[] queries)
    {
        var result=new double[queries.Length];
        for(int i=0;i<queries.Length;i++)
            result[i]=QuantileStatistics64.Evaluate(input,queries[i].Probability,queries[i].Convention,input.Length);
        return result;
    }
    // Experimental stable snapshot only: no public API or cached state.
    private static double[] Grouped(double[] input,Query[] queries)
    {
        var sorted=(double[])input.Clone();
        foreach(var value in sorted) _=Finite(value);
        Array.Sort(sorted);
        var result=new double[queries.Length];
        for(int i=0;i<queries.Length;i++) result[i]=EvaluateSorted(sorted,queries[i]);
        return result;
    }
    private static double EvaluateSorted(double[] sorted,Query query)
    {
        var probability=query.Probability;
        if(query.Convention==QuantileConvention64.NearestRank)
        {
            int rank=probability==0d?0:(int)global::System.Math.Ceiling(probability*sorted.Length)-1;
            return sorted[global::System.Math.Clamp(rank,0,sorted.Length-1)];
        }
        double position=(sorted.Length-1)*probability;
        int lower=(int)global::System.Math.Floor(position);
        if(lower==sorted.Length-1)return sorted[lower];
        double fraction=position-lower;
        if(fraction==0d || sorted[lower]==sorted[lower+1])return sorted[lower];
        double span=Finite(sorted[lower+1]-sorted[lower]);
        return Finite(sorted[lower]+Finite(fraction*span));
    }
    private static string VectorOutcome(Func<double[]> compute)
    {
        try{return string.Join(",",compute().Select(x=>BitConverter.DoubleToInt64Bits(x).ToString("x16")));}
        catch(ArithmeticException error) when(error.GetType()==typeof(ArithmeticException)){return "ArithmeticException";}
    }
    public static IEnumerable<Workload> Workloads(bool grouped)
    {
        Query[] queries=[new(.5d,QuantileConvention64.Type7),new(.75d,QuantileConvention64.NearestRank),
            new(0d,QuantileConvention64.Type7),new(.125d,QuantileConvention64.NearestRank),
            new(1d,QuantileConvention64.Type7),new(.375d,QuantileConvention64.Type7),
            new(.5d,QuantileConvention64.Type7),new(.25d,QuantileConvention64.NearestRank),
            new(double.Epsilon,QuantileConvention64.Type7),new(double.BitDecrement(1d),QuantileConvention64.NearestRank),
            new(.625d,QuantileConvention64.Type7),new(.875d,QuantileConvention64.NearestRank),
            new(.5d,QuantileConvention64.NearestRank),new(.25d,QuantileConvention64.Type7),
            new(.75d,QuantileConvention64.Type7),new(1d,QuantileConvention64.NearestRank)];
        static double[] Shuffled(int count)
        {
            var values=Enumerable.Range(0,count).Select(i=>(double)(i-count/2)).ToArray();
            uint state=504;
            for(int i=count-1;i>0;i--)
            {
                state=unchecked(1664525u*state+1013904223u);
                int j=(int)(state%(uint)(i+1));
                (values[i],values[j])=(values[j],values[i]);
            }
            return values;
        }
        Workload Make(string name,int operations,double[] values,int queryCount)
        {
            var group=queries[..queryCount];
            var witness=values.Select(BitConverter.DoubleToInt64Bits).ToArray();
            var ordered=(double[])values.Clone();
            Array.Sort(ordered);
            var expected=group.Select(q=>BitConverter.DoubleToInt64Bits(Reference(ordered,q.Probability,q.Convention))).ToArray();
            Func<double[]> compute=grouped?()=>Grouped(values,group):()=>Independent(values,group);
            void Verify(double[] result)
            {
                Need(result.Select(BitConverter.DoubleToInt64Bits).SequenceEqual(expected),"workload oracle "+name);
                Need(values.Select(BitConverter.DoubleToInt64Bits).SequenceEqual(witness),"workload input immutability "+name);
            }
            Verify(compute());
            return new(name,operations,compute,Verify);
        }
        yield return Make("grouped-small-single",128,Shuffled(32),1);
        yield return Make("grouped-small-eight",64,Shuffled(32),8);
        yield return Make("grouped-medium-four",16,Shuffled(1024),4);
        yield return Make("grouped-sorted-eight",4,Enumerable.Range(0,5000).Select(i=>(double)i).ToArray(),8);
        yield return Make("grouped-shuffled-eight",1,Shuffled(65536),8);
        yield return Make("grouped-repeated-sixteen",1,Enumerable.Range(0,65536).Select(i=>(double)((i*17)%13-6)).ToArray(),16);
    }

    private static string Outcome(Func<double> compute)
    {
        try{return BitConverter.DoubleToInt64Bits(compute()).ToString("x16");}
        catch(ArithmeticException error) when(error.GetType()==typeof(ArithmeticException)){return "ArithmeticException";}
    }
    private static double Reference(double[] ordered,double probability,QuantileConvention64 convention)
    {
        if(convention==QuantileConvention64.NearestRank)
        {
            int oneBased=global::System.Math.Max(1,(int)global::System.Math.Ceiling(probability*ordered.Length));
            return ordered[oneBased-1];
        }
        double location=(ordered.Length-1)*probability;
        int index=(int)location;
        double weight=location-index;
        if(index+1==ordered.Length || weight==0d || ordered[index]==ordered[index+1])return ordered[index];
        double span=Finite(ordered[index+1]-ordered[index]);
        double scaled=Finite(weight*span);
        return Finite(ordered[index]+scaled);
    }
    private static double Finite(double value)=>double.IsFinite(value)?value:throw new ArithmeticException();
    private static void Need(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
}
