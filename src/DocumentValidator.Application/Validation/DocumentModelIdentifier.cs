using DocumentValidator.Domain.DocumentModels;

namespace DocumentValidator.Application.Validation;

public sealed class DocumentModelIdentifier
{
    public string? Identify(string fileName, IReadOnlyDictionary<string, DocumentModel> models)
    {
        var candidateCode = DocumentFileNameParser.Parse(fileName).ModelCode;
        return candidateCode is null
            ? null
            : models.Keys.FirstOrDefault(modelCode =>
                string.Equals(modelCode, candidateCode, StringComparison.OrdinalIgnoreCase));
    }
}