namespace HelpDesk.Application.DTOs.Dashboard;

public class RecentTicketResponse
{
    public Guid Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public string Department { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}