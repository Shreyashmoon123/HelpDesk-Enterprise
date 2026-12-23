using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.DTOs.Tickets;

public class CreateTicketRequest
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public TicketPriority Priority { get; set; } = TicketPriority.Medium;

    public Guid CreatedByUserId { get; set; }

    public Guid DepartmentId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? TeamId { get; set; }
}