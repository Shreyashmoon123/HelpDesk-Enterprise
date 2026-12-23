using HelpDesk.Application.DTOs.Teams;

namespace HelpDesk.Application.Interfaces;

public interface ITeamService
{
    Task<TeamResponse> CreateAsync(CreateTeamRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TeamResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TeamResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TeamResponse> UpdateAsync(Guid id, UpdateTeamRequest request, CancellationToken cancellationToken = default);
    Task<TeamMemberResponse> AddMemberAsync(Guid teamId, AddTeamMemberRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TeamMemberResponse>> GetMembersAsync(Guid teamId, CancellationToken cancellationToken = default);
    Task RemoveMemberAsync(Guid teamId, Guid userId, CancellationToken cancellationToken = default);
}