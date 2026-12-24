using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Dw.Tools.Math.Statistics;

internal static class M12QuantileSelectionCorpus
{
    public static void Check()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        int[] sizes = [1,32,255,256,257,1024,4096];
        double[] probabilities = [0d,double.Epsilon,0.125d,0.25d,0.375d,0.5d,
            double.BitIncrement(0.5d),0.75d,double.BitDecrement(1d),1d];
        double negativeZero = BitConverter.Int64BitsToDouble(long.MinValue);
        var markers = new List<string>();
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
                foreach(var p in probabilities)
                foreach(var convention in new[]{QuantileConvention64.Type7,QuantileConvention64.NearestRank})
                {
                    var expected=Outcome(()=>Reference(ordered,p,convention));
                    var actual=Outcome(()=>QuantileStatistics64.Evaluate(values,p,convention,size));
                    Need(expected==actual,"quantile selection parity "+size+"/"+dataset+"/"+p.ToString("R",CultureInfo.InvariantCulture)+"/"+convention);
                    Need(values.Select(BitConverter.DoubleToInt64Bits).SequenceEqual(witness),"caller input changed");
                    if(actual=="ArithmeticException")refused++;
                    markers.Add(size+"|"+dataset+"|"+BitConverter.DoubleToInt64Bits(p).ToString("x16")+"|"+convention+"|"+actual);
                }
            }
        }
        Need(markers.Count==1540 && refused>0,"corpus roster or overflow witness");
        var digest=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",markers))));
        Console.WriteLine("MATH-RS502-QUANTILE-CORPUS|cases="+markers.Count+"|refusals="+refused+"|sha256="+digest+"|PASS");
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
