using ATTESTRH.Core.DTOs;
using ATTESTRH.Core.Entities;
using ATTESTRH.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ATTESTRH.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;

    public AuthService(IUnitOfWork unitOfWork, IJwtService jwtService)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        // Récupérer l'utilisateur par matricule avec ses rôles
        var users = await _unitOfWork.Users.FindAsync(u => u.Matricule == request.Matricule && u.IsActive);
        var user = users.FirstOrDefault();

        if (user == null)
        {
            throw new UnauthorizedAccessException("Matricule invalide ou utilisateur inactif");
        }

        // Récupérer les rôles de l'utilisateur
        var userRoles = await _unitOfWork.UserRoles.FindAsync(ur => ur.UserId == user.Id);
        var roleIds = userRoles.Select(ur => ur.RoleId).ToList();

        var roles = new List<string>();
        var eds = new List<string>();

        if (roleIds.Any())
        {
            var userRoleEntities = await _unitOfWork.Roles.FindAsync(r => roleIds.Contains(r.Id));
            roles = userRoleEntities.Select(r => r.Name).ToList();

            // Récupérer tous les EDS associés
            foreach (var userRole in userRoles)
            {
                if (!string.IsNullOrEmpty(userRole.EDS))
                {
                    eds.Add(userRole.EDS);
                }
            }
        }
        else
        {
            // Rôle par défaut : Collaborateur
            roles.Add("Collaborateur");
        }

        // Générer le token JWT
        var token = _jwtService.GenerateToken(user, roles, eds);

        return new LoginResponseDto
        {
            Token = token,
            Matricule = user.Matricule,
            Nom = user.Nom,
            Prenom = user.Prenom,
            Roles = roles,
            EDS = eds,
            ExpiresAt = DateTime.UtcNow.AddHours(8)
        };
    }

    public async Task<TokenValidationResultDto> ValidateTokenAsync(string token)
    {
        var isValid = _jwtService.ValidateToken(token);

        if (!isValid)
        {
            return new TokenValidationResultDto { IsValid = false };
        }

        var matricule = _jwtService.GetMatriculeFromToken(token);
        var roles = _jwtService.GetRolesFromToken(token);

        return new TokenValidationResultDto
        {
            IsValid = true,
            Matricule = matricule ?? string.Empty,
            Roles = roles
        };
    }

    public async Task LogAccessAsync(int userId, string ipAddress, string userAgent, string action)
    {
        var accessLog = new AccessLog
        {
            UserId = userId,
            AccessDate = DateTime.UtcNow,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Action = action
        };

        await _unitOfWork.AccessLogs.AddAsync(accessLog);
        await _unitOfWork.SaveChangesAsync();
    }
}
