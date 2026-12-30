using System.Text;

namespace PaxBdd;

internal static class MethodNameFormatter
{
    public static string ToWords(string methodName)
    {
        var name = new StringBuilder();
        for (var index = 0; index < methodName.Length; index++)
        {
            var character = methodName[index];
            if (index > 0 && StartsWord(methodName, index))
            {
                name.Append(' ');
                if (char.IsUpper(character) && !StartsAcronym(methodName, index))
                {
                    character = char.ToLowerInvariant(character);
                }
            }

            name.Append(character);
        }

        return name.ToString();
    }

    public static string ToSentence(string methodName)
    {
        var words = ToWords(methodName);
        if (StartsAcronym(methodName, 0))
            return words;

        return char.ToLowerInvariant(words[0]) + words[1..];
    }

    private static bool StartsWord(string name, int index)
    {
        var previous = name[index - 1];
        var current = name[index];
        var followedByLowercase = index + 1 < name.Length && char.IsLower(name[index + 1]);

        var digitAfterLetter = char.IsDigit(current) && char.IsLetter(previous);
        var letterAfterDigit = char.IsLetter(current) && char.IsDigit(previous);
        var uppercaseAfterLowercase = char.IsUpper(current) && char.IsLower(previous);
        var wordAfterAcronym = char.IsUpper(current) && char.IsUpper(previous) && followedByLowercase;

        return digitAfterLetter || letterAfterDigit || uppercaseAfterLowercase || wordAfterAcronym;
    }

    private static bool StartsAcronym(string name, int index) =>
        index + 1 < name.Length &&
        char.IsUpper(name[index + 1]) &&
        (index + 2 == name.Length || !char.IsLower(name[index + 2]));
}
