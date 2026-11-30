using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using dw.quantities;
using Dw.Tools.Math.Statistics;

internal static class M12ExactQuantileCorpus
{
    internal sealed record Workload(string Name,int Operations,Func<ExactRational> Compute,Action<ExactRational> Verify);
    private static ExactRational[] Data(int size,int pattern)
    {
        var values=Enumerable.Range(0,size).Select(i=>pattern switch
        {
            0 or 1 => new ExactRational(i-size/2,7),
            2 => new ExactRational(size/2-i,7),
            3 => new ExactRational(i%13-6,11),
            4 => new ExactRational(5,7),
            5 => new ExactRational((BigInteger.One<<160)+i,(BigInteger.One<<159)+2*i+1),
            _ => throw new ArgumentOutOfRangeException(nameof(pattern))
        }).ToArray();
        if(pattern is 0 or 5)
        {
            uint state=506;
            for(int i=values.Length-1;i>0;i--)
            {
                state=unchecked(1664525u*state+1013904223u);
                int j=(int)(state%(uint)(i+1));
                (values[i],values[j])=(values[j],values[i]);
            }
        }
        return values;
    }
    private static ExactRational[] Ordered(ExactRational[] values)
    {
        var ordered=(ExactRational[])values.Clone();
        Array.Sort(ordered,static (a,b)=>(a.Numerator*b.Denominator).CompareTo(b.Numerator*a.Denominator));
        return ordered;
    }
    private static (BigInteger N,BigInteger D) Reduced(BigInteger n,BigInteger d)
    {
        var gcd=BigInteger.GreatestCommonDivisor(BigInteger.Abs(n),d);
        n/=gcd;
        d/=gcd;
        Need(d.Sign>0 && BigInteger.Abs(n).GetBitLength()<=4096 && d.GetBitLength()<=4096,"Independent reference budget");
        return (n,d);
    }
    private static (BigInteger N,BigInteger D) Reference(ExactRational[] ordered,ExactRational p,QuantileConvention64 convention)
    {
        var numerator=p.Numerator*(convention==QuantileConvention64.NearestRank?ordered.Length:ordered.Length-1);
        var integer=BigInteger.DivRem(numerator,p.Denominator,out var remainder);
        if(convention==QuantileConvention64.NearestRank)
        {
            int rank=global::System.Math.Max(1,(int)integer+(remainder.IsZero?0:1))-1;
            return (ordered[rank].Numerator,ordered[rank].Denominator);
        }
        int lower=(int)integer;
        var a=ordered[lower];
        if(remainder.IsZero || lower==ordered.Length-1)return (a.Numerator,a.Denominator);
        var b=ordered[lower+1];
        var delta=Reduced(b.Numerator*a.Denominator-a.Numerator*b.Denominator,b.Denominator*a.Denominator);
        var scaled=Reduced(remainder*delta.N,p.Denominator*delta.D);
        return Reduced(a.Numerator*scaled.D+scaled.N*a.Denominator,a.Denominator*scaled.D);
    }
    private static void Match(ExactRational actual,(BigInteger N,BigInteger D) expected,string label)
    {
        Need(actual.Numerator==expected.N && actual.Denominator==expected.D,label);
    }
    public static void Check()
    {
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        int[] sizes=[1,32,255,256,257,1024,4096];
        ExactRational[] probabilities=[new(0,1),new(1,1),new(1,2),new(1,3),new(1,7),new(1,256),new(255,256),new(3,4)];
        QuantileConvention64[] conventions=[QuantileConvention64.Type7,QuantileConvention64.NearestRank];
        var markers=new List<string>();
        foreach(int size in sizes)
        for(int pattern=0;pattern<6;pattern++)
        {
            var values=Data(size,pattern);
            var witness=(ExactRational[])values.Clone();
            var ordered=Ordered(values);
            foreach(var p in probabilities)
            foreach(var convention in conventions)
            {
                var expected=Reference(ordered,p,convention);
                var actual=QuantileStatistics64.EvaluateExact(values,p,convention,size);
                Match(actual,expected,"Exact corpus "+size+"/"+pattern+"/"+convention);
                Need(values.SequenceEqual(witness),"Input immutability");
                markers.Add(size+"|"+pattern+"|"+p.ToFractionString()+"|"+convention+"|"+actual.ToFractionString());
            }
        }
        Need(markers.Count==672,"Corpus roster");
        var half=new ExactRational(1,2);
        var type7=QuantileConvention64.Type7;
        int controls=0,enumerated=0,disposed=0;
        IEnumerable<ExactRational> Counted(int count)
        {
            try
            {
                for(int i=0;i<count;i++){enumerated++;yield return new ExactRational(i,1);}
            }
            finally{disposed++;}
        }
        void Reject<T>(Action action,string? parameter) where T:ArgumentException
        {
            try{action();}
            catch(T error) when(error.GetType()==typeof(T) && error.ParamName==parameter){controls++;return;}
            throw new InvalidDataException("Expected refusal "+typeof(T).Name+"/"+parameter);
        }
        Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(Counted(256),new ExactRational(4,3),type7,256),"probability");
        Need(enumerated==0 && disposed==0,"Probability refusal before enumeration");
        Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(Counted(256),half,(QuantileConvention64)99,256),"convention");
        Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(Counted(256),half,type7,8193),"maxObservations");
        Need(enumerated==0 && disposed==0,"Convention/budget refusal before enumeration");
        Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(Counted(1000),half,type7,256),"count");
        Need(enumerated==257 && disposed==1,"Bounded enumeration and disposal");
        var tooLarge=new ExactRational(BigInteger.One<<4096,1);
        Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(new[]{tooLarge},half,type7,1),"value");
        var huge=BigInteger.One<<4095;
        var extremes=Enumerable.Range(0,256).Select(i=>new ExactRational(i<128?-huge:huge,1)).ToArray();
        Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(extremes,half,type7,256),"value");
        Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(Counted(256),new ExactRational(1,BigInteger.One<<4096),type7,256),"value");
        Need(enumerated==257 && disposed==1,"Probability budget refusal before enumeration");
        enumerated=0;disposed=0;
        Match(QuantileStatistics64.EvaluateExact(Counted(256),half,type7,256),(255,2),"Enumeration result");
        Need(enumerated==256 && disposed==1,"Success enumeration and disposal");controls++;
        var maximum=Data(8192,0);
        Match(QuantileStatistics64.EvaluateExact(maximum,half,QuantileConvention64.NearestRank,8192),Reference(Ordered(maximum),half,QuantileConvention64.NearestRank),"Maximum finite exact observation count");controls++;
        Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(new[]{tooLarge,ExactRational.Zero},half,type7,1),"count");
        Reject<ArgumentException>(()=>QuantileStatistics64.EvaluateExact(Array.Empty<ExactRational>(),half,type7,1),null);
        Need(controls==11,"Boundary control roster");
        var digest=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",markers))));
        Console.WriteLine("MATH-RS506-EXACT-CORPUS|cases="+markers.Count+"|controls="+controls+"|sha256="+digest+"|PASS");
    }
    public static IEnumerable<Workload> Workloads()
    {
        var p=new ExactRational(1,3);
        Workload Make(string name,int operations,int size,int pattern,QuantileConvention64 convention)
        {
            var values=Data(size,pattern);
            var witness=(ExactRational[])values.Clone();
            var expected=Reference(Ordered(values),p,convention);
            ExactRational Compute()=>QuantileStatistics64.EvaluateExact(values,p,convention,size);
            void Verify(ExactRational value)
            {
                Match(value,expected,"Workload "+name);
                Need(values.SequenceEqual(witness),"Workload input immutability "+name);
            }
            Verify(Compute());
            return new(name,operations,Compute,Verify);
        }
        yield return Make("exact-small-type7",32,32,0,QuantileConvention64.Type7);
        yield return Make("exact-small-rank",32,32,0,QuantileConvention64.NearestRank);
        yield return Make("exact-shuffled-rank",2,4096,0,QuantileConvention64.NearestRank);
        yield return Make("exact-shuffled-type7",2,4096,0,QuantileConvention64.Type7);
        yield return Make("exact-repeated-type7",2,4096,3,QuantileConvention64.Type7);
        yield return Make("exact-long-bits-rank",1,4096,5,QuantileConvention64.NearestRank);
    }
    private static void Need(bool ok,string label){if(!ok)throw new InvalidDataException("M12 exact quantile corpus: "+label);}
}
