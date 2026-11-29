namespace M12Fixture;

public class Parent
{
    public int Inherited() => 17;
    protected int Protected() => 19;
}

public class Surface : Parent
{
    public const int Constant = 7;
    public int Property { get; set; }
    public event System.EventHandler? Changed { add { } remove { } }
    public static int Overload(int value) => value;
    public static double Overload(double value) => value;
    public static T Make<T>() where T : class, new() => new();
    private static int Hidden() => 23;

    public sealed class Nested
    {
        public static int Touch() => 29;
    }
}

internal sealed class HiddenContainer
{
    public static int Leaked() => 31;
}
