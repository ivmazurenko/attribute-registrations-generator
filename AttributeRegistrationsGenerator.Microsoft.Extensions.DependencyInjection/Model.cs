using Microsoft.CodeAnalysis;

namespace AttributeRegistrationsGenerator.Microsoft.Extensions.DependencyInjection;

internal class Model
{
    public Model(AttributeData attributeData, INamedTypeSymbol classSymbol)
    {
        RegistrationKind? registrationKind = null;

        if (attributeData.AttributeClass.Name.StartsWith(Constants.RegisterTransient))
            registrationKind = RegistrationKind.Transient;
        else if (attributeData.AttributeClass.Name.StartsWith(Constants.RegisterScoped))
            registrationKind = RegistrationKind.Scoped;
        else if (attributeData.AttributeClass.Name.StartsWith(Constants.RegisterSingle))
            registrationKind = RegistrationKind.Singleton;

        Kind = registrationKind;
        ShouldGenerate = registrationKind != null;
        FullTypeName = classSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
    }

    public bool ShouldGenerate { get; set; }

    public RegistrationKind? Kind { get; set; }

    public string FullTypeName { get; set; }
}

public enum RegistrationKind
{
    Transient,
    Scoped,
    Singleton
}