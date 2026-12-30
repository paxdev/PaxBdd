namespace PaxBdd;

public sealed class InvalidSpecificationException(Type specificationType, string problem)
    : InvalidOperationException($"{problem} Specification: {specificationType.Name}.");
