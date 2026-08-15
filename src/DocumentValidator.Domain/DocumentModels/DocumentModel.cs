namespace DocumentValidator.Domain.DocumentModels;

public sealed class DocumentModel
{
    private readonly List<DocumentModelGroup> _groups = [];
    private DocumentModel() { }

    private DocumentModel(string code, string name, bool isRequired, int expectedOccurrences, string? contentSignature)
    {
        Id = Guid.NewGuid();
        Update(code, name, isRequired, expectedOccurrences, contentSignature, true);
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public bool IsRequired { get; private set; }
    public int ExpectedOccurrences { get; private set; }
    public string? ContentSignature { get; private set; }
    public bool IsActive { get; private set; }
    public IReadOnlyCollection<DocumentModelGroup> Groups => _groups;

    public static DocumentModel Create(string code, string name, bool isRequired, int expectedOccurrences, string? contentSignature) =>
        new(code, name, isRequired, expectedOccurrences, contentSignature);

    public void Update(string code, string name, bool isRequired, int expectedOccurrences, string? contentSignature, bool isActive)
    {
        Code = Required(code, nameof(code)).ToUpperInvariant();
        Name = Required(name, nameof(name));
        if (expectedOccurrences < 1) throw new ArgumentOutOfRangeException(nameof(expectedOccurrences), "A quantidade esperada deve ser ao menos 1.");
        IsRequired = isRequired;
        ExpectedOccurrences = expectedOccurrences;
        ContentSignature = string.IsNullOrWhiteSpace(contentSignature) ? null : contentSignature.Trim();
        IsActive = isActive;
    }

    public void Deactivate() => IsActive = false;

    public void SetGroups(IEnumerable<DocumentModelGroup> groups)
    {
        _groups.Clear();
        _groups.AddRange(groups.DistinctBy(x => x.Id));
    }

    private static string Required(string value, string parameterName) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("O valor é obrigatório.", parameterName) : value.Trim();
}
