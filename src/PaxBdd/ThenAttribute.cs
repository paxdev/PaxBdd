using System.Runtime.CompilerServices;
using System.Text;
using Xunit;

namespace PaxBdd;

public sealed class ThenAttribute : FactAttribute
{
    public ThenAttribute(
        [CallerFilePath] string sourceFilePath = "",
        [CallerLineNumber] int sourceLineNumber = 0,
        [CallerMemberName] string memberName = "")
        : base(sourceFilePath, sourceLineNumber)
    {
        var name = new StringBuilder();
        for (var index = 0; index < memberName.Length; index++)
        {
            var character = memberName[index];
            if (index > 0 && char.IsLower(memberName[index - 1]) && char.IsUpper(character))
            {
                name.Append(' ');
                character = char.ToLowerInvariant(character);
            }

            name.Append(character);
        }

        DisplayName = name.ToString();
    }
}
