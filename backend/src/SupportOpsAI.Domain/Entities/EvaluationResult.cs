namespace SupportOpsAI.Domain.Entities;

public sealed class EvaluationResult
{
    private EvaluationResult()
    {
    }

    public EvaluationResult(
        string id,
        string caseId,
        string name,
        bool passed,
        double score,
        string notes,
        DateTimeOffset createdAt)
    {
        Id = RequireValue(id, nameof(id));
        CaseId = RequireValue(caseId, nameof(caseId));
        Name = RequireValue(name, nameof(name));
        Passed = passed;
        Score = score;
        Notes = RequireValue(notes, nameof(notes));
        CreatedAt = createdAt;
    }

    public string Id { get; private set; } = string.Empty;

    public string CaseId { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public bool Passed { get; private set; }

    public double Score { get; private set; }

    public string Notes { get; private set; } = string.Empty;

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
