
using HelpDesk.Application.DTOs.Tickets;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ISlaPolicyRepository _slaPolicyRepository;
    private readonly INotificationService _notificationService;

    public TicketService(
        ITicketRepository ticketRepository,
        ISlaPolicyRepository slaPolicyRepository,
        INotificationService notificationService)
    {
        _ticketRepository = ticketRepository;
        _slaPolicyRepository = slaPolicyRepository;
        _notificationService = notificationService;
    }

    public async Task<TicketResponse> CreateAsync(
        CreateTicketRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Ticket title is required.");

        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ArgumentException("Ticket description is required.");

        if (request.CreatedByUserId == Guid.Empty)
            throw new ArgumentException("CreatedByUserId is required.");

        if (!await _ticketRepository.UserExistsAsync(
                request.CreatedByUserId, cancellationToken))
            throw new ArgumentException("Creating user not found.");

        if (request.DepartmentId == Guid.Empty)
            throw new ArgumentException("DepartmentId is required.");

        if (!Enum.IsDefined(request.Priority))
            throw new ArgumentException("Invalid ticket priority.");

        if (request.CategoryId.HasValue)
        {
            var categoryExists =
                await _ticketRepository.CategoryExistsAsync(
                    request.CategoryId.Value,
                    cancellationToken);

            if (!categoryExists)
                throw new ArgumentException(
                    "Selected ticket category does not exist or is inactive.");
        }

        var ticket = new Ticket
        {
            TicketNumber = $"HD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}",
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Priority = request.Priority,
            CreatedByUserId = request.CreatedByUserId,
            DepartmentId = request.DepartmentId,
            TeamId = request.TeamId,
            CategoryId = request.CategoryId
        };

        var policy =
            await _slaPolicyRepository.GetActiveByPriorityAsync(
                ticket.Priority,
                cancellationToken);

        if (policy != null)
        {
            ticket.SlaPolicyId = policy.Id;
            ticket.SlaResponseTimeMinutes = policy.ResponseTimeMinutes;
            ticket.SlaResolutionTimeMinutes = policy.ResolutionTimeMinutes;

            ticket.ResponseDeadline =
                ticket.CreatedAt.AddMinutes(policy.ResponseTimeMinutes);

            ticket.ResolutionDeadline =
                ticket.CreatedAt.AddMinutes(policy.ResolutionTimeMinutes);
        }

        ticket.History.Add(new TicketHistory
        {
            ChangedByUserId = request.CreatedByUserId,
            Action = "Created",
            NewValue = ticket.Status.ToString()
        });

        if (policy != null)
        {
            ticket.History.Add(new TicketHistory
            {
                ChangedByUserId = request.CreatedByUserId,
                Action = "SlaAssigned",
                NewValue = policy.Name
            });
        }

        await _ticketRepository.AddAsync(ticket, cancellationToken);
        await _ticketRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(ticket);
    }

    public async Task<IReadOnlyList<TicketResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var tickets =
            await _ticketRepository.GetAllAsync(cancellationToken);

        return tickets.Select(MapToResponse).ToList();
    }

    public async Task<TicketResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var ticket =
            await _ticketRepository.GetByIdAsync(id, cancellationToken);

        return ticket is null ? null : MapToResponse(ticket);
    }

    public async Task UpdateStatusAsync(
        Guid id,
        UpdateTicketStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var ticket =
            await GetRequiredTicketAsync(id, cancellationToken);

        await ValidateChangedByUserAsync(
            request.ChangedByUserId,
            cancellationToken);

        if (!Enum.IsDefined(request.Status))
            throw new ArgumentException("Invalid ticket status.");

        if (ticket.Status == request.Status)
            throw new ArgumentException("Ticket already has this status.");

        if (!IsValidStatusTransition(ticket.Status, request.Status))
            throw new ArgumentException(
                $"Status cannot be changed from {ticket.Status} to {request.Status}.");

        var oldStatus = ticket.Status;
        var now = DateTime.UtcNow;

        ticket.Status = request.Status;
        ticket.UpdatedAt = now;

        if (request.Status == TicketStatus.InProgress &&
            ticket.FirstResponseAt == null)
        {
            ticket.FirstResponseAt = now;
        }

        if (request.Status == TicketStatus.Resolved)
        {
            ticket.ResolvedAt = now;
        }

        if (request.Status == TicketStatus.Reopened)
        {
            ticket.ResolvedAt = null;

            if (ticket.SlaResolutionTimeMinutes.HasValue)
            {
                ticket.ResolutionDeadline = now.AddMinutes(
                    ticket.SlaResolutionTimeMinutes.Value);
            }
        }

        ticket.History.Add(new TicketHistory
        {
            ChangedByUserId = request.ChangedByUserId,
            Action = "StatusChanged",
            OldValue = oldStatus.ToString(),
            NewValue = request.Status.ToString()
        });

        await _ticketRepository.SaveChangesAsync(cancellationToken);

        var recipients = new List<Guid>
        {
            ticket.CreatedByUserId
        };

        if (ticket.AssignedToUserId.HasValue)
            recipients.Add(ticket.AssignedToUserId.Value);

        await NotifyUsersAsync(
            recipients,
            request.ChangedByUserId,
            "Ticket Status Updated",
            $"Ticket {ticket.TicketNumber} status changed from {oldStatus} to {request.Status}.",
            "TicketStatusChanged");
    }

    public async Task AssignAsync(
        Guid id,
        AssignTicketRequest request,
        CancellationToken cancellationToken = default)
    {
        var ticket =
            await GetRequiredTicketAsync(id, cancellationToken);

        await ValidateChangedByUserAsync(
            request.ChangedByUserId,
            cancellationToken);

        if (request.AssignedToUserId == Guid.Empty ||
            !await _ticketRepository.UserExistsAsync(
                request.AssignedToUserId, cancellationToken))
        {
            throw new ArgumentException("Assigned user not found.");
        }

        if (ticket.AssignedToUserId == request.AssignedToUserId)
            throw new ArgumentException(
                "Ticket is already assigned to this user.");

        var oldAssignee =
            ticket.AssignedToUserId?.ToString() ?? "Unassigned";

        ticket.AssignedToUserId = request.AssignedToUserId;

        if (ticket.Status is TicketStatus.Open or TicketStatus.Reopened)
            ticket.Status = TicketStatus.Assigned;

        ticket.UpdatedAt = DateTime.UtcNow;

        ticket.History.Add(new TicketHistory
        {
            ChangedByUserId = request.ChangedByUserId,
            Action = "Assigned",
            OldValue = oldAssignee,
            NewValue = request.AssignedToUserId.ToString()
        });

        await _ticketRepository.SaveChangesAsync(cancellationToken);

        await NotifyUsersAsync(
            new[] { request.AssignedToUserId },
            request.ChangedByUserId,
            "New Ticket Assigned",
            $"Ticket {ticket.TicketNumber} - {ticket.Title} has been assigned to you.",
            "TicketAssigned");
    }

    public async Task UpdatePriorityAsync(
        Guid id,
        UpdateTicketPriorityRequest request,
        CancellationToken cancellationToken = default)
    {
        var ticket =
            await GetRequiredTicketAsync(id, cancellationToken);

        await ValidateChangedByUserAsync(
            request.ChangedByUserId,
            cancellationToken);

        if (!Enum.IsDefined(request.Priority))
            throw new ArgumentException("Invalid ticket priority.");

        if (ticket.Priority == request.Priority)
            throw new ArgumentException(
                "Ticket already has this priority.");

        var oldPriority = ticket.Priority;

        ticket.Priority = request.Priority;
        ticket.UpdatedAt = DateTime.UtcNow;

        var policy =
            await _slaPolicyRepository.GetActiveByPriorityAsync(
                request.Priority,
                cancellationToken);

        ticket.SlaPolicyId = policy?.Id;
        ticket.SlaResponseTimeMinutes = policy?.ResponseTimeMinutes;
        ticket.SlaResolutionTimeMinutes = policy?.ResolutionTimeMinutes;

        if (policy == null)
        {
            ticket.ResponseDeadline = null;
            ticket.ResolutionDeadline = null;
        }
        else
        {
            if (ticket.FirstResponseAt == null)
            {
                ticket.ResponseDeadline =
                    ticket.CreatedAt.AddMinutes(policy.ResponseTimeMinutes);
            }

            if (ticket.ResolvedAt == null)
            {
                ticket.ResolutionDeadline =
                    ticket.CreatedAt.AddMinutes(policy.ResolutionTimeMinutes);
            }
        }

        ticket.History.Add(new TicketHistory
        {
            ChangedByUserId = request.ChangedByUserId,
            Action = "PriorityChanged",
            OldValue = oldPriority.ToString(),
            NewValue = request.Priority.ToString()
        });

        ticket.History.Add(new TicketHistory
        {
            ChangedByUserId = request.ChangedByUserId,
            Action = "SlaPolicyChanged",
            NewValue = policy?.Name ?? "No active SLA policy"
        });

        await _ticketRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TicketHistoryResponse>> GetHistoryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var ticket =
            await GetRequiredTicketAsync(id, cancellationToken);

        var history =
            await _ticketRepository.GetHistoryAsync(
                ticket.Id, cancellationToken);

        return history.Select(x => new TicketHistoryResponse
        {
            Id = x.Id,
            Action = x.Action,
            OldValue = x.OldValue,
            NewValue = x.NewValue,
            ChangedByUserId = x.ChangedByUserId,
            CreatedAt = x.CreatedAt
        }).ToList();
    }

    private async Task NotifyUsersAsync(
        IEnumerable<Guid> userIds,
        Guid actorUserId,
        string title,
        string message,
        string type)
    {
        var recipients = userIds
            .Where(userId =>
                userId != Guid.Empty &&
                userId != actorUserId)
            .Distinct();

        foreach (var userId in recipients)
        {
            await _notificationService.CreateAsync(
                userId,
                title,
                message,
                type);
        }
    }

    private async Task<Ticket> GetRequiredTicketAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _ticketRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new ArgumentException("Ticket not found.");
    }

    private async Task ValidateChangedByUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        if (userId == Guid.Empty ||
            !await _ticketRepository.UserExistsAsync(
                userId, cancellationToken))
        {
            throw new ArgumentException("ChangedByUserId is invalid.");
        }
    }

    private static bool IsValidStatusTransition(
        TicketStatus current,
        TicketStatus next)
    {
        return current switch
        {
            TicketStatus.Open =>
                next is TicketStatus.Assigned
                    or TicketStatus.InProgress
                    or TicketStatus.OnHold,

            TicketStatus.Assigned =>
                next is TicketStatus.InProgress
                    or TicketStatus.OnHold,

            TicketStatus.InProgress =>
                next is TicketStatus.OnHold
                    or TicketStatus.Resolved,

            TicketStatus.OnHold =>
                next is TicketStatus.Assigned
                    or TicketStatus.InProgress,

            TicketStatus.Resolved =>
                next is TicketStatus.Closed
                    or TicketStatus.Reopened,

            TicketStatus.Closed =>
                next is TicketStatus.Reopened,

            TicketStatus.Reopened =>
                next is TicketStatus.Assigned
                    or TicketStatus.InProgress
                    or TicketStatus.OnHold,

            _ => false
        };
    }

    private static TicketResponse MapToResponse(Ticket ticket)
    {
        var now = DateTime.UtcNow;

        double? responseRemaining = ticket.ResponseDeadline.HasValue
            ? (ticket.ResponseDeadline.Value - now).TotalMinutes
            : null;

        double? resolutionRemaining = ticket.ResolutionDeadline.HasValue
            ? (ticket.ResolutionDeadline.Value - now).TotalMinutes
            : null;

        return new TicketResponse
        {
            Id = ticket.Id,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            Priority = ticket.Priority,
            CreatedByUserId = ticket.CreatedByUserId,
            AssignedToUserId = ticket.AssignedToUserId,
            DepartmentId = ticket.DepartmentId,
            TeamId = ticket.TeamId,
            CategoryId = ticket.CategoryId,
            CategoryName = ticket.Category?.Name,
            CreatedAt = ticket.CreatedAt,

            SlaPolicyId = ticket.SlaPolicyId,
            SlaResponseTimeMinutes = ticket.SlaResponseTimeMinutes,
            SlaResolutionTimeMinutes = ticket.SlaResolutionTimeMinutes,

            ResponseDeadline = ticket.ResponseDeadline,
            ResolutionDeadline = ticket.ResolutionDeadline,
            FirstResponseAt = ticket.FirstResponseAt,
            ResolvedAt = ticket.ResolvedAt,

            IsResponseBreached =
                ticket.ResponseDeadline.HasValue &&
                (ticket.FirstResponseAt.HasValue
                    ? ticket.FirstResponseAt.Value > ticket.ResponseDeadline.Value
                    : now > ticket.ResponseDeadline.Value),

            IsResolutionBreached =
                ticket.ResolutionDeadline.HasValue &&
                (ticket.ResolvedAt.HasValue
                    ? ticket.ResolvedAt.Value > ticket.ResolutionDeadline.Value
                    : now > ticket.ResolutionDeadline.Value),

            ResponseMinutesRemaining =
                ticket.FirstResponseAt == null
                    ? responseRemaining
                    : null,

            ResolutionMinutesRemaining =
                ticket.ResolvedAt == null
                    ? resolutionRemaining
                    : null
        };
    }
}
