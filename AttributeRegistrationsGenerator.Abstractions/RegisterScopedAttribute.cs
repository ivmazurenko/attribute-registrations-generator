using System;

namespace AttributeRegistrationsGenerator.Abstractions;

[AttributeUsage(AttributeTargets.Class)]
public class RegisterScopedAttribute : Attribute;