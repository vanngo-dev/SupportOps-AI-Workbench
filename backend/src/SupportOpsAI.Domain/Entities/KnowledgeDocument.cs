namespace SupportOpsAI.Domain.Entities;

public sealed class KnowledgeDocument
{
    private List<string> _tags = [];

    private KnowledgeDocument()
    {
    }

    public KnowledgeDocument(
        string id,
        string title,
        string content,
        IEnumerable<string>? tags,
        DateTimeOffset createdAt)
    {
        Id = RequireValue(id, nameof(id));
        Title = RequireValue(title, nameof(title));
        Content = RequireValue(content, nameof(content));
        _tags = tags?.Where(tag => !string.IsNullOrWhiteSpace(tag)).Select(tag => tag.Trim()).ToList() ?? [];
        CreatedAt = createdAt;
    }

    public string Id { get; private set; } = string.Empty;

    public string Title { get; private set; } = string.Empty;

    public string Content { get; private set; } = string.Empty;

    public IReadOnlyList<string> Tags => _tags;

    public DateTimeOffset CreatedAt { get; private set; }

    private static string RequireValue(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", parameterName);
        }

        return value;
    }
}
