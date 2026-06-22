using System.Text;
using SupportOpsAI.Contracts;
using SupportOpsAI.Domain.Entities;
using SupportOpsAI.Domain.Repositories;

namespace SupportOpsAI.Application.Tickets;

public sealed class TicketService(ITicketRepository ticketRepository) : ITicketService
{
    public async Task<ImportTicketsResponse> ImportTicketsAsync(ImportTicketsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var rows = ParseCsv(request.CsvContent);
        if (rows.Count == 0)
        {
            return new ImportTicketsResponse(0, 0, []);
        }

        var header = rows[0]
            .Select((name, index) => new { Name = NormalizeHeader(name), Index = index })
            .ToDictionary(column => column.Name, column => column.Index, StringComparer.OrdinalIgnoreCase);

        var imported = new List<TicketSummaryDto>();
        var skipped = 0;

        foreach (var row in rows.Skip(1))
        {
            try
            {
                var externalId = GetField(row, header, "external_id");
                var ticket = new Ticket(
                    CreateTicketId(externalId),
                    externalId,
                    GetField(row, header, "customer_name"),
                    GetField(row, header, "email"),
                    GetField(row, header, "subject"),
                    GetField(row, header, "body"),
                    "open",
                    ParseDate(GetField(row, header, "created_at")),
                    DateTimeOffset.UtcNow);

                await ticketRepository.SaveAsync(ticket, cancellationToken);
                imported.Add(ToSummaryDto(ticket));
            }
            catch (Exception) when (!cancellationToken.IsCancellationRequested)
            {
                skipped++;
            }
        }

        return new ImportTicketsResponse(imported.Count, skipped, imported);
    }

    public async Task<IReadOnlyList<TicketSummaryDto>> ListTicketsAsync(CancellationToken cancellationToken = default)
    {
        var tickets = await ticketRepository.ListAsync(cancellationToken);
        return tickets.Select(ToSummaryDto).ToArray();
    }

    public async Task<TicketDto?> GetTicketAsync(string id, CancellationToken cancellationToken = default)
    {
        var ticket = await ticketRepository.GetByIdAsync(id, cancellationToken);
        return ticket is null ? null : ToDto(ticket);
    }

    private static IReadOnlyList<IReadOnlyList<string>> ParseCsv(string csv)
    {
        var rows = new List<IReadOnlyList<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;

        for (var index = 0; index < csv.Length; index++)
        {
            var current = csv[index];

            if (current == '"')
            {
                if (inQuotes && index + 1 < csv.Length && csv[index + 1] == '"')
                {
                    field.Append('"');
                    index++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (current == ',' && !inQuotes)
            {
                row.Add(field.ToString());
                field.Clear();
            }
            else if ((current == '\r' || current == '\n') && !inQuotes)
            {
                if (current == '\r' && index + 1 < csv.Length && csv[index + 1] == '\n')
                {
                    index++;
                }

                row.Add(field.ToString());
                field.Clear();
                if (row.Any(value => !string.IsNullOrWhiteSpace(value)))
                {
                    rows.Add(row.ToArray());
                }

                row.Clear();
            }
            else
            {
                field.Append(current);
            }
        }

        row.Add(field.ToString());
        if (row.Any(value => !string.IsNullOrWhiteSpace(value)))
        {
            rows.Add(row.ToArray());
        }

        return rows;
    }

    private static string GetField(IReadOnlyList<string> row, IReadOnlyDictionary<string, int> header, string name)
    {
        if (!header.TryGetValue(name, out var index) || index >= row.Count || string.IsNullOrWhiteSpace(row[index]))
        {
            throw new ArgumentException($"CSV field '{name}' is required.");
        }

        return row[index].Trim();
    }

    private static DateTimeOffset ParseDate(string value)
    {
        return DateTimeOffset.TryParse(value, out var parsed) ? parsed : DateTimeOffset.UtcNow;
    }

    private static string CreateTicketId(string externalId)
    {
        var chars = externalId
            .Trim()
            .ToLowerInvariant()
            .Select(character => char.IsLetterOrDigit(character) ? character : '-')
            .ToArray();

        return $"ticket-{new string(chars).Trim('-')}";
    }

    private static string NormalizeHeader(string value)
    {
        return value.Trim().ToLowerInvariant();
    }

    private static TicketSummaryDto ToSummaryDto(Ticket ticket)
    {
        return new TicketSummaryDto(ticket.Id, ticket.ExternalId, ticket.CustomerName, ticket.Subject, ticket.Status, ticket.CreatedAt);
    }

    private static TicketDto ToDto(Ticket ticket)
    {
        return new TicketDto(
            ticket.Id,
            ticket.ExternalId,
            ticket.CustomerName,
            ticket.Email,
            ticket.Subject,
            ticket.Body,
            ticket.Status,
            ticket.CreatedAt,
            ticket.ImportedAt);
    }
}
