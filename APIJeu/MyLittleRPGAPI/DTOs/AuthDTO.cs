using System.ComponentModel.DataAnnotations;

namespace MyLittleRPG.DTOs;

public class RegisterDto
{
    [Required, EmailAddress, MaxLength(45)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(45)]
    public string Pseudo { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string MotDePasse { get; set; } = string.Empty;
}

public class LoginDto
{
    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string MotDePasse { get; set; } = string.Empty;
}