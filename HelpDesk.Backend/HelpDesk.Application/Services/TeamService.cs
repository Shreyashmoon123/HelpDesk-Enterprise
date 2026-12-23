
using HelpDesk.Application.DTOs.Teams;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class TeamService : ITeamService
{
    private readonly ITeamRepository _repository;

    public TeamService(ITeamRepository repository)
    {
        _repository = repository;
    }

    public async Task<TeamResponse> CreateAsync(
        CreateTeamRequest request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Team name is required.");

        if (name.Length > 150)
            throw new ArgumentException("Team name cannot exceed 150 characters.");

        if (request.Description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (request.DepartmentId == Guid.Empty)
            throw new ArgumentException("Department is required.");

        if (!await _repository.DepartmentExistsAsync(request.DepartmentId, cancellationToken))
            throw new KeyNotFoundException("Department not found.");

        if (await _repository.ExistsByNameAsync(
            name, request.DepartmentId, cancellationToken: cancellationToken))
            throw new ArgumentException("Team already exists in this department.");

        var team = new Team
        {
            Name = name,
            Description = request.Description?.Trim(),
            DepartmentId = request.DepartmentId
        };

        await _repository.AddAsync(team, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        var savedTeam = await _repository.GetByIdAsync(team.Id, cancellationToken);

        return MapToResponse(savedTeam!);
    }

    public async Task<IReadOnlyList<TeamResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var teams = await _repository.GetAllAsync(cancellationToken);

        return teams.Select(MapToResponse).ToList();
    }

    public async Task<TeamResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid team ID.");

        var team = await _repository.GetByIdAsync(id, cancellationToken);

        return team == null ? null : MapToResponse(team);
    }

    public async Task<TeamResponse> UpdateAsync(
        Guid id,
        UpdateTeamRequest request,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid team ID.");

        var team = await _repository.GetByIdAsync(id, cancellationToken);

        if (team == null)
            throw new KeyNotFoundException("Team not found.");

        var name = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Team name is required.");

        if (name.Length > 150)
            throw new ArgumentException("Team name cannot exceed 150 characters.");

        if (request.Description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (await _repository.ExistsByNameAsync(
            name, team.DepartmentId, id, cancellationToken))
            throw new ArgumentException(
                "Another team already uses this name in the department.");

        team.Name = name;
        team.Description = request.Description?.Trim();
        team.IsActive = request.IsActive;
        team.UpdatedAt = DateTime.UtcNow;

        _repository.Update(team);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(team);
    }

    public async Task<TeamMemberResponse> AddMemberAsync(
        Guid teamId,
        AddTeamMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        if (teamId == Guid.Empty || request.UserId == Guid.Empty)
            throw new ArgumentException("Invalid team or user ID.");

        var team = await _repository.GetByIdAsync(teamId, cancellationToken);

        if (team == null)
            throw new KeyNotFoundException("Team not found.");

        if (!team.IsActive)
            throw new ArgumentException(
                "Cannot add members to an inactive team.");

        if (!await _repository.UserExistsAsync(request.UserId, cancellationToken))
            throw new KeyNotFoundException("User not found.");

        if (await _repository.IsMemberAsync(
            teamId, request.UserId, cancellationToken))
            throw new ArgumentException(
                "User is already a member of this team.");

        if (request.IsTeamLead)
            await _repository.ClearTeamLeadAsync(teamId, cancellationToken);

        var member = new TeamMember
        {
            TeamId = teamId,
            UserId = request.UserId,
            IsTeamLead = request.IsTeamLead
        };

        await _repository.AddMemberAsync(member, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        var savedTeam = await _repository.GetByIdAsync(
            teamId, cancellationToken);

        var addedMember = savedTeam!.TeamMembers
            .First(x => x.UserId == request.UserId);

        return MapMemberToResponse(addedMember, addedMember.User);
    }

    public async Task<IReadOnlyList<TeamMemberResponse>> GetMembersAsync(
        Guid teamId,
        CancellationToken cancellationToken = default)
    {
        if (teamId == Guid.Empty)
            throw new ArgumentException("Invalid team ID.");

        if (await _repository.GetByIdAsync(
            teamId, cancellationToken) == null)
            throw new KeyNotFoundException("Team not found.");

        var members = await _repository.GetMembersAsync(
            teamId, cancellationToken);

        return members
            .Select(x => MapMemberToResponse(x, x.User))
            .ToList();
    }

    public async Task RemoveMemberAsync(
        Guid teamId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (teamId == Guid.Empty || userId == Guid.Empty)
            throw new ArgumentException("Invalid team or user ID.");

        var member = await _repository.GetMemberAsync(
            teamId, userId, cancellationToken);

        if (member == null)
            throw new KeyNotFoundException("Team member not found.");

        _repository.RemoveMember(member);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private static TeamResponse MapToResponse(Team team)
    {
        return new TeamResponse
        {
            Id = team.Id,
            Name = team.Name,
            Description = team.Description,
            IsActive = team.IsActive,
            DepartmentId = team.DepartmentId,
            DepartmentName = team.Department.Name,
            MemberCount = team.TeamMembers.Count,
            CreatedAt = team.CreatedAt
        };
    }

    private static TeamMemberResponse MapMemberToResponse(
        TeamMember member,
        User user)
    {
        return new TeamMemberResponse
        {
            Id = member.Id,
            TeamId = member.TeamId,
            UserId = member.UserId,
            FullName = $"{user.FirstName} {user.LastName}",
            Email = user.Email,
            IsTeamLead = member.IsTeamLead,
            JoinedAt = member.JoinedAt
        };
    }
}
