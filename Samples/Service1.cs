using AttributeRegistrationsGenerator.Abstractions;

namespace Samples;

[RegisterTransient]
public class Service1
{
    public void Run()
    {
        Console.WriteLine("Registration of this service was automatically generated");
    }
}