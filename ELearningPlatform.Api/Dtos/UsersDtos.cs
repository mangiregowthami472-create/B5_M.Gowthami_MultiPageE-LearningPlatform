using System.ComponentModel.DataAnnotations;

namespace ELearningPlatform.Dtos;

public sealed record UserDto(int UserId, string FullName, string Email, DateTime CreatedAt);

public sealed class UserRegisterRequestDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(320)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public sealed class UserUpdateRequestDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(320)]
    public string Email { get; set; } = string.Empty;
}
