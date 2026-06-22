using System.Text.RegularExpressions;
using SupportOpsAI.Application;
using SupportOpsAI.Contracts;

namespace SupportOpsAI.Infrastructure.Security;

public sealed class RegexPiiRedactor : IPiiRedactor
{
    private const string EmailType = "email";
    private const string PhoneType = "phone";
    private const string OrderNumberType = "order_number";

    private static readonly Regex EmailRegex = new(
        @"(?<![A-Z0-9._%+-])[A-Z0-9._%+-]+@(?:[A-Z0-9-]+\.)+[A-Z]{2,}(?![A-Z0-9-])",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    private static readonly Regex PhoneRegex = new(
        @"(?<!\w)(?:\+?1[\s.-]?)?(?:\(\d{3}\)|\d{3})[\s.-]?\d{3}[\s.-]?\d{4}(?:\s*(?:x|ext\.?|extension)\s*\d{1,6})?(?!\w)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    private static readonly Regex OrderNumberRegex = new(
        @"(?<!\w)(?<prefix>(?:order|ord)\s*(?:number|no\.?|#|id)?\s*(?:is\s*)?[:#-]?\s*)(?<value>(?=[A-Z0-9-]*\d)[A-Z0-9][A-Z0-9-]{4,})(?![A-Z0-9-])",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    public Task<RedactionResultDto> RedactAsync(RedactionRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();

        var redactedText = request.Text;
        var detectedTypes = new List<string>();
        var replacementCount = 0;

        redactedText = Redact(redactedText, EmailRegex, "[EMAIL]", EmailType, detectedTypes, ref replacementCount);
        redactedText = Redact(redactedText, PhoneRegex, "[PHONE]", PhoneType, detectedTypes, ref replacementCount);
        redactedText = RedactOrderNumbers(redactedText, detectedTypes, ref replacementCount);

        var result = new RedactionResultDto(redactedText, detectedTypes, replacementCount);
        return Task.FromResult(result);
    }

    private static string Redact(
        string text,
        Regex regex,
        string replacement,
        string detectedType,
        List<string> detectedTypes,
        ref int replacementCount)
    {
        var count = 0;
        var redactedText = regex.Replace(
            text,
            _ =>
            {
                count++;
                return replacement;
            });

        if (count > 0)
        {
            detectedTypes.Add(detectedType);
            replacementCount += count;
        }

        return redactedText;
    }

    private static string RedactOrderNumbers(string text, List<string> detectedTypes, ref int replacementCount)
    {
        var count = 0;
        var redactedText = OrderNumberRegex.Replace(
            text,
            match =>
            {
                count++;
                return match.Groups["prefix"].Value + "[ORDER_NUMBER]";
            });

        if (count > 0)
        {
            detectedTypes.Add(OrderNumberType);
            replacementCount += count;
        }

        return redactedText;
    }
}
