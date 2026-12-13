using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Safarni.Core.Common;
using Safarni.Core.Dtos;
using Safarni.Core.Entities;
using Safarni.Core.Interfaces;
using Safarni.Infrastructure.Data;

namespace Safarni.API.Controllers;

[Route("api/auth")]
public class AuthController : ApiControllerBase
{
    private readonly SafarniDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    public AuthController(SafarniDbContext db, IPasswordHasher hasher, ITokenService tokens) { _db = db; _hasher = hasher; _tokens = tokens; }

    [HttpPost("register"), AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email)) throw new ApiException(409, "EMAIL_EXISTS");
        var user = new User { FullName = req.FullName.Trim(), Email = email, PasswordHash = _hasher.Hash(req.Password), CreatedAt = DateTime.UtcNow };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        var (token, exp) = _tokens.Create(user);
        return Ok(new AuthResponse(token, exp, user.ToDto()));
    }

    [HttpPost("login"), AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null || !_hasher.Verify(req.Password, user.PasswordHash)) throw new ApiException(401, "INVALID_CREDENTIALS");
        var (token, exp) = _tokens.Create(user);
        return Ok(new AuthResponse(token, exp, user.ToDto()));
    }

    [HttpGet("profile"), Authorize]
    public async Task<ActionResult<UserDto>> Profile()
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == UserId) ?? throw new ApiException(404, "USER_NOT_FOUND");
        return Ok(user.ToDto());
    }
}
