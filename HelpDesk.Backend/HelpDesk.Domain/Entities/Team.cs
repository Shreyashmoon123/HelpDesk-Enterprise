namespace HelpDesk.Domain.Entities;

public class Team : AuditableEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public Guid DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    public ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}