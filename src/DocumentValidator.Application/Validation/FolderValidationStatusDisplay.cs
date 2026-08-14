using DocumentValidator.Domain.Validation;

namespace DocumentValidator.Application.Validation;

public static class FolderValidationStatusDisplay
{
    public static string ToPortuguese(FolderValidationStatus status) => status switch
    {
        FolderValidationStatus.Complete => "Completa",
        FolderValidationStatus.Incomplete => "Incompleta",
        FolderValidationStatus.Divergent => "Divergente",
        FolderValidationStatus.Error => "Erro",
        _ => status.ToString()
    };
}
