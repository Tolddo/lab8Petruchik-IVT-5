namespace Lab8Petruchik.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public sealed class ControllerAttribute : Attribute
{
    public string Name { get; }

    public ControllerAttribute(string name = "")
    {
        Name = name;
    }
}
