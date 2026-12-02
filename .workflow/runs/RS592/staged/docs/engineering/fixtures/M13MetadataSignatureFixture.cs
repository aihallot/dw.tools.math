#nullable enable
using System.Runtime.CompilerServices;

[assembly: TypeForwardedTo(typeof(M13Forwarded.PublicType))]

namespace M13Signatures;

public sealed class Box<T> { }

public static class Surface
{
    public static int Required(int value) => value;
    public static int Optional(int value = 42) => value;
    public static string NonNullText(string value) => value;
    public static string? NullableText(string? value) => value;
    public static int[] Vector(int[] value) => value;
    public static int[,] Matrix(int[,] value) => value;
    public static ref int ByRef(ref int value) => ref value;
    public static void SetOut(out int value) => value = 7;
    public static T Identity<T>(T value) => value;
    public static Box<int> Boxed(Box<int> value) => value;
}
