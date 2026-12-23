using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface ITeamRepository
{
    Task<Team?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Team>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> DepartmentExistsAsync(Guid departmentId, CancellationToken cancellationToken = default);
    Task<bool> UserExistsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, Guid departmentId, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> IsMemberAsync(Guid teamId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TeamMember>> GetMembersAsync(Guid teamId, CancellationToken cancellationToken = default);
    Task AddAsync(Team team, CancellationToken cancellationToken = default);
    Task AddMemberAsync(TeamMember member, CancellationToken cancellationToken = default);
    Task ClearTeamLeadAsync(Guid teamId, CancellationToken cancellationToken = default);
    Task<TeamMember?> GetMemberAsync(Guid teamId, Guid userId, CancellationToken cancellationToken = default);
    void Update(Team team);
    void RemoveMember(TeamMember member);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}