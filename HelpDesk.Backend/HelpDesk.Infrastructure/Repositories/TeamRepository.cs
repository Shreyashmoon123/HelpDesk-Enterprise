using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class TeamRepository : ITeamRepository
{
    private readonly ApplicationDbContext _context;

    public TeamRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Team?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Teams
            .Include(x => x.Department)
            .Include(x => x.TeamMembers)
                .ThenInclude(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Team>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Teams
            .AsNoTracking()
            .Include(x => x.Department)
            .Include(x => x.TeamMembers)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> DepartmentExistsAsync(
        Guid departmentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .AnyAsync(x => x.Id == departmentId, cancellationToken);
    }

    public async Task<bool> UserExistsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AnyAsync(x => x.Id == userId, cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        string name,
        Guid departmentId,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Teams.AnyAsync(
            x => x.DepartmentId == departmentId
                 && x.Name.ToLower() == name.ToLower()
                 && (!excludeId.HasValue || x.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task<bool> IsMemberAsync(
        Guid teamId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TeamMembers.AnyAsync(
            x => x.TeamId == teamId && x.UserId == userId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<TeamMember>> GetMembersAsync(
        Guid teamId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TeamMembers
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.TeamId == teamId)
            .OrderByDescending(x => x.IsTeamLead)
            .ThenBy(x => x.User.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Team team,
        CancellationToken cancellationToken = default)
    {
        await _context.Teams.AddAsync(team, cancellationToken);
    }

    public async Task AddMemberAsync(
        TeamMember member,
        CancellationToken cancellationToken = default)
    {
        await _context.TeamMembers.AddAsync(member, cancellationToken);
    }

    public async Task ClearTeamLeadAsync(
        Guid teamId,
        CancellationToken cancellationToken = default)
    {
        var existingLeads = await _context.TeamMembers
            .Where(x => x.TeamId == teamId && x.IsTeamLead)
            .ToListAsync(cancellationToken);

        foreach (var member in existingLeads)
        {
            member.IsTeamLead = false;
        }
    }

    public async Task<TeamMember?> GetMemberAsync(
        Guid teamId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TeamMembers.FirstOrDefaultAsync(
            x => x.TeamId == teamId && x.UserId == userId,
            cancellationToken);
    }

    public void Update(Team team)
    {
        _context.Teams.Update(team);
    }

    public void RemoveMember(TeamMember member)
    {
        _context.TeamMembers.Remove(member);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}