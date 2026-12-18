using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs;

public class AuthRequestDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
