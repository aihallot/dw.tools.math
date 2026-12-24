using System.Numerics;
using dw.quantities;

internal static class M12RationalComparisonCorpus
{
    internal static void Check()
    {
        var one=BigInteger.One;
        var large=one<<2048;
        var half=one<<511;
        var below=one<<510;
        (BigInteger N,BigInteger D)[] raw=[
            (0,1),(1,1),(-1,1),(2,3),(-2,3),(3,2),(-3,2),(1,-7),
            (large+one,3),(3,large+one),(-(large+one),3),(3,-(large+one)),
            (large+one,large),(large+3,large+2),(large+2,large+one),
            (large-one,large),(large,large+one),(large-3,large-2),
            (3*large+one,2*large),(5*large+one,4*large),
            (-(large+one),large),(-(large-one),large),
            (large+one,-large),(large,large),(2*large,2*large),
            (half+one,half),(half-1,half),(below+one,below),
            (below-1,below),(large,7),(7,large),(large+one,1)];
        var values=raw.Select(x=>new ExactRational(x.N,x.D)).Append(default(ExactRational)).ToArray();
        int checks=0;
        foreach(var a in values)
        foreach(var b in values)
        {
            int expected=(a.Numerator*b.Denominator).CompareTo(b.Numerator*a.Denominator);
            int actual=a.CompareTo(b);
            if(actual!=expected || (a<b)!=(expected<0) || (a<=b)!=(expected<=0) ||
                (a>b)!=(expected>0) || (a>=b)!=(expected>=0) ||
                Math.Sign(b.CompareTo(a))!=-Math.Sign(expected) || (expected==0)!=(a==b))
                throw new InvalidDataException("RS484 exact comparison oracle at pair "+checks);
            checks++;
        }
        if(checks!=1089)throw new InvalidDataException("RS484 corpus roster.");
        Console.WriteLine("MATH-RS484-COMPARE-CORPUS|cases=1089|PASS");
    }
}
