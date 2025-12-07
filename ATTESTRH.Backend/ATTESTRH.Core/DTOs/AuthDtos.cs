using System.ComponentModel.DataAnnotations;

namespace ATTESTRH.Core.DTOs;

public class LoginRequestDto
{
    [Required(ErrorMessage = "Le matricule est requis")]
    public string Matricule { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public List<string> EDS { get; set; } = new();
    public DateTime ExpiresAt { get; set; }
}

public class TokenValidationResultDto
{
    public bool IsValid { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
}
