namespace Rs1040;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
public sealed class ObservableAttribute : Attribute
{
    public string Id { get; }
    public string Family { get; }

    public ObservableAttribute(string id, string family)
    {
        Id = id;
        Family = family;
        var path = Environment.GetEnvironmentVariable("MATH_RS1040_SENTINEL");
        if (string.IsNullOrEmpty(path) || !Path.IsPathFullyQualified(path))
            throw new InvalidOperationException("Explicit scratch sentinel path required.");
        File.AppendAllText(path, id + "|" + family + "\n");
    }
}
