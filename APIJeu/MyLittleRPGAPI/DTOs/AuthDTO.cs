using System.ComponentModel.DataAnnotations;

namespace MyLittleRPG.DTOs;

public class RegisterDto
{
    [Required(ErrorMessage = "Le courriel est obligatoire.")]
    [EmailAddress(ErrorMessage = "Le courriel est invalide.")]
    [MaxLength(45, ErrorMessage = "Le courriel ne doit pas dépasser 45 caractères.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le pseudo est obligatoire.")]
    [MaxLength(45, ErrorMessage = "Le pseudo ne doit pas dépasser 45 caractères.")]
    public string Pseudo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [MinLength(8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
    public string MotDePasse { get; set; } = string.Empty;

}

public class LoginDto
{
    [Required(ErrorMessage = "Le courriel est obligatoire.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    public string MotDePasse { get; set; } = string.Empty;
}