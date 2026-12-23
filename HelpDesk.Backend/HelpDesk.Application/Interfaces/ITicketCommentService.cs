using HelpDesk.Application.DTOs.TicketComments;
using HelpDesk.Application.DTOs.Tickets;

namespace HelpDesk.Application.Interfaces;

public interface ITicketCommentService
{
    Task<TicketCommentResponse> AddAsync(
        Guid ticketId,
        Guid userId,
        AddTicketCommentRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketCommentResponse>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);
}