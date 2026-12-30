using System.Runtime.CompilerServices;
using Xunit;

namespace PaxBdd;

public sealed class ThenAttribute : FactAttribute
{
    public ThenAttribute(
        [CallerFilePath] string sourceFilePath = "",
        [CallerLineNumber] int sourceLineNumber = 0,
        [CallerMemberName] string memberName = "")
        : base(sourceFilePath, sourceLineNumber)
        => DisplayName = MethodNameFormatter.ToWords(memberName);
}
