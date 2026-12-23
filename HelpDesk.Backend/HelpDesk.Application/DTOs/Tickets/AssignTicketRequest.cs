namespace HelpDesk.Application.DTOs.Tickets;

public class AssignTicketRequest
{
    public Guid AssignedToUserId { get; set; }
    public Guid ChangedByUserId { get; set; }
}