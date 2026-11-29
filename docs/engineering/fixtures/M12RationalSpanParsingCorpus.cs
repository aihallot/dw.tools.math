using System.Globalization;
using System.Numerics;
using dw.quantities;

internal static class M12RationalSpanParsingCorpus
{
    internal static void Check()
    {
        string?[] special = [null, "", " ", "\t\r\n", "\u00a0", "0", "-0", "+0", ".5", "1.", "+.0",
            "1..2", "1e2", "-.", "  1/2  ", "\t-3  1/2\r\n", "1 /2", "1/ 2", "1/2/3",
            "1/0", "1/-2", "-0 1/2", "-0 +0/2", "3 1/1", "3 -1/2", "1/2\0", "1\0/2",
            "١/2", "1/٢", "−1/2", "3 1/2 0", "1/2\u00a0", "1/2\t", "+", "-"];
        string[] whole = ["0", "-0", "+0", "1", "-1", "+1", "001", "-001", "2", "-2", "1.0",
            "1/2", "+", "-", "1\0", "\t1"];
        string[] fraction = ["0/2", "1/2", "+1/2", "-1/2", "2/2", "3/2", "2/4", "1/0",
            "1/-2", "1/+2", "1//2", "/2", "1/", "1", "1/2\0", "01/02"];
        string[] separators = [" ", "  ", "   ", "\t", " \t", "\u00a0"];
        var longDigits = new string('9', 1024);
        var cases = special.Concat(from w in whole from f in fraction from s in separators select w+s+f)
            .Concat([longDigits+"/7", "-"+longDigits+" 1/7", "  "+longDigits+"/"+longDigits+"  ",
                "-0 "+longDigits+"/"+longDigits+"0", "0 "+longDigits+"/0", longDigits+"/", "-"+longDigits+".1"]).ToArray();
        int accepted=0,refused=0;
        foreach(var input in cases)
        {
            var expected=Observe(()=>Legacy(input!));
            var actual=Observe(()=>ExactRational.ParseInvariant(input!));
            if(expected!=actual)throw new InvalidDataException("RS482 parser differential mismatch at case "+(accepted+refused));
            if(actual.ErrorType is null)accepted++;else refused++;
        }
        if(cases.Length!=1578 || accepted+refused!=cases.Length || accepted==0 || refused==0)
            throw new InvalidDataException("RS482 corpus roster.");
        Console.WriteLine($"MATH-RS482-PARSE-CORPUS|cases={cases.Length}|accepted={accepted}|refused={refused}|PASS");
    }

    private sealed record Result(BigInteger Numerator, BigInteger Denominator, string? ErrorType, string? ErrorMessage, string? Parameter);
    private static Result Observe(Func<ExactRational> action)
    {
        try
        {
            var value=action();
            if(value.Denominator.Sign<=0 || BigInteger.GreatestCommonDivisor(BigInteger.Abs(value.Numerator),value.Denominator)!=BigInteger.One)
                throw new InvalidDataException("Noncanonical parser result.");
            return new(value.Numerator,value.Denominator,null,null,null);
        }
        catch(FormatException e){return new(0,0,e.GetType().FullName,e.Message,null);}
        catch(ArgumentException e){return new(0,0,e.GetType().FullName,e.Message,e.ParamName);}
    }

    // Retain the historical split grammar as a separate oracle, including exact refusal messages.
    private static ExactRational Legacy(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var parts=value.Trim().Split(' ',StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            1 when !parts[0].Contains("/",StringComparison.Ordinal)=>ExactRational.ParseInvariantDecimal(parts[0]),
            1=>Fraction(parts[0]),
            2=>Mixed(parts[0],parts[1]),
            _=>throw new FormatException("The exact number must be a decimal, fraction, or mixed number.")
        };
    }

    private static ExactRational Fraction(string value)
    {
        var parts=value.Split('/');
        if(parts.Length!=2 ||
            !BigInteger.TryParse(parts[0],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var n) ||
            !BigInteger.TryParse(parts[1],NumberStyles.None,CultureInfo.InvariantCulture,out var d) || d<=0)
            throw new FormatException("The exact fraction must use numerator/positive-denominator notation.");
        return new(n,d);
    }

    private static ExactRational Mixed(string wholeText,string fractionText)
    {
        if(!BigInteger.TryParse(wholeText,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var whole))
            throw new FormatException("The mixed number has an invalid whole component.");
        var fraction=Fraction(fractionText);
        if(fraction.Numerator.Sign<0 || fraction.Numerator>=fraction.Denominator)
            throw new FormatException("The mixed number requires a non-negative proper fraction.");
        var numerator=BigInteger.Abs(whole)*fraction.Denominator+fraction.Numerator;
        return new(wholeText.StartsWith("-",StringComparison.Ordinal)?-numerator:numerator,fraction.Denominator);
    }
}
