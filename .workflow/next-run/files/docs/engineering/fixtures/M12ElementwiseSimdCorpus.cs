using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using Dw.Tools.Math.Numerics;

internal static class M12ElementwiseSimdCorpus
{
    private static void Need(bool condition,string label)
    {
        if(!condition)throw new InvalidDataException("M12 elementwise SIMD: "+label);
    }

    private static string Bits(double value)=>BitConverter.DoubleToInt64Bits(value).ToString("x16",CultureInfo.InvariantCulture);

    public static void Check()
    {
        var markers=new List<string>();
        double negativeZero=BitConverter.Int64BitsToDouble(long.MinValue);
        int refusals=0;
        foreach(int count in new[]{1,2,3,4,5,7,8,9,15,16,17,31,32,33,65})
        for(int pattern=0;pattern<7;pattern++)
        {
            var left=new double[count];var right=new double[count];
            int overflowIndex=pattern==4?0:pattern==5?count/2:count-1;
            for(int i=0;i<count;i++)
            {
                (left[i],right[i])=pattern switch
                {
                    0=>(i%2==0?negativeZero:0d,i%3==0?negativeZero:0d),
                    1=>(double.Epsilon*(i%7-3),double.Epsilon*(i%5-2)),
                    2=>(i%2==0?0.125d:0.2d,i%3==0?-0.3d:0.7d),
                    3=>(i%2==0?double.MaxValue:-double.MaxValue,i%2==0?-double.MaxValue:double.MaxValue),
                    _=>(i==overflowIndex?double.MaxValue:(double)i,i==overflowIndex?double.MaxValue:1d)
                };
            }
            var a=FiniteMatrix64.Create(1,count,left);
            var b=FiniteMatrix64.Create(1,count,right);
            var expected=left.Zip(right,(x,y)=>x+y).ToArray();
            if(expected.Any(x=>!double.IsFinite(x)))
            {
                try{_=a.Add(b);throw new InvalidDataException("Expected addition overflow.");}
                catch(ArithmeticException error) when(error.GetType()==typeof(ArithmeticException)){refusals++;}
                markers.Add(count+"|"+pattern+"|ArithmeticException");
            }
            else
            {
                var result=a.Add(b);
                Need(result.Rows==1 && result.Columns==count && result.Precision==NumericalPrecisionKind.FiniteBinary64,"Shape and precision.");
                for(int i=0;i<count;i++)Need(Bits(result.At(0,i))==Bits(expected[i]),"Scalar oracle bits.");
                markers.Add(count+"|"+pattern+"|"+string.Join(",",expected.Select(Bits)));
            }
            for(int i=0;i<count;i++)Need(Bits(a.At(0,i))==Bits(left[i]) && Bits(b.At(0,i))==Bits(right[i]),"Immutable operands.");
        }
        Need(markers.Count==105 && refusals==45,"Fixed corpus roster.");
        var digest=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",markers))));
        Console.WriteLine("MATH-RS522-SIMD-CORPUS|cases=105|refusals=45|sha256="+digest+"|PASS");
        Console.WriteLine("MATH-RS522-SIMD-HARDWARE|accelerated="+Vector.IsHardwareAccelerated.ToString().ToLowerInvariant()+"|width="+Vector<double>.Count+"|PASS");
    }
}
