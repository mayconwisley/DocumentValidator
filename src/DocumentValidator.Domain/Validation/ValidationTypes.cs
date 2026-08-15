namespace DocumentValidator.Domain.Validation;

public enum FolderValidationStatus { Complete, Incomplete, Divergent, Error }
public enum DocumentValidationStatus { Valid, Missing, Duplicate, Unrecognized, ContentMismatch, Merged, Error }
public enum ValidationIssueType { MissingRequired, OccurrenceMismatch, DuplicateDocument, UnrecognizedDocument, ContentMismatch, MergedPdfAmbiguous, MergedPdfPagesMismatch, PdfReadError, ModelGroupAmbiguous, ModelGroupNotIdentified }

public sealed record ValidationIssue(ValidationIssueType Type, string Message, string? ModelCode = null, string? FilePath = null);

public sealed record DocumentValidationResult(
    string FilePath,
    string FileName,
    string? ModelCode,
    string? ModelName,
    int? PageCount,
    DocumentValidationStatus Status,
    string? Message);

public sealed record DocumentModelGroupMatch(string Code, string Description);

public sealed record FolderValidationResult(
    string FolderPath,
    IReadOnlyList<DocumentValidationResult> Documents,
    IReadOnlyList<ValidationIssue> Issues,
    int IndividualPages,
    int? MergedPages,
    FolderValidationStatus Status,
    string? MergedPdfPath = null,
    IReadOnlyList<DocumentModelGroupMatch>? DetectedGroups = null);
