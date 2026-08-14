using DocumentValidator.Domain.DocumentModels;

namespace DocumentValidator.Application.Validation;

public sealed class DocumentModelIdentifier
{
    public string? Identify(string fileName, IReadOnlyDictionary<string, DocumentModel> models)
    {
        var name = Path.GetFileNameWithoutExtension(fileName);
        return models.Keys.OrderByDescending(static x => x.Length).FirstOrDefault(code => name.Contains(code, StringComparison.OrdinalIgnoreCase));
    }
}
