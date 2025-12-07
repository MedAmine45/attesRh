namespace ATTESTRH.Core.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Civilite { get; set; } = string.Empty;
    public DateTime DateNaissance { get; set; }
    public string LieuNaissance { get; set; } = string.Empty;
    public string Poste { get; set; } = string.Empty;
    public string UO { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public string LieuTravail { get; set; } = string.Empty;
    public DateTime DateAffiliationMutuelle { get; set; }
    public string AdressePostale { get; set; } = string.Empty;
    public int AncienneteCR { get; set; }
    public int AncienneteGroupe { get; set; }
    public decimal TempsTravail { get; set; }
    public bool IsActive { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class UserProfileDto
{
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string NomComplet => $"{Prenom} {Nom}";
    public string Poste { get; set; } = string.Empty;
    public string LieuTravail { get; set; } = string.Empty;
    public List<ContractHistoryDto> ContractHistory { get; set; } = new();
    public List<FormationDto> Formations { get; set; } = new();
}

public class ContractHistoryDto
{
    public string TypeContrat { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string Poste { get; set; } = string.Empty;
    public string UO { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
}

public class FormationDto
{
    public string Nom { get; set; } = string.Empty;
    public string Diplome { get; set; } = string.Empty;
    public DateTime DateObtention { get; set; }
    public string LieuObtention { get; set; } = string.Empty;
}
