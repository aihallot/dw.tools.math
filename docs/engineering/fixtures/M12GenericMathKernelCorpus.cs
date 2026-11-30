using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Dw.Tools.Math.Numerics;

internal static class M12GenericMathKernelCorpus
{
    private static (double[] Left,double[] Right) Data(int size,int pattern)
    {
        var left=new double[size];
        var right=new double[size];
        double negativeZero=BitConverter.Int64BitsToDouble(long.MinValue);
        for(int i=0;i<size;i++)
        {
            switch(pattern)
            {
                case 0:left[i]=(i*17)%19-9;right[i]=(i*13)%23-11;break;
                case 1:left[i]=i%3 switch{0=>1e16,1=>1d,_=>-1e16};right[i]=1d;break;
                case 2:left[i]=i%3 switch{0=>1e16,1=>-1e16,_=>1d};right[i]=1d;break;
                case 3:left[i]=i%2==0?negativeZero:0d;right[i]=i%3==0?-1d:1d;break;
                case 4:left[i]=double.Epsilon*((i%7)-3);right[i]=i%2==0?0.5d:-0.5d;break;
                case 5:left[i]=i==0?double.MaxValue:0d;right[i]=i==0?2d:1d;break;
                case 6:left[i]=i==0||i==1?double.MaxValue:i==2?-double.MaxValue:0d;right[i]=1d;break;
                case 7:left[i]=i%2==0?0.125d:0.2d;right[i]=i%3==0?-0.3d:0.7d;break;
                default:throw new ArgumentOutOfRangeException(nameof(pattern));
            }
        }
        return (left,right);
    }
    private static double Reference(double[] left,double[] right)
    {
        double sum=0d;
        for(int i=0;i<left.Length;i++)
        {
            double term=left[i]*right[i];
            if(!double.IsFinite(term))throw new ArithmeticException();
            sum+=term;
            if(!double.IsFinite(sum))throw new ArithmeticException();
        }
        return sum;
    }
    private static string Outcome(Func<double> compute)
    {
        try{return BitConverter.DoubleToInt64Bits(compute()).ToString("x16",CultureInfo.InvariantCulture);}
        catch(ArithmeticException error) when(error.GetType()==typeof(ArithmeticException)){return "ArithmeticException";}
    }
    public static void Check()
    {
        int[] sizes=[1,2,3,8,31,256,4096];
        var markers=new List<string>();
        int refusals=0;
        foreach(int size in sizes)
        for(int pattern=0;pattern<8;pattern++)
        {
            var (left,right)=Data(size,pattern);
            var lv=FiniteVector64.Create(left);
            var rv=FiniteVector64.Create(right);
            var lm=FiniteMatrix64.Create(1,size,left);
            var rm=FiniteMatrix64.Create(size,1,right);
            var expected=Outcome(()=>Reference(left,right));
            string[] actual=[Outcome(()=>lv.Dot(rv)),Outcome(()=>lm.Multiply(rv).At(0)),Outcome(()=>lm.Multiply(rm).At(0,0))];
            for(int kind=0;kind<actual.Length;kind++)
            {
                if(actual[kind]!=expected)throw new InvalidDataException("Ordered Generic Math result "+size+"/"+pattern+"/"+kind);
                if(actual[kind]=="ArithmeticException")refusals++;
                markers.Add(size+"|"+pattern+"|"+kind+"|"+actual[kind]);
            }
            for(int i=0;i<size;i++)
                if(BitConverter.DoubleToInt64Bits(lv.At(i))!=BitConverter.DoubleToInt64Bits(left[i]) ||
                    BitConverter.DoubleToInt64Bits(rv.At(i))!=BitConverter.DoubleToInt64Bits(right[i]) ||
                    BitConverter.DoubleToInt64Bits(lm.At(0,i))!=BitConverter.DoubleToInt64Bits(left[i]) ||
                    BitConverter.DoubleToInt64Bits(rm.At(i,0))!=BitConverter.DoubleToInt64Bits(right[i]))
                    throw new InvalidDataException("Ordered kernel input changed.");
        }
        if(markers.Count!=168 || refusals!=39)throw new InvalidDataException("Generic Math corpus roster.");
        var digest=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",markers))));
        Console.WriteLine("MATH-RS510-GENERIC-CORPUS|cases="+markers.Count+"|refusals="+refusals+"|sha256="+digest+"|PASS");
    }
}
