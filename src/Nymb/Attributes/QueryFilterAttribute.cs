namespace Nymb.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class QueryFilterAttribute(string name) : Attribute
{
    public string Name { get; } = name;

    public bool Enabled { get; set; } = true;
}
