namespace M13Fixture;

public interface IMarker { }
public interface IProbe
{
    int Probe(int value);
    int Explicit(int value);
}

public class Base
{
    public virtual int Score(int value) => value;
    protected virtual int ProtectedScore(int value) => value;
    public int Inherited() => 17;
}

public sealed class Derived : Base, IProbe
{
    public override int Score(int value) => value + 1;
    protected override int ProtectedScore(int value) => value + 1;
    public int Probe(int value) => value;
    int IProbe.Explicit(int value) => value;
    public event System.EventHandler? Changed { add { } remove { } }
    public int ReadOnly => 7;
    public static int Overload(int value) => value;
    public static double Overload(double value) => value;
    public static T Make<T>() where T : class, IMarker, new() => new();
    public string? NullableText(string? value) => value;
}

public class Left
{
    public sealed class Nested
    {
        public static int Touch() => 1;
    }
    protected class ProtectedNested
    {
        public static int Touch() => 2;
    }
}

public class Right
{
    public sealed class Nested
    {
        public static int Touch() => 3;
    }
}

public sealed class Generic<T> where T : class, IMarker, new()
{
    public T Identity(T value) => value;
}

internal sealed class Hidden
{
    public static int Leaked() => 0;
}
