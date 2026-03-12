using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AttributeRegistrationsGenerator.Microsoft.Extensions.DependencyInjection;

public static class TypeDeclarationSyntaxExtensions
{
    public static bool HasTargetAttribute(this TypeDeclarationSyntax typeDeclarationSyntax)
    {
        return typeDeclarationSyntax.AttributeLists
            .SelectMany(al => al.Attributes)
            .Any(attr =>
            {
                var s = attr.Name.ToString();
                return s.Contains(Constants.RegisterTransient) ||
                       s.Contains(Constants.RegisterScoped) ||
                       s.Contains(Constants.RegisterSingle);
            });
    }
}