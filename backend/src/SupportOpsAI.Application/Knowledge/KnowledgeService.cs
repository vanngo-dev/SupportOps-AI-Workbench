using SupportOpsAI.Contracts;
using SupportOpsAI.Domain.Entities;
using SupportOpsAI.Domain.Repositories;

namespace SupportOpsAI.Application.Knowledge;

public sealed class KnowledgeService(IKnowledgeRepository knowledgeRepository) : IKnowledgeService
{
    public async Task<CreateKnowledgeDocumentResponse> CreateKnowledgeDocumentAsync(
        CreateKnowledgeDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var document = new KnowledgeDocument(
            $"knowledge-{Guid.NewGuid():N}",
            request.Title,
            request.Content,
            request.Tags,
            DateTimeOffset.UtcNow);

        await knowledgeRepository.SaveAsync(document, cancellationToken);
        return new CreateKnowledgeDocumentResponse(ToDto(document));
    }

    public async Task<IReadOnlyList<KnowledgeDocumentDto>> ListKnowledgeDocumentsAsync(CancellationToken cancellationToken = default)
    {
        var documents = await knowledgeRepository.ListAsync(cancellationToken);
        return documents.Select(ToDto).ToArray();
    }

    private static KnowledgeDocumentDto ToDto(KnowledgeDocument document)
    {
        return new KnowledgeDocumentDto(document.Id, document.Title, document.Content, document.Tags, document.CreatedAt);
    }
}
