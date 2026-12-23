using HelpDesk.Application.DTOs.Tickets;

namespace HelpDesk.Application.Interfaces;

public interface ITicketService
{
    Task<TicketResponse> CreateAsync(
        CreateTicketRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<TicketResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task UpdateStatusAsync(
        Guid id,
        UpdateTicketStatusRequest request,
        CancellationToken cancellationToken = default);

    Task AssignAsync(
        Guid id,
        AssignTicketRequest request,
        CancellationToken cancellationToken = default);

    Task UpdatePriorityAsync(
        Guid id,
        UpdateTicketPriorityRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketHistoryResponse>> GetHistoryAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}