using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class KnowledgeArticleRepository : IKnowledgeArticleRepository
{
    private readonly ApplicationDbContext _context;

    public KnowledgeArticleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<KnowledgeArticle> CreateAsync(KnowledgeArticle article)
    {
        await _context.KnowledgeArticles.AddAsync(article);
        await _context.SaveChangesAsync();

        return article;
    }

    public async Task<KnowledgeArticle?> GetByIdAsync(Guid id)
    {
        return await _context.KnowledgeArticles
            .Include(x => x.Author)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<KnowledgeArticle>> GetAllAsync()
    {
        return await _context.KnowledgeArticles
            .Include(x => x.Author)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<KnowledgeArticle>> GetPublishedAsync(
        string? search,
        string? category)
    {
        var query = _context.KnowledgeArticles
            .Include(x => x.Author)
            .Where(x => x.IsPublished);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim();

            query = query.Where(x =>
                x.Title.Contains(searchTerm) ||
                x.Summary.Contains(searchTerm) ||
                x.Content.Contains(searchTerm) ||
                (x.Tags != null && x.Tags.Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var categoryTerm = category.Trim();

            query = query.Where(x => x.Category == categoryTerm);
        }

        return await query
            .OrderByDescending(x => x.PublishedAt)
            .ToListAsync();
    }

    public async Task<List<KnowledgeArticle>> GetByAuthorAsync(Guid authorId)
    {
        return await _context.KnowledgeArticles
            .Include(x => x.Author)
            .Where(x => x.AuthorId == authorId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(KnowledgeArticle article)
    {
        _context.KnowledgeArticles.Remove(article);
        await _context.SaveChangesAsync();
    }
}