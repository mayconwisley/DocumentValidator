namespace DocumentValidator.Domain.DocumentModels;

public sealed class DocumentModelGroup
{
    private DocumentModelGroup() { }

    private DocumentModelGroup(string code, string? description)
    {
        Id = Guid.NewGuid();
        Update(code, description, true);
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public bool IsActive { get; private set; }

    public static DocumentModelGroup Create(string code, string? description) => new(code, description);

    public void Update(string code, string? description, bool isActive)
    {
        Code = Required(code, nameof(code)).ToUpperInvariant();
        Description = string.IsNullOrWhiteSpace(description) ? string.Empty : description.Trim();
        IsActive = isActive;
    }

    public void Deactivate() => IsActive = false;

    private static string Required(string value, string parameterName) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("O valor é obrigatório.", parameterName) : value.Trim();
}
