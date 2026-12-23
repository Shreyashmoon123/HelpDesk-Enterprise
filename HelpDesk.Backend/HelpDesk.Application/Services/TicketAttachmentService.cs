using HelpDesk.Application.DTOs.TicketAttachments;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class TicketAttachmentService : ITicketAttachmentService
{
    private readonly ITicketAttachmentRepository _repository;
    private readonly IFileStorage _fileStorage;

    private const long MaxFileSize = 10 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    [
        ".pdf", ".png", ".jpg", ".jpeg", ".doc", ".docx", ".txt", ".xlsx"
    ];

    public TicketAttachmentService(
        ITicketAttachmentRepository repository,
        IFileStorage fileStorage)
    {
        _repository = repository;
        _fileStorage = fileStorage;
    }

    public async Task<TicketAttachmentResponse> UploadAsync(
        Guid ticketId,
        Guid userId,
        Stream fileStream,
        string fileName,
        string contentType,
        long fileSize,
        CancellationToken cancellationToken = default)
    {
        if (ticketId == Guid.Empty || userId == Guid.Empty)
            throw new ArgumentException("Invalid ticket or user ID.");

        if (fileStream == null || !fileStream.CanRead || fileSize <= 0)
            throw new ArgumentException("A valid file is required.");

        if (fileSize > MaxFileSize)
            throw new ArgumentException("Maximum file size is 10 MB.");

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.");

        var safeFileName = Path.GetFileName(fileName);
        var extension = Path.GetExtension(safeFileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException("This file type is not allowed.");

        if (!await _repository.TicketExistsAsync(ticketId, cancellationToken))
            throw new KeyNotFoundException("Ticket not found.");

        if (!await _repository.UserExistsAsync(userId, cancellationToken))
            throw new ArgumentException("User not found.");

        var storedPath = await _fileStorage.SaveAsync(
            fileStream,
            safeFileName,
            cancellationToken);

        var attachment = new TicketAttachment
        {
            TicketId = ticketId,
            UploadedByUserId = userId,
            FileName = safeFileName,
            FilePath = storedPath,
            ContentType = contentType,
            FileSizeBytes = fileSize
        };

        await _repository.AddAsync(attachment, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(attachment);
    }

    public async Task<IReadOnlyList<TicketAttachmentResponse>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        if (ticketId == Guid.Empty)
            throw new ArgumentException("Invalid ticket ID.");

        if (!await _repository.TicketExistsAsync(ticketId, cancellationToken))
            throw new KeyNotFoundException("Ticket not found.");

        var attachments = await _repository.GetByTicketIdAsync(
            ticketId,
            cancellationToken);

        return attachments.Select(MapToResponse).ToList();
    }

    private static TicketAttachmentResponse MapToResponse(
        TicketAttachment attachment)
    {
        return new TicketAttachmentResponse
        {
            Id = attachment.Id,
            TicketId = attachment.TicketId,
            UploadedByUserId = attachment.UploadedByUserId,
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            FileSizeBytes = attachment.FileSizeBytes,
            CreatedAt = attachment.CreatedAt
        };
    }
}