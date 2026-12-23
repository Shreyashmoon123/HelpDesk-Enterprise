using HelpDesk.Application.DTOs.KnowledgeBase;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class KnowledgeBaseService : IKnowledgeBaseService
{
    private readonly IKnowledgeArticleRepository _repository;

    public KnowledgeBaseService(IKnowledgeArticleRepository repository)
    {
        _repository = repository;
    }

    public async Task<KnowledgeArticleResponse> CreateAsync(
        Guid authorId,
        CreateKnowledgeArticleRequest request)
    {
        if (authorId == Guid.Empty)
            throw new ArgumentException("Author ID is required.");

        ValidateArticle(
            request.Title,
            request.Summary,
            request.Content,
            request.Category);

        var article = new KnowledgeArticle
        {
            Title = request.Title.Trim(),
            Summary = request.Summary.Trim(),
            Content = request.Content.Trim(),
            Category = request.Category.Trim(),
            Tags = NormalizeTags(request.Tags),
            AuthorId = authorId,
            IsPublished = false,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.CreateAsync(article);

        var savedArticle = await _repository.GetByIdAsync(article.Id);

        return MapToResponse(savedArticle!);
    }

    public async Task<KnowledgeArticleResponse?> GetByIdAsync(
        Guid id,
        Guid? currentUserId)
    {
        var article = await _repository.GetByIdAsync(id);

        if (article is null)
            return null;

        if (!article.IsPublished && article.AuthorId != currentUserId)
            return null;

        return MapToResponse(article);
    }

    public async Task<List<KnowledgeArticleResponse>> GetPublishedAsync(
        string? search,
        string? category)
    {
        var articles = await _repository.GetPublishedAsync(search, category);

        return articles.Select(MapToResponse).ToList();
    }

    public async Task<List<KnowledgeArticleResponse>> GetMyArticlesAsync(
        Guid authorId)
    {
        var articles = await _repository.GetByAuthorAsync(authorId);

        return articles.Select(MapToResponse).ToList();
    }

    public async Task<KnowledgeArticleResponse?> UpdateAsync(
        Guid id,
        Guid authorId,
        UpdateKnowledgeArticleRequest request)
    {
        ValidateArticle(
            request.Title,
            request.Summary,
            request.Content,
            request.Category);

        var article = await _repository.GetByIdAsync(id);

        if (article is null || article.AuthorId != authorId)
            return null;

        article.Title = request.Title.Trim();
        article.Summary = request.Summary.Trim();
        article.Content = request.Content.Trim();
        article.Category = request.Category.Trim();
        article.Tags = NormalizeTags(request.Tags);
        article.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();

        var updatedArticle = await _repository.GetByIdAsync(id);

        return MapToResponse(updatedArticle!);
    }

    public async Task<bool> PublishAsync(Guid id, Guid authorId)
    {
        var article = await _repository.GetByIdAsync(id);

        if (article is null || article.AuthorId != authorId)
            return false;

        if (!article.IsPublished)
        {
            article.IsPublished = true;
            article.PublishedAt = DateTime.UtcNow;
            article.UpdatedAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, Guid authorId)
    {
        var article = await _repository.GetByIdAsync(id);

        if (article is null || article.AuthorId != authorId)
            return false;

        await _repository.DeleteAsync(article);

        return true;
    }

    private static void ValidateArticle(
        string title,
        string summary,
        string content,
        string category)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.");

        if (title.Trim().Length > 200)
            throw new ArgumentException("Title cannot exceed 200 characters.");

        if (string.IsNullOrWhiteSpace(summary))
            throw new ArgumentException("Summary is required.");

        if (summary.Trim().Length > 500)
            throw new ArgumentException("Summary cannot exceed 500 characters.");

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content is required.");

        if (content.Trim().Length > 20000)
            throw new ArgumentException("Content cannot exceed 20000 characters.");

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category is required.");

        if (category.Trim().Length > 100)
            throw new ArgumentException("Category cannot exceed 100 characters.");
    }

    private static string? NormalizeTags(string? tags)
    {
        return string.IsNullOrWhiteSpace(tags) ? null : tags.Trim();
    }

    private static KnowledgeArticleResponse MapToResponse(
        KnowledgeArticle article)
    {
        return new KnowledgeArticleResponse
        {
            Id = article.Id,
            Title = article.Title,
            Summary = article.Summary,
            Content = article.Content,
            Category = article.Category,
            Tags = article.Tags,
            AuthorId = article.AuthorId,
            AuthorName = $"{article.Author.FirstName} {article.Author.LastName}",
            IsPublished = article.IsPublished,
            PublishedAt = article.PublishedAt,
            CreatedAt = article.CreatedAt,
            UpdatedAt = article.UpdatedAt
        };
    }
}