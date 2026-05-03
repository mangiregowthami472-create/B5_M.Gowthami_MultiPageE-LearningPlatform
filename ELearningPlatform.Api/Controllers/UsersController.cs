using AutoMapper;
using ELearningPlatform.Common;
using ELearningPlatform.Data;
using ELearningPlatform.Dtos;
using ELearningPlatform.Entities;
using ELearningPlatform.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELearningPlatform.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController(ElearningDbContext db, IMapper mapper) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Register([FromBody] UserRegisterRequestDto request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var emailTaken = await db.Users.AsNoTracking().AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
        if (emailTaken)
        {
            return BadRequest(new ApiError("Email is already registered."));
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = PasswordHasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        var dto = mapper.Map<UserDto>(user);
        return CreatedAtAction(nameof(GetById), new { id = user.UserId }, new ApiResponse<UserDto>(dto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == id, cancellationToken);
        if (user is null)
        {
            return NotFound(new ApiError("User not found."));
        }

        return Ok(new ApiResponse<UserDto>(mapper.Map<UserDto>(user)));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Update([FromRoute] int id, [FromBody] UserUpdateRequestDto request, CancellationToken cancellationToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.UserId == id, cancellationToken);
        if (user is null)
        {
            return NotFound(new ApiError("User not found."));
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var emailTaken = await db.Users.AsNoTracking().AnyAsync(u => u.Email == normalizedEmail && u.UserId != id, cancellationToken);
        if (emailTaken)
        {
            return BadRequest(new ApiError("Email is already registered."));
        }

        user.FullName = request.FullName.Trim();
        user.Email = normalizedEmail;

        await db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<UserDto>(mapper.Map<UserDto>(user)));
    }
}
