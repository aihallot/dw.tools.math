using Dw.Discovery;
public class Rs1034Visibility
{
    [DiscoveryCandidate("math.rs1034.public", "arithmetic")]
    public int Read(int value) => value;
    [DiscoveryCandidate("math.rs1034.overload", "arithmetic")]
    public long Read(long value) => value;
    [DiscoveryCandidate("math.rs1034.protected", "arithmetic")]
    protected int Hidden(int value) => value;
}
