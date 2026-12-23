using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.DTOs.Tickets;

public class UpdateTicketStatusRequest
{
    public TicketStatus Status { get; set; }
    public Guid ChangedByUserId { get; set; }
}