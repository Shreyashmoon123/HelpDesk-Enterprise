namespace HelpDesk.Domain.Entities;

public class Department : AuditableEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<User> Users { get; set; } = new List<User>();

    public ICollection<Team> Teams { get; set; } = new List<Team>();

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}