using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SupportOpsAI.Domain.Entities;

namespace SupportOpsAI.Infrastructure.Persistence;

public sealed class SupportOpsDbContext : DbContext
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly ValueConverter<DateTimeOffset, long> DateTimeOffsetConverter = new(
        value => value.UtcTicks,
        value => new DateTimeOffset(value, TimeSpan.Zero));

    public SupportOpsDbContext(DbContextOptions<SupportOpsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<KnowledgeDocument> KnowledgeDocuments => Set<KnowledgeDocument>();

    public DbSet<EvaluationResult> EvaluationResults => Set<EvaluationResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureTickets(modelBuilder);
        ConfigureKnowledgeDocuments(modelBuilder);
        ConfigureEvaluationResults(modelBuilder);
    }

    private static void ConfigureTickets(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Ticket>();

        entity.ToTable("Tickets");
        entity.HasKey(ticket => ticket.Id);

        entity.Property(ticket => ticket.Id).HasMaxLength(128).IsRequired();
        entity.Property(ticket => ticket.ExternalId).HasMaxLength(256).IsRequired();
        entity.HasIndex(ticket => ticket.ExternalId).IsUnique();
        entity.Property(ticket => ticket.CustomerName).HasMaxLength(256).IsRequired();
        entity.Property(ticket => ticket.Email).HasMaxLength(320).IsRequired();
        entity.Property(ticket => ticket.Subject).HasMaxLength(512).IsRequired();
        entity.Property(ticket => ticket.Body).IsRequired();
        entity.Property(ticket => ticket.Status).HasMaxLength(64).IsRequired();
        entity.Property(ticket => ticket.CreatedAt).HasConversion(DateTimeOffsetConverter).IsRequired();
        entity.Property(ticket => ticket.ImportedAt).HasConversion(DateTimeOffsetConverter).IsRequired();
    }

    private static void ConfigureKnowledgeDocuments(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<KnowledgeDocument>();

        entity.ToTable("KnowledgeDocuments");
        entity.HasKey(document => document.Id);

        entity.Property(document => document.Id).HasMaxLength(128).IsRequired();
        entity.Property(document => document.Title).HasMaxLength(512).IsRequired();
        entity.Property(document => document.Content).IsRequired();
        entity.Ignore(document => document.Tags);
        entity.Property<List<string>>("_tags")
            .HasColumnName("Tags")
            .HasConversion(
                tags => JsonSerializer.Serialize(tags, JsonOptions),
                json => JsonSerializer.Deserialize<List<string>>(json, JsonOptions) ?? new List<string>())
            .Metadata.SetValueComparer(new ValueComparer<List<string>>(
                (left, right) => TagsEqual(left, right),
                tags => GetTagsHashCode(tags),
                tags => tags.ToList()));
        entity.Property(document => document.CreatedAt).HasConversion(DateTimeOffsetConverter).IsRequired();
    }

    private static void ConfigureEvaluationResults(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<EvaluationResult>();

        entity.ToTable("EvaluationResults");
        entity.HasKey(result => result.Id);

        entity.Property(result => result.Id).HasMaxLength(128).IsRequired();
        entity.Property(result => result.CaseId).HasMaxLength(128).IsRequired();
        entity.Property(result => result.Name).HasMaxLength(256).IsRequired();
        entity.Property(result => result.Passed).IsRequired();
        entity.Property(result => result.Score).IsRequired();
        entity.Property(result => result.Notes).IsRequired();
        entity.Property(result => result.CreatedAt).HasConversion(DateTimeOffsetConverter).IsRequired();
    }

    private static bool TagsEqual(IReadOnlyCollection<string>? left, IReadOnlyCollection<string>? right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }

        if (left is null || right is null || left.Count != right.Count)
        {
            return false;
        }

        return left.SequenceEqual(right, StringComparer.Ordinal);
    }

    private static int GetTagsHashCode(IEnumerable<string> tags)
    {
        var hashCode = new HashCode();

        foreach (var tag in tags)
        {
            hashCode.Add(tag, StringComparer.Ordinal);
        }

        return hashCode.ToHashCode();
    }
}
