using Rs1040;

if (args.Length != 1 || !Path.IsPathFullyQualified(args[0]) || File.Exists(args[0]))
    throw new InvalidOperationException("Expected absent absolute positive-control sentinel.");
Environment.SetEnvironmentVariable("MATH_RS1040_SENTINEL", args[0]);
var method = typeof(ObservableTarget).GetMethod(nameof(ObservableTarget.Read))
    ?? throw new InvalidOperationException("Missing positive-control method.");
if (method.GetCustomAttributes(typeof(ObservableAttribute), inherit: false).Length != 1)
    throw new InvalidOperationException("Expected one synthetic attribute instance.");
if (File.ReadAllText(args[0]) != "math.rs1040.observable|arithmetic\n")
    throw new InvalidDataException("Constructor did not create the exact positive-control marker.");
Console.WriteLine("MATH-RS1040-POSITIVE|constructorInvocations=1|sentinel=true|PASS");

public static class ObservableTarget
{
    [Observable("math.rs1040.observable", "arithmetic")]
    public static int Read(int value) => value;
}
