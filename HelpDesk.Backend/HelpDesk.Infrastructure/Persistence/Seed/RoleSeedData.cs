
using HelpDesk.Domain.Entities;

namespace HelpDesk.Infrastructure.Persistence.Seed;

public static class RoleSeedData
{
    public static readonly Guid AdminId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid ManagerId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    public static readonly Guid AgentId = Guid.Parse("10000000-0000-0000-0000-000000000003");
    public static readonly Guid EmployeeId = Guid.Parse("10000000-0000-0000-0000-000000000004");

    public static readonly Guid TicketsCreate = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public static readonly Guid TicketsView = Guid.Parse("20000000-0000-0000-0000-000000000002");
    public static readonly Guid TicketsAssign = Guid.Parse("20000000-0000-0000-0000-000000000003");
    public static readonly Guid TicketsUpdateStatus = Guid.Parse("20000000-0000-0000-0000-000000000004");
    public static readonly Guid TicketsDelete = Guid.Parse("20000000-0000-0000-0000-000000000005");
    public static readonly Guid CommentsCreate = Guid.Parse("20000000-0000-0000-0000-000000000006");
    public static readonly Guid CommentsView = Guid.Parse("20000000-0000-0000-0000-000000000007");
    public static readonly Guid UsersCreate = Guid.Parse("20000000-0000-0000-0000-000000000008");
    public static readonly Guid UsersView = Guid.Parse("20000000-0000-0000-0000-000000000009");
    public static readonly Guid TeamsManage = Guid.Parse("20000000-0000-0000-0000-000000000010");
    public static readonly Guid SlaManage = Guid.Parse("20000000-0000-0000-0000-000000000011");
    public static readonly Guid ReportsView = Guid.Parse("20000000-0000-0000-0000-000000000012");
    public static readonly Guid RolesManage = Guid.Parse("20000000-0000-0000-0000-000000000013");
    public static readonly Guid CategoriesManage = Guid.Parse("20000000-0000-0000-0000-000000000014");

    public static readonly Guid KnowledgeBaseView = Guid.Parse("20000000-0000-0000-0000-000000000015");
    public static readonly Guid KnowledgeBaseCreate = Guid.Parse("20000000-0000-0000-0000-000000000016");
    public static readonly Guid KnowledgeBaseEdit = Guid.Parse("20000000-0000-0000-0000-000000000017");
    public static readonly Guid KnowledgeBasePublish = Guid.Parse("20000000-0000-0000-0000-000000000018");
    public static readonly Guid KnowledgeBaseDelete = Guid.Parse("20000000-0000-0000-0000-000000000019");

    public static readonly Role[] Roles =
    {
        new() { Id = AdminId, Name = "Admin", Description = "Full system access", IsSystemRole = true, IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
        new() { Id = ManagerId, Name = "Support Manager", Description = "Manages support operations", IsSystemRole = true, IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
        new() { Id = AgentId, Name = "Support Agent", Description = "Handles assigned support tickets", IsSystemRole = true, IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
        new() { Id = EmployeeId, Name = "Employee", Description = "Creates and tracks support tickets", IsSystemRole = true, IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
    };

    public static readonly Permission[] Permissions =
    {
        new() { Id = TicketsCreate, Name = "Tickets.Create", Module = "Tickets", Description = "Create support tickets" },
        new() { Id = TicketsView, Name = "Tickets.View", Module = "Tickets", Description = "View support tickets" },
        new() { Id = TicketsAssign, Name = "Tickets.Assign", Module = "Tickets", Description = "Assign tickets to agents" },
        new() { Id = TicketsUpdateStatus, Name = "Tickets.UpdateStatus", Module = "Tickets", Description = "Update ticket status" },
        new() { Id = TicketsDelete, Name = "Tickets.Delete", Module = "Tickets", Description = "Delete tickets" },
        new() { Id = CommentsCreate, Name = "Comments.Create", Module = "Comments", Description = "Add ticket comments" },
        new() { Id = CommentsView, Name = "Comments.View", Module = "Comments", Description = "View ticket comments" },
        new() { Id = UsersCreate, Name = "Users.Create", Module = "Users", Description = "Create users" },
        new() { Id = UsersView, Name = "Users.View", Module = "Users", Description = "View users" },
        new() { Id = TeamsManage, Name = "Teams.Manage", Module = "Teams", Description = "Manage teams and memberships" },
        new() { Id = SlaManage, Name = "SlaPolicies.Manage", Module = "SLA", Description = "Manage SLA policies" },
        new() { Id = ReportsView, Name = "Reports.View", Module = "Reports", Description = "View reports" },
        new() { Id = RolesManage, Name = "Roles.Manage", Module = "Roles", Description = "Manage roles and permissions" },
        new() { Id = CategoriesManage, Name = "Categories.Manage", Module = "Categories", Description = "Manage ticket categories" },

        new() { Id = KnowledgeBaseView, Name = "KnowledgeBase.View", Module = "KnowledgeBase", Description = "View published knowledge articles" },
        new() { Id = KnowledgeBaseCreate, Name = "KnowledgeBase.Create", Module = "KnowledgeBase", Description = "Create knowledge articles" },
        new() { Id = KnowledgeBaseEdit, Name = "KnowledgeBase.Edit", Module = "KnowledgeBase", Description = "Edit own knowledge articles" },
        new() { Id = KnowledgeBasePublish, Name = "KnowledgeBase.Publish", Module = "KnowledgeBase", Description = "Publish own knowledge articles" },
        new() { Id = KnowledgeBaseDelete, Name = "KnowledgeBase.Delete", Module = "KnowledgeBase", Description = "Delete own knowledge articles" }
    };

    public static readonly RolePermission[] RolePermissions =
    {
        new() { RoleId = AdminId, PermissionId = TicketsCreate },
        new() { RoleId = AdminId, PermissionId = TicketsView },
        new() { RoleId = AdminId, PermissionId = TicketsAssign },
        new() { RoleId = AdminId, PermissionId = TicketsUpdateStatus },
        new() { RoleId = AdminId, PermissionId = TicketsDelete },
        new() { RoleId = AdminId, PermissionId = CommentsCreate },
        new() { RoleId = AdminId, PermissionId = CommentsView },
        new() { RoleId = AdminId, PermissionId = UsersCreate },
        new() { RoleId = AdminId, PermissionId = UsersView },
        new() { RoleId = AdminId, PermissionId = TeamsManage },
        new() { RoleId = AdminId, PermissionId = SlaManage },
        new() { RoleId = AdminId, PermissionId = ReportsView },
        new() { RoleId = AdminId, PermissionId = RolesManage },
        new() { RoleId = AdminId, PermissionId = CategoriesManage },

        new() { RoleId = ManagerId, PermissionId = TicketsCreate },
        new() { RoleId = ManagerId, PermissionId = TicketsView },
        new() { RoleId = ManagerId, PermissionId = TicketsAssign },
        new() { RoleId = ManagerId, PermissionId = TicketsUpdateStatus },
        new() { RoleId = ManagerId, PermissionId = CommentsCreate },
        new() { RoleId = ManagerId, PermissionId = CommentsView },
        new() { RoleId = ManagerId, PermissionId = UsersView },
        new() { RoleId = ManagerId, PermissionId = TeamsManage },
        new() { RoleId = ManagerId, PermissionId = ReportsView },

        new() { RoleId = AgentId, PermissionId = TicketsView },
        new() { RoleId = AgentId, PermissionId = TicketsUpdateStatus },
        new() { RoleId = AgentId, PermissionId = CommentsCreate },
        new() { RoleId = AgentId, PermissionId = CommentsView },

        new() { RoleId = EmployeeId, PermissionId = TicketsCreate },
        new() { RoleId = EmployeeId, PermissionId = TicketsView },
        new() { RoleId = EmployeeId, PermissionId = CommentsCreate },
        new() { RoleId = EmployeeId, PermissionId = CommentsView },

        new() { RoleId = AdminId, PermissionId = KnowledgeBaseView },
        new() { RoleId = AdminId, PermissionId = KnowledgeBaseCreate },
        new() { RoleId = AdminId, PermissionId = KnowledgeBaseEdit },
        new() { RoleId = AdminId, PermissionId = KnowledgeBasePublish },
        new() { RoleId = AdminId, PermissionId = KnowledgeBaseDelete },

        new() { RoleId = ManagerId, PermissionId = KnowledgeBaseView },
        new() { RoleId = ManagerId, PermissionId = KnowledgeBaseCreate },
        new() { RoleId = ManagerId, PermissionId = KnowledgeBaseEdit },
        new() { RoleId = ManagerId, PermissionId = KnowledgeBasePublish },
        new() { RoleId = ManagerId, PermissionId = KnowledgeBaseDelete },

        new() { RoleId = AgentId, PermissionId = KnowledgeBaseView },
        new() { RoleId = AgentId, PermissionId = KnowledgeBaseCreate },
        new() { RoleId = AgentId, PermissionId = KnowledgeBaseEdit },
        new() { RoleId = AgentId, PermissionId = KnowledgeBasePublish },
        new() { RoleId = AgentId, PermissionId = KnowledgeBaseDelete },

        new() { RoleId = EmployeeId, PermissionId = KnowledgeBaseView }
    };
}
