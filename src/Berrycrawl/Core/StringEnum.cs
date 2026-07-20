namespace Berrycrawl.Core;

public interface IStringEnum : IEquatable<string>
{
    public string Value { get; }
}
