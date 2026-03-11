# AttributeRegistrationsGenerator

.NET source generator that automatically
registers services in the DI container using attributes like `[RegisterTransient]`.

## Installation

Add the following packages to your project:

```bash
$ dotnet add package AttributeRegistrationsGenerator.Abstractions
$ dotnet add package AttributeRegistrationsGenerator.Microsoft.Extensions.DependencyInjection
```

## Usage

1. Decorate your classes with registration attributes.
2. Register all attributed services with call of ```.AddAttributeRegistrations()``` method.