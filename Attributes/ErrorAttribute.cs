namespace Lab8Petruchik.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public sealed class ErrorAttribute : Attribute
{
    public int HttpCode { get; }
    public string Description { get; }

    public ErrorAttribute(int httpCode, string description)
    {
        HttpCode = httpCode;
        Description = description;
    }
}
