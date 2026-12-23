namespace HelpDesk.Domain.Entities;

public class KnowledgeArticle : AuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Tags { get; set; }

    public Guid AuthorId { get; set; }
    public User Author { get; set; } = null!;

    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
}