namespace ATTESTRH.Core.Entities;

public class User
{
    public int Id { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Civilite { get; set; } = string.Empty;
    public DateTime DateNaissance { get; set; }
    public string LieuNaissance { get; set; } = string.Empty;
    public string DepartementNaissance { get; set; } = string.Empty;
    public string PaysNaissance { get; set; } = string.Empty;
    public string Poste { get; set; } = string.Empty;
    public string UO { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public string LieuTravail { get; set; } = string.Empty;
    public DateTime DateAffiliationMutuelle { get; set; }
    public string AdressePostale { get; set; } = string.Empty;
    public int AncienneteCR { get; set; }
    public int AncienneteGroupe { get; set; }
    public decimal TempsTravail { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<AttestationHistory> AttestationHistories { get; set; } = new List<AttestationHistory>();
    public ICollection<ContractHistory> ContractHistories { get; set; } = new List<ContractHistory>();
    public ICollection<Formation> Formations { get; set; } = new List<Formation>();
}
