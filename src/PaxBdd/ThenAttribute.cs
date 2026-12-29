using System.Runtime.CompilerServices;
using Xunit;

namespace PaxBdd;

public sealed class ThenAttribute([CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
    : FactAttribute(sourceFilePath, sourceLineNumber);
