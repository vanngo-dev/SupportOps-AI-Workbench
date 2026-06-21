using SupportOpsAI.Domain.Entities;

namespace SupportOpsAI.Domain.Repositories;

public interface IKnowledgeRepository
{
    Task SaveAsync(KnowledgeDocument document, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KnowledgeDocument>> ListAsync(CancellationToken cancellationToken = default);

    Task<KnowledgeDocument?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
}
