namespace HelpDesk.Application.DTOs.TicketCategories;

public class UpdateTicketCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}