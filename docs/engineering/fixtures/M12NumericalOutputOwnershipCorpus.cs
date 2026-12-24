using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Dw.Tools.Math.Numerics;

internal static class M12NumericalOutputOwnershipCorpus
{
    private static void Need(bool condition,string label)
    {
        if(!condition)throw new InvalidDataException("M12 output ownership: "+label);
    }

    private static string Bits(double value)=>BitConverter.DoubleToInt64Bits(value).ToString("x16",CultureInfo.InvariantCulture);

    public static void Check()
    {
        var markers=new List<string>();
        double negativeZero=BitConverter.Int64BitsToDouble(long.MinValue);
        int refusals=0;
        foreach(int count in new[]{1,2,7,32,256,4096})
        for(int pattern=0;pattern<6;pattern++)
        {
            int rows=count==4096?64:count==256?16:count==32?4:1;
            int columns=count/rows;
            var left=new double[count];
            var right=new double[count];
            for(int i=0;i<count;i++)
            {
                (left[i],right[i])=pattern switch
                {
                    0=>((double)((i*17)%19-9),(double)((i*13)%23-11)),
                    1=>(i%2==0?negativeZero:0d,i%3==0?negativeZero:0d),
                    2=>(double.Epsilon*(i%7-3),double.Epsilon*(i%5-2)),
                    3=>(i%2==0?0.125d:0.2d,i%3==0?-0.3d:0.7d),
                    4=>(i==count-1?double.MaxValue:0d,i==count-1?double.MaxValue:0d),
                    _=>(i%2==0?double.MaxValue:-double.MaxValue,i%2==0?-double.MaxValue:double.MaxValue)
                };
            }
            var a=FiniteMatrix64.Create(rows,columns,left);
            var b=FiniteMatrix64.Create(rows,columns,right);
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
                Need(result.Rows==rows && result.Columns==columns && result.Precision==NumericalPrecisionKind.FiniteBinary64,"Result shape.");
                for(int i=0;i<count;i++)
                    Need(Bits(result.At(i/columns,i%columns))==Bits(expected[i]),"Addition bit identity.");
                markers.Add(count+"|"+pattern+"|"+string.Join(",",expected.Select(Bits)));
                var copy=result.ToProviderArrayCopy();
                copy[0,0]=17d;
                Need(Bits(result.At(0,0))==Bits(expected[0]),"Output provider copy independence.");
            }
            for(int i=0;i<count;i++)
                Need(Bits(a.At(i/columns,i%columns))==Bits(left[i]) && Bits(b.At(i/columns,i%columns))==Bits(right[i]),"Operands unchanged.");
            left[0]=42d;right[0]=43d;
            Need(a.At(0,0)!=42d && b.At(0,0)!=43d,"Public input copying.");
        }
        int controls=0;
        void Reject<T>(Action action,string? parameter=null) where T:Exception
        {
            try{action();}
            catch(T error) when(error.GetType()==typeof(T))
            {
                Need(error is not ArgumentException argument || argument.ParamName==parameter,"Typed boundary parameter.");
                return;
            }
            throw new InvalidDataException("Expected "+typeof(T).Name);
        }
        var a2=FiniteMatrix64.Create(2,3,[1d,2d,3d,4d,5d,6d]);
        var b2=FiniteMatrix64.Create(3,2,[7d,8d,9d,10d,11d,12d]);
        var product=a2.Multiply(b2);
        Need(product.Rows==2 && product.Columns==2 && product.At(0,0)==58d && product.At(0,1)==64d &&
            product.At(1,0)==139d && product.At(1,1)==154d,"Rectangular output.");controls++;
        double[] input=[1d,-2d,3d];
        var vector=FiniteVector64.Create(input);
        var mv=a2.Multiply(vector);
        input[0]=99d;
        Need(mv.Length==2 && mv.At(0)==6d && mv.At(1)==12d && vector.At(0)==1d,"Immutable vector output.");controls++;
        var one=FiniteMatrix64.Create(1,1,[1d]);
        Reject<ArgumentException>(()=>a2.Add(one),"other");
        Reject<ArgumentException>(()=>a2.Multiply(one),"other");
        Reject<ArgumentException>(()=>a2.Multiply(FiniteVector64.Create([1d])),"vector");controls++;
        var square=FiniteMatrix64.Create(64,64,Enumerable.Repeat(1d,4096));
        Reject<ArgumentOutOfRangeException>(()=>square.Multiply(square),"other");
        Reject<ArgumentOutOfRangeException>(()=>FiniteMatrix64.Create(65,64,Array.Empty<double>()),"rows");controls++;
        var overflow=FiniteMatrix64.Create(2,1,[1d,double.MaxValue]);
        Reject<ArithmeticException>(()=>overflow.Multiply(FiniteMatrix64.Create(1,1,[2d])));
        Reject<ArithmeticException>(()=>overflow.Multiply(FiniteVector64.Create([2d])));
        Need(overflow.At(0,0)==1d && overflow.At(1,0)==double.MaxValue,"Refusal leaves operands unchanged.");controls++;
        var first=a2.Multiply(b2);
        var second=a2.Multiply(b2);
        var exported=first.ToProviderArrayCopy();exported[0,0]=999d;
        Need(!ReferenceEquals(first,second) && first.At(0,0)==58d && second.At(0,0)==58d,"Independent computed outputs.");controls++;
        int consumed=0,disposed=0;
        IEnumerable<double> Counted()
        {
            try{for(int i=0;i<100;i++){consumed++;yield return i;}}
            finally{disposed++;}
        }
        Reject<ArgumentException>(()=>FiniteMatrix64.Create(2,2,Counted()),"values");
        Need(consumed==5 && disposed==1,"Public bounded matrix enumeration.");controls++;
        Reject<ArithmeticException>(()=>FiniteMatrix64.Create(1,1,[double.NaN]));
        Reject<ArithmeticException>(()=>FiniteVector64.Create([double.PositiveInfinity]));
        Reject<ArgumentOutOfRangeException>(()=>FiniteVector64.Create(Array.Empty<double>()),"values");controls++;
        Need(markers.Count==36 && refusals==6 && controls==8,"Corpus roster.");
        var digest=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",markers))));
        Console.WriteLine("MATH-RS518-OWNERSHIP-CORPUS|cases=36|refusals=6|controls=8|sha256="+digest+"|PASS");
    }
}
