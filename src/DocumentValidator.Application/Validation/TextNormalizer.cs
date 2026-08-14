using System.Text;
using System.Text.RegularExpressions;

namespace DocumentValidator.Application.Validation;

public static partial class TextNormalizer
{
    public static string Normalize(string? value) => string.IsNullOrWhiteSpace(value)
        ? string.Empty
        : Whitespace().Replace(value.Normalize(NormalizationForm.FormKC), " ").Trim().ToUpperInvariant();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
