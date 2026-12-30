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
            if (index > 0)
            {
                var previous = memberName[index - 1];
                var followedByLowercase = index + 1 < memberName.Length && char.IsLower(memberName[index + 1]);
                if ((char.IsDigit(character) && char.IsLetter(previous)) ||
                    (char.IsLetter(character) && char.IsDigit(previous)) ||
                    (char.IsUpper(character) && (char.IsLower(previous) || (char.IsUpper(previous) && followedByLowercase))))
                {
                    name.Append(' ');
                    var startsAcronym = index + 1 < memberName.Length &&
                        char.IsUpper(memberName[index + 1]) &&
                        (index + 2 == memberName.Length || !char.IsLower(memberName[index + 2]));
                    if (char.IsUpper(character) && !startsAcronym)
                    {
                        character = char.ToLowerInvariant(character);
                    }
                }
            }

            name.Append(character);
        }

        DisplayName = name.ToString();
    }
}
