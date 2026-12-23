namespace HelpDesk.Application.DTOs.KnowledgeBase;

public class UpdateKnowledgeArticleRequest
{
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Tags { get; set; }
}