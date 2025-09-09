using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Platform.Domain.Extensions;

public static partial class StringExtensions
{
    [GeneratedRegex(@"[^a-zA-Z0-9]+", RegexOptions.Compiled)]
    private static partial Regex _badCharacterSearch();

    private const char Dash = '-';
    public static byte[] CalculateSha256Hash(this string input)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(input);
        return System.Security.Cryptography.SHA256.HashData(bytes);
    }

    public static string ToKebabCaseUrl(this string text)
    {
        var kebabCase = CleanString(text, Dash.ToString());
        
        // Trim any leading or trailing dashes
        kebabCase = kebabCase.Trim(Dash);

        // Lowercase the string
        return kebabCase.ToLowerInvariant();
    }

    private static string CleanString(string text, string replacement = "-")
    {
        if(string.IsNullOrEmpty(text))
            return string.Empty;
        
        if(string.IsNullOrEmpty(replacement))
            throw new ArgumentNullException("Replacement character cannot be null or empty.", nameof(replacement));

        text = text.Trim();
        
        // Normalize the string to remove diacritics (e.g., accents)
        var normalized = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }
        
        // Remove diacritics and convert to string
        var noDiacritics = stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        
        // Replace any non-alphanumeric characters with the replacement character
        var cleanString = _badCharacterSearch().Replace(noDiacritics, replacement);
        
        // Replace any multiple replacement characters with a single replacement character
        var multipleReplacement = string.Concat(Regex.Escape(replacement), "{2,}");
        cleanString = Regex.Replace(cleanString, multipleReplacement, replacement);
        
        // Trim any leading or trailing replacement characters
        cleanString = cleanString.Trim(replacement.ToCharArray());
        return cleanString;
        
    }
}