using System.ComponentModel.DataAnnotations;

namespace ATTESTRH.Core.DTOs;

public class AttestationTemplateDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class GenerateAttestationRequestDto
{
    [Required(ErrorMessage = "Le code de l'attestation est requis")]
    public string AttestationCode { get; set; } = string.Empty;

    public string? MatriculeTarget { get; set; } // Pour les administrateurs
}

public class AttestationHistoryDto
{
    public int Id { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string NomCollaborateur { get; set; } = string.Empty;
    public string PrenomCollaborateur { get; set; } = string.Empty;
    public string AttestationNom { get; set; } = string.Empty;
    public string AttestationCode { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public string? GeneratedBy { get; set; } // Matricule de l'admin si applicable
    public string IpAddress { get; set; } = string.Empty;
}

public class AttestationSearchRequestDto
{
    public string? Matricule { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? AttestationCode { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class PagedResultDto<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
