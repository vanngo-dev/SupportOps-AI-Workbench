using SupportOpsAI.Domain.Entities;

namespace SupportOpsAI.Domain.Repositories;

public interface IEvaluationRepository
{
    Task SaveAsync(EvaluationResult result, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EvaluationResult>> ListAsync(CancellationToken cancellationToken = default);

    Task<EvaluationResult?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
}
