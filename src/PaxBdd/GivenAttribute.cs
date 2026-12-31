using JetBrains.Annotations;

namespace PaxBdd;

[MeansImplicitUse]
[AttributeUsage(AttributeTargets.Method)]
public sealed class GivenAttribute : Attribute;
