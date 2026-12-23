using HelpDesk.Application.Interfaces;

namespace HelpDesk.Infrastructure.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _storagePath;

    public LocalFileStorage()
    {
        _storagePath = Path.Combine(
            AppContext.BaseDirectory,
            "Storage",
            "Attachments");

        Directory.CreateDirectory(_storagePath);
    }

    public async Task<string> SaveAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName);
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(_storagePath, storedFileName);

        await using var outputStream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None);

        await fileStream.CopyToAsync(outputStream, cancellationToken);

        return Path.Combine("Storage", "Attachments", storedFileName);
    }
}