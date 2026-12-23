using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.DTOs.Tickets;

public class TicketResponse
{
    public Guid Id { get; set; }

    public string TicketNumber { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public TicketStatus Status { get; set; }

    public TicketPriority Priority { get; set; }

    public Guid CreatedByUserId { get; set; }

    public Guid? AssignedToUserId { get; set; }

    public Guid DepartmentId { get; set; }

    public Guid? TeamId { get; set; }

    public Guid? CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? SlaPolicyId { get; set; }

    public int? SlaResponseTimeMinutes { get; set; }

    public int? SlaResolutionTimeMinutes { get; set; }

    public DateTime? ResponseDeadline { get; set; }

    public DateTime? ResolutionDeadline { get; set; }

    public DateTime? FirstResponseAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public bool? IsResponseBreached { get; set; }

    public bool? IsResolutionBreached { get; set; }

    public double? ResponseMinutesRemaining { get; set; }

    public double? ResolutionMinutesRemaining { get; set; }
}