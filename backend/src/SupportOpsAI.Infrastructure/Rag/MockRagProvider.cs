using SupportOpsAI.Application;
using SupportOpsAI.Contracts;

namespace SupportOpsAI.Infrastructure.Rag;

public sealed class MockRagProvider : IRagProvider
{
    private static readonly KnowledgeCitation[] Citations =
    [
        new(
            new CitationDto(
                "knowledge-refund-policy",
                "Refund Policy",
                "Customers may request a refund within 30 days when the order is eligible.",
                0.94),
            ["refund", "return", "money back", "chargeback"]),
        new(
            new CitationDto(
                "knowledge-shipping-policy",
                "Shipping Policy",
                "Support should check tracking and carrier status before promising a replacement.",
                0.91),
            ["shipping", "shipment", "delivery", "tracking", "delayed", "late", "lost"]),
        new(
            new CitationDto(
                "knowledge-wrong-item-policy",
                "Wrong Item Policy",
                "When a customer receives the wrong item, collect the order number and replacement details.",
                0.92),
            ["wrong item", "incorrect item", "different item", "not what i ordered", "did not order"])
    ];

    public Task<IReadOnlyList<CitationDto>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(query))
        {
            return Task.FromResult<IReadOnlyList<CitationDto>>([]);
        }

        var normalizedQuery = query.ToLowerInvariant();
        var matches = Citations
            .Select(citation => new
            {
                citation.Citation,
                Score = citation.Keywords.Count(normalizedQuery.Contains)
            })
            .Where(match => match.Score > 0)
            .OrderByDescending(match => match.Score)
            .ThenByDescending(match => match.Citation.RelevanceScore)
            .Select(match => match.Citation)
            .ToArray();

        return Task.FromResult<IReadOnlyList<CitationDto>>(matches);
    }

    private sealed record KnowledgeCitation(CitationDto Citation, IReadOnlyList<string> Keywords);
}
