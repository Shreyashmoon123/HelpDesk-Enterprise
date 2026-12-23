
using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.DTOs.Sla;

public class UpdateSlaPolicyRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TicketPriority Priority { get; set; }
    public int ResponseTimeMinutes { get; set; }
    public int ResolutionTimeMinutes { get; set; }
    public bool IsActive { get; set; }
}
