using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Safarni.API.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    protected int? UserIdOrNull => User.Identity?.IsAuthenticated == true ? UserId : null;
}
