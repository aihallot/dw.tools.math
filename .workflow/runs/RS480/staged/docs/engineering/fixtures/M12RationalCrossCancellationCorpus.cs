using System.Numerics;
using dw.quantities;

internal static class M12RationalCrossCancellationCorpus
{
    internal static void Check()
    {
        var one=BigInteger.One;
        var large=one<<2048;
        (BigInteger N,BigInteger D)[] raw=[
            (0,1),(1,1),(-1,1),(2,3),(-2,3),(3,2),(-3,2),(1,-7),
            (large+one,3),(3,large+one),(-(large+one),3),(3,-(large+one)),
            (large+one,large),(large+3,large+2),
            (3*(large+one),5),(5,large+one),
            (large,7),(7,large),(large+one,1),(1,large+one)];
        var values=raw.Select(x=>new ExactRational(x.N,x.D)).ToArray();
        static void Require(ExactRational actual,BigInteger n,BigInteger d)
        {
            if(actual.Denominator.Sign<=0 ||
               BigInteger.GreatestCommonDivisor(BigInteger.Abs(actual.Numerator),actual.Denominator)!=BigInteger.One ||
               actual.Numerator*d!=n*actual.Denominator)
                throw new InvalidDataException("RS480 independent exact multiplication oracle.");
        }
        int checks=0;
        for(int i=0;i<raw.Length;i++)
        {
            Require(values[i],raw[i].N,raw[i].D);
            Require(default(ExactRational)*values[i],0,1);
            Require(values[i]*default(ExactRational),0,1);
            checks+=2;
            for(int j=0;j<raw.Length;j++)
            {
                Require(values[i]*values[j],raw[i].N*raw[j].N,raw[i].D*raw[j].D);
                checks++;
            }
        }
        if(checks!=440)throw new InvalidDataException("RS480 corpus roster.");
        Console.WriteLine("MATH-RS480-CORPUS|multiplications=440|PASS");
    }
}
