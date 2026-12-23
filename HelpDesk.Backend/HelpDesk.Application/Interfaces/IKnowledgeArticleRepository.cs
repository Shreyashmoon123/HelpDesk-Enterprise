using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface IKnowledgeArticleRepository
{
    Task<KnowledgeArticle> CreateAsync(KnowledgeArticle article);
    Task<KnowledgeArticle?> GetByIdAsync(Guid id);
    Task<List<KnowledgeArticle>> GetAllAsync();
    Task<List<KnowledgeArticle>> GetPublishedAsync(string? search, string? category);
    Task<List<KnowledgeArticle>> GetByAuthorAsync(Guid authorId);
    Task SaveChangesAsync();
    Task DeleteAsync(KnowledgeArticle article);
}