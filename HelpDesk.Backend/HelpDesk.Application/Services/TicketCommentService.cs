
using HelpDesk.Application.DTOs.TicketComments;
using HelpDesk.Application.DTOs.Tickets;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class TicketCommentService : ITicketCommentService
{
    private readonly ITicketCommentRepository _repository;
    private readonly ITicketRepository _ticketRepository;
    private readonly INotificationService _notificationService;

    public TicketCommentService(
        ITicketCommentRepository repository,
        ITicketRepository ticketRepository,
        INotificationService notificationService)
    {
        _repository = repository;
        _ticketRepository = ticketRepository;
        _notificationService = notificationService;
    }

    public async Task<TicketCommentResponse> AddAsync(
        Guid ticketId,
        Guid userId,
        AddTicketCommentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (ticketId == Guid.Empty)
            throw new ArgumentException("Invalid ticket ID.");

        if (userId == Guid.Empty)
            throw new ArgumentException("Invalid user ID.");

        if (string.IsNullOrWhiteSpace(request.Content))
            throw new ArgumentException("Comment content is required.");

        if (request.Content.Length > 4000)
            throw new ArgumentException("Comment cannot exceed 4000 characters.");

        var ticket = await _ticketRepository.GetByIdAsync(
            ticketId,
            cancellationToken);

        if (ticket is null)
            throw new KeyNotFoundException("Ticket not found.");

        if (!await _repository.UserExistsAsync(userId, cancellationToken))
            throw new ArgumentException("User not found.");

        var comment = new TicketComment
        {
            TicketId = ticketId,
            UserId = userId,
            Content = request.Content.Trim(),
            IsInternal = request.IsInternal
        };

        await _repository.AddAsync(comment, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        var recipients = new List<Guid>();

        if (request.IsInternal)
        {
            if (ticket.AssignedToUserId.HasValue)
                recipients.Add(ticket.AssignedToUserId.Value);
        }
        else
        {
            recipients.Add(ticket.CreatedByUserId);

            if (ticket.AssignedToUserId.HasValue)
                recipients.Add(ticket.AssignedToUserId.Value);
        }

        await NotifyUsersAsync(
            recipients,
            userId,
            request.IsInternal
                ? "New Internal Ticket Comment"
                : "New Ticket Comment",
            $"A new {(request.IsInternal ? "internal " : string.Empty)}comment was added to ticket {ticket.TicketNumber}.",
            request.IsInternal
                ? "InternalCommentAdded"
                : "TicketCommentAdded");

        return new TicketCommentResponse
        {
            Id = comment.Id,
            TicketId = comment.TicketId,
            UserId = comment.UserId,
            AuthorName = string.Empty,
            Content = comment.Content,
            IsInternal = comment.IsInternal,
            CreatedAt = comment.CreatedAt
        };
    }

    public async Task<IReadOnlyList<TicketCommentResponse>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        if (ticketId == Guid.Empty)
            throw new ArgumentException("Invalid ticket ID.");

        if (!await _repository.TicketExistsAsync(ticketId, cancellationToken))
            throw new KeyNotFoundException("Ticket not found.");

        var comments = await _repository.GetByTicketIdAsync(
            ticketId,
            cancellationToken);

        return comments.Select(comment => new TicketCommentResponse
        {
            Id = comment.Id,
            TicketId = comment.TicketId,
            UserId = comment.UserId,
            AuthorName = $"{comment.User.FirstName} {comment.User.LastName}",
            Content = comment.Content,
            IsInternal = comment.IsInternal,
            CreatedAt = comment.CreatedAt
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
}
