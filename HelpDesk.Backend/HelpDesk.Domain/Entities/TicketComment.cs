namespace HelpDesk.Domain.Entities;

public class TicketComment : AuditableEntity
{
    public Guid TicketId { get; set; }

    public Ticket Ticket { get; set; } = null!;

    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public string Content { get; set; } = string.Empty;

    public bool IsInternal { get; set; }
}