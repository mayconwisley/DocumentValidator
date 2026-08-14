namespace DocumentValidator.Application.Validation;

public sealed record DocumentFileNameMetadata(string? ModelCode, string? Registration);

public static class DocumentFileNameParser
{
    public static DocumentFileNameMetadata Parse(string fileName)
    {
        var name = Path.GetFileNameWithoutExtension(fileName);
        var segments = name.Split('.', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        if (segments.Length == 0)
        {
            return new(null, null);
        }

        var modelCode = ExtractValueAfterFirstHyphen(segments[0]);
        var registration = segments.Skip(1)
            .Select(ExtractNumericValueAfterLastHyphen)
            .FirstOrDefault(static value => value is not null);

        return new(modelCode, registration);
    }

    private static string? ExtractValueAfterFirstHyphen(string value)
    {
        var separatorIndex = value.IndexOf('-');
        return separatorIndex is < 1 || separatorIndex == value.Length - 1
            ? null
            : value[(separatorIndex + 1)..];
    }

    private static string? ExtractNumericValueAfterLastHyphen(string value)
    {
        var separatorIndex = value.LastIndexOf('-');
        if (separatorIndex < 0 || separatorIndex == value.Length - 1)
        {
            return null;
        }

        var candidate = value[(separatorIndex + 1)..];
        return candidate.All(char.IsDigit) ? candidate : null;
    }
}