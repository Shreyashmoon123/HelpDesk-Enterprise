using HelpDesk.Application.DTOs.TicketAttachments;

namespace HelpDesk.Application.Interfaces;

public interface ITicketAttachmentService
{
    Task<TicketAttachmentResponse> UploadAsync(
        Guid ticketId,
        Guid userId,
        Stream fileStream,
        string fileName,
        string contentType,
        long fileSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketAttachmentResponse>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);
}