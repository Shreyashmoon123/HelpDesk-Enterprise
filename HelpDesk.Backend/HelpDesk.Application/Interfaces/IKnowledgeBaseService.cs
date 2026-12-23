using HelpDesk.Application.DTOs.KnowledgeBase;

namespace HelpDesk.Application.Interfaces;

public interface IKnowledgeBaseService
{
    Task<KnowledgeArticleResponse> CreateAsync(
        Guid authorId,
        CreateKnowledgeArticleRequest request);

    Task<KnowledgeArticleResponse?> GetByIdAsync(
        Guid id,
        Guid? currentUserId);

    Task<List<KnowledgeArticleResponse>> GetPublishedAsync(
        string? search,
        string? category);

    Task<List<KnowledgeArticleResponse>> GetMyArticlesAsync(Guid authorId);

    Task<KnowledgeArticleResponse?> UpdateAsync(
        Guid id,
        Guid authorId,
        UpdateKnowledgeArticleRequest request);

    Task<bool> PublishAsync(Guid id, Guid authorId);

    Task<bool> DeleteAsync(Guid id, Guid authorId);
}