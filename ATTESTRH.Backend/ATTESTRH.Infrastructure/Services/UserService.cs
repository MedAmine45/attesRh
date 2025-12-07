using ATTESTRH.Core.DTOs;
using ATTESTRH.Core.Interfaces;

namespace ATTESTRH.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto?> GetUserByMatriculeAsync(string matricule)
    {
        var users = await _unitOfWork.Users.FindAsync(u => u.Matricule == matricule && u.IsActive);
        var user = users.FirstOrDefault();

        if (user == null) return null;

        var roles = await GetUserRolesAsync(matricule);

        return new UserDto
        {
            Id = user.Id,
            Matricule = user.Matricule,
            Nom = user.Nom,
            Prenom = user.Prenom,
            Civilite = user.Civilite,
            DateNaissance = user.DateNaissance,
            LieuNaissance = user.LieuNaissance,
            Poste = user.Poste,
            UO = user.UO,
            Direction = user.Direction,
            LieuTravail = user.LieuTravail,
            DateAffiliationMutuelle = user.DateAffiliationMutuelle,
            AdressePostale = user.AdressePostale,
            AncienneteCR = user.AncienneteCR,
            AncienneteGroupe = user.AncienneteGroupe,
            TempsTravail = user.TempsTravail,
            IsActive = user.IsActive,
            Roles = roles
        };
    }

    public async Task<UserProfileDto?> GetUserProfileAsync(string matricule)
    {
        var users = await _unitOfWork.Users.FindAsync(u => u.Matricule == matricule && u.IsActive);
        var user = users.FirstOrDefault();

        if (user == null) return null;

        var contractHistories = await _unitOfWork.ContractHistories.FindAsync(ch => ch.UserId == user.Id);
        var formations = await _unitOfWork.Formations.FindAsync(f => f.UserId == user.Id);

        return new UserProfileDto
        {
            Matricule = user.Matricule,
            Nom = user.Nom,
            Prenom = user.Prenom,
            Poste = user.Poste,
            LieuTravail = user.LieuTravail,
            ContractHistory = contractHistories.Select(ch => new ContractHistoryDto
            {
                TypeContrat = ch.TypeContrat,
                DateDebut = ch.DateDebut,
                DateFin = ch.DateFin,
                Poste = ch.Poste,
                UO = ch.UO,
                Direction = ch.Direction
            }).OrderByDescending(ch => ch.DateDebut).ToList(),
            Formations = formations.Select(f => new FormationDto
            {
                Nom = f.Nom,
                Diplome = f.Diplome,
                DateObtention = f.DateObtention,
                LieuObtention = f.LieuObtention
            }).OrderByDescending(f => f.DateObtention).ToList()
        };
    }

    public async Task<bool> IsAdministratorAsync(string matricule)
    {
        var roles = await GetUserRolesAsync(matricule);
        return roles.Contains("Administrateur");
    }

    public async Task<List<string>> GetUserRolesAsync(string matricule)
    {
        var users = await _unitOfWork.Users.FindAsync(u => u.Matricule == matricule);
        var user = users.FirstOrDefault();

        if (user == null) return new List<string>();

        var userRoles = await _unitOfWork.UserRoles.FindAsync(ur => ur.UserId == user.Id);
        var roleIds = userRoles.Select(ur => ur.RoleId).ToList();

        if (!roleIds.Any()) return new List<string> { "Collaborateur" };

        var roles = await _unitOfWork.Roles.FindAsync(r => roleIds.Contains(r.Id));
        return roles.Select(r => r.Name).ToList();
    }
}
