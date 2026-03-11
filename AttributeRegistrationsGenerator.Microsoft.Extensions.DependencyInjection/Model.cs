namespace AttributeRegistrationsGenerator.Microsoft.Extensions.DependencyInjection;

internal class Model
{
    public Model(
        string className,
        string namespaceName)
    {
        ClassName = className;
        NamespaceName = namespaceName;
    }

    public string ClassName { get; }
    public string NamespaceName { get; }
}