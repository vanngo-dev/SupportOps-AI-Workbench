using System.Text.RegularExpressions;
using SupportOpsAI.Application;
using SupportOpsAI.Contracts;

namespace SupportOpsAI.Infrastructure.Ai;

public sealed partial class MockAiProvider : IAiProvider
{
    public Task<TriageResultDto> TriageAsync(TicketDto ticket, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var text = Normalize(ticket);
        var category = ClassifyCategory(text);
        var priority = ClassifyPriority(text, category);
        var missingInformation = DetectMissingInformation(text, category);

        var result = new TriageResultDto(
            ticket.Id,
            category,
            priority,
            BuildSummary(category),
            missingInformation,
            category == "general" ? 0.66 : 0.88,
            DateTimeOffset.UtcNow);

        return Task.FromResult(result);
    }

    public Task<DraftReplyDto> DraftReplyAsync(
        TicketDto ticket,
        IReadOnlyList<CitationDto> citations,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var text = Normalize(ticket);
        var category = ClassifyCategory(text);
        var policySentence = citations.Count == 0
            ? "I will review the details and follow up with the next best step."
            : $"Based on our {citations[0].Title.ToLowerInvariant()}, I will make sure we handle this according to policy.";

        var body = category switch
        {
            "refund" => $"Hi {ticket.CustomerName}, thanks for reaching out. I understand you are asking about a refund. {policySentence} Please share any missing order details so we can resolve this quickly.",
            "shipping" => $"Hi {ticket.CustomerName}, thanks for reaching out. I am sorry the shipment is not where you expected it to be. {policySentence} I will check the tracking details and send you an update.",
            "order_issue" => $"Hi {ticket.CustomerName}, thanks for reaching out. I am sorry there was a problem with your order. {policySentence} Please send the order number if it was not included so we can correct it quickly.",
            _ => $"Hi {ticket.CustomerName}, thanks for reaching out. I understand your request and will review the account details. {policySentence}"
        };

        var result = new DraftReplyDto(ticket.Id, body, citations, DateTimeOffset.UtcNow);
        return Task.FromResult(result);
    }

    private static string Normalize(TicketDto ticket)
    {
        return $"{ticket.Subject} {ticket.Body}".ToLowerInvariant();
    }

    private static string ClassifyCategory(string text)
    {
        if (ContainsAny(text, "refund", "return", "money back", "chargeback"))
        {
            return "refund";
        }

        if (ContainsAny(text, "shipping", "shipment", "tracking", "delivery", "delivered", "late", "delayed", "arrived"))
        {
            return "shipping";
        }

        if (ContainsAny(text, "wrong item", "incorrect item", "different item", "not what i ordered", "did not order", "order issue"))
        {
            return "order_issue";
        }

        return "general";
    }

    private static string ClassifyPriority(string text, string category)
    {
        if (ContainsAny(text, "urgent", "asap", "immediately", "chargeback", "legal"))
        {
            return "urgent";
        }

        if (category == "refund" && ContainsAny(text, "charged twice", "duplicate charge", "expensive"))
        {
            return "high";
        }

        if (category == "shipping" && ContainsAny(text, "missing", "lost", "delayed", "late"))
        {
            return "high";
        }

        return category == "general" ? "low" : "normal";
    }

    private static IReadOnlyList<string> DetectMissingInformation(string text, string category)
    {
        if (category == "order_issue" && !OrderNumberRegex().IsMatch(text))
        {
            return ["order_number"];
        }

        return [];
    }

    private static string BuildSummary(string category)
    {
        return category switch
        {
            "refund" => "Customer is asking for help with a refund.",
            "shipping" => "Customer is asking for help with shipping or delivery.",
            "order_issue" => "Customer reported an order issue.",
            _ => "Customer needs support follow-up."
        };
    }

    private static bool ContainsAny(string text, params string[] terms)
    {
        return terms.Any(text.Contains);
    }

    [GeneratedRegex(@"\b(?:so|ord|order)[-\s#:]*[a-z0-9-]*\d{3,}\b", RegexOptions.IgnoreCase)]
    private static partial Regex OrderNumberRegex();
}
