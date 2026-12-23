
using Microsoft.AspNetCore.Authorization;

namespace HelpDesk.API.Authorization;

public class PermissionAuthorizeAttribute : AuthorizeAttribute
{
    public PermissionAuthorizeAttribute(string permission)
    {
        Policy = $"Permission:{permission}";
    }
}
