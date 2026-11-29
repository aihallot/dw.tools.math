using System.Numerics;
using dw.quantities;

internal static class M12Binary64DecodeCorpus
{
    internal static void Check()
    {
        ulong[] fractions=[0,1,2,1UL<<51,0x000a_aaaa_aaaa_aaaaUL,0x000f_ffff_ffff_ffffUL];
        int finite=0,refused=0;
        for(int exponent=0;exponent<2047;exponent++)
        foreach(var fraction in fractions)
        foreach(var sign in new[]{0UL,1UL<<63})
        {
            var bits=sign|((ulong)exponent<<52)|fraction;
            var magnitude=new BigInteger(exponent==0?fraction:fraction|(1UL<<52));
            if(sign!=0)magnitude=-magnitude;
            int power=exponent==0?-1074:exponent-1075;
            BigInteger n=power>=0?magnitude<<power:magnitude;
            BigInteger d=power>=0?BigInteger.One:BigInteger.One<<-power;
            var actual=ExactBinaryNumber.FromDouble(BitConverter.UInt64BitsToDouble(bits));
            if(actual.Denominator.Sign<=0 || actual.Numerator*d!=n*actual.Denominator ||
               BigInteger.GreatestCommonDivisor(BigInteger.Abs(actual.Numerator),actual.Denominator)!=BigInteger.One)
                throw new InvalidDataException("RS486 exact binary64 decode oracle: "+bits.ToString("x16"));
            finite++;
        }
        foreach(var fraction in new[]{0UL,1UL,1UL<<51})
        foreach(var sign in new[]{0UL,1UL<<63})
        {
            var value=BitConverter.UInt64BitsToDouble(sign|(0x7ffUL<<52)|fraction);
            try{_=ExactBinaryNumber.FromDouble(value);}
            catch(ArgumentOutOfRangeException e) when(e.ParamName=="value"){refused++;continue;}
            throw new InvalidDataException("RS486 nonfinite decode refusal.");
        }
        if(finite!=24564 || refused!=6)throw new InvalidDataException("RS486 decode corpus roster.");
        Console.WriteLine("MATH-RS486-DECODE-CORPUS|finite=24564|refused=6|PASS");
    }
}
