using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.DTOs.Tickets;

public class UpdateTicketPriorityRequest
{
    public TicketPriority Priority { get; set; }
    public Guid ChangedByUserId { get; set; }
}