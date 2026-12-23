using HelpDesk.Application.DTOs.TicketCategories;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class TicketCategoryService : ITicketCategoryService
{
    private readonly ITicketCategoryRepository _repository;

    public TicketCategoryService(ITicketCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<TicketCategoryResponse> CreateAsync(
        CreateTicketCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.");

        if (name.Length > 150)
            throw new ArgumentException("Category name cannot exceed 150 characters.");

        if (request.Description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (await _repository.ExistsByNameAsync(name, cancellationToken: cancellationToken))
            throw new ArgumentException("Category already exists.");

        var category = new TicketCategory
        {
            Name = name,
            Description = request.Description?.Trim()
        };

        await _repository.AddAsync(category, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(category);
    }

    public async Task<IReadOnlyList<TicketCategoryResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var categories = await _repository.GetAllAsync(cancellationToken);

        return categories.Select(MapToResponse).ToList();
    }

    public async Task<TicketCategoryResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid category ID.");

        var category = await _repository.GetByIdAsync(id, cancellationToken);

        return category == null ? null : MapToResponse(category);
    }

    public async Task<TicketCategoryResponse> UpdateAsync(
        Guid id,
        UpdateTicketCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid category ID.");

        var category = await _repository.GetByIdAsync(id, cancellationToken);

        if (category == null)
            throw new KeyNotFoundException("Category not found.");

        var name = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.");

        if (name.Length > 150)
            throw new ArgumentException("Category name cannot exceed 150 characters.");

        if (request.Description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (await _repository.ExistsByNameAsync(name, id, cancellationToken))
            throw new ArgumentException("Another category already uses this name.");

        category.Name = name;
        category.Description = request.Description?.Trim();
        category.IsActive = request.IsActive;
        category.UpdatedAt = DateTime.UtcNow;

        _repository.Update(category);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(category);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid category ID.");

        var category = await _repository.GetByIdAsync(id, cancellationToken);

        if (category == null)
            throw new KeyNotFoundException("Category not found.");

        _repository.Delete(category);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private static TicketCategoryResponse MapToResponse(TicketCategory category)
    {
        return new TicketCategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt
        };
    }
}