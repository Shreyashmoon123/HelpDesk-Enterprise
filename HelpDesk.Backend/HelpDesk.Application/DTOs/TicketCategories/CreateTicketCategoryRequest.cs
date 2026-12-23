namespace HelpDesk.Application.DTOs.TicketCategories;

public class CreateTicketCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}