using ATTESTRH.Core.DTOs;

namespace ATTESTRH.Core.Interfaces;

public interface IUserService
{
    Task<UserDto?> GetUserByMatriculeAsync(string matricule);
    Task<UserProfileDto?> GetUserProfileAsync(string matricule);
    Task<bool> IsAdministratorAsync(string matricule);
    Task<List<string>> GetUserRolesAsync(string matricule);
}
