namespace SupportOpsAI.Domain.Entities;

public sealed class Ticket
{
    private Ticket()
    {
    }

    public Ticket(
        string id,
        string externalId,
        string customerName,
        string email,
        string subject,
        string body,
        string status,
        DateTimeOffset createdAt,
        DateTimeOffset importedAt)
    {
        Id = RequireValue(id, nameof(id));
        ExternalId = RequireValue(externalId, nameof(externalId));
        CustomerName = RequireValue(customerName, nameof(customerName));
        Email = RequireValue(email, nameof(email));
        Subject = RequireValue(subject, nameof(subject));
        Body = RequireValue(body, nameof(body));
        Status = RequireValue(status, nameof(status));
        CreatedAt = createdAt;
        ImportedAt = importedAt;
    }

    public string Id { get; private set; } = string.Empty;

    public string ExternalId { get; private set; } = string.Empty;

    public string CustomerName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string Subject { get; private set; } = string.Empty;

    public string Body { get; private set; } = string.Empty;

    public string Status { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ImportedAt { get; private set; }

    private static string RequireValue(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", parameterName);
        }

        return value;
    }
}
