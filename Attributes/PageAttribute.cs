namespace Lab8Petruchik.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public sealed class PageAttribute : Attribute
{
    public string Uri { get; }
    public string Method { get; }
    public string Description { get; }

    public PageAttribute(string uri, string method = "GET", string description = "")
    {
        Uri = uri;
        Method = method.ToUpperInvariant();
        Description = description;
    }
}
