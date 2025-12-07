using ATTESTRH.Core.DTOs;
using ATTESTRH.Core.Entities;
using ATTESTRH.Core.Interfaces;
using iText.Html2pdf;
using System.Text;

namespace ATTESTRH.Infrastructure.Services;

public class AttestationService : IAttestationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserService _userService;

    public AttestationService(IUnitOfWork unitOfWork, IUserService userService)
    {
        _unitOfWork = unitOfWork;
        _userService = userService;
    }

    public async Task<List<AttestationTemplateDto>> GetAvailableTemplatesAsync(string matricule)
    {
        var templates = await _unitOfWork.AttestationTemplates.FindAsync(t => t.IsActive);

        return templates.Select(t => new AttestationTemplateDto
        {
            Id = t.Id,
            Code = t.Code,
            Nom = t.Nom,
            Description = t.Description,
            IsActive = t.IsActive
        }).ToList();
    }

    public async Task<byte[]> GenerateAttestationAsync(GenerateAttestationRequestDto request, string matriculeRequester, string ipAddress, string userAgent)
    {
        // Déterminer le matricule cible
        var targetMatricule = request.MatriculeTarget ?? matriculeRequester;

        // Vérifier les permissions
        if (request.MatriculeTarget != null && request.MatriculeTarget != matriculeRequester)
        {
            var isAdmin = await _userService.IsAdministratorAsync(matriculeRequester);
            if (!isAdmin)
            {
                throw new UnauthorizedAccessException("Seuls les administrateurs peuvent générer des attestations pour d'autres collaborateurs");
            }
        }

        // Récupérer le template
        var templates = await _unitOfWork.AttestationTemplates.FindAsync(t => t.Code == request.AttestationCode && t.IsActive);
        var template = templates.FirstOrDefault();

        if (template == null)
        {
            throw new ArgumentException($"Template d'attestation '{request.AttestationCode}' non trouvé");
        }

        // Récupérer les données utilisateur
        var userProfile = await _userService.GetUserProfileAsync(targetMatricule);
        if (userProfile == null)
        {
            throw new ArgumentException($"Utilisateur '{targetMatricule}' non trouvé");
        }

        var user = await _userService.GetUserByMatriculeAsync(targetMatricule);
        if (user == null)
        {
            throw new ArgumentException($"Utilisateur '{targetMatricule}' non trouvé");
        }

        // Générer le HTML
        var htmlContent = GenerateHtmlContent(template, user, userProfile);

        // Convertir en PDF
        var pdfBytes = ConvertHtmlToPdf(htmlContent);

        // Enregistrer l'historique
        var requesterUser = await _userService.GetUserByMatriculeAsync(matriculeRequester);
        var targetUser = await _userService.GetUserByMatriculeAsync(targetMatricule);

        var history = new AttestationHistory
        {
            UserId = targetUser!.Id,
            AttestationTemplateId = template.Id,
            GeneratedByUserId = requesterUser!.Id != targetUser.Id ? requesterUser.Id : null,
            GeneratedAt = DateTime.UtcNow,
            IpAddress = ipAddress,
            UserAgent = userAgent
        };

        await _unitOfWork.AttestationHistories.AddAsync(history);
        await _unitOfWork.SaveChangesAsync();

        return pdfBytes;
    }

    public async Task<PagedResultDto<AttestationHistoryDto>> SearchHistoryAsync(AttestationSearchRequestDto request)
    {
        var query = await _unitOfWork.AttestationHistories.GetAllAsync();
        var histories = query.AsQueryable();

        // Filtres
        if (!string.IsNullOrEmpty(request.Matricule))
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Matricule == request.Matricule);
            var userId = users.FirstOrDefault()?.Id;
            if (userId.HasValue)
            {
                histories = histories.Where(h => h.UserId == userId.Value);
            }
        }

        if (request.StartDate.HasValue)
        {
            histories = histories.Where(h => h.GeneratedAt >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            histories = histories.Where(h => h.GeneratedAt <= request.EndDate.Value);
        }

        if (!string.IsNullOrEmpty(request.AttestationCode))
        {
            var templates = await _unitOfWork.AttestationTemplates.FindAsync(t => t.Code == request.AttestationCode);
            var templateId = templates.FirstOrDefault()?.Id;
            if (templateId.HasValue)
            {
                histories = histories.Where(h => h.AttestationTemplateId == templateId.Value);
            }
        }

        var totalCount = histories.Count();
        var items = histories
            .OrderByDescending(h => h.GeneratedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var result = new List<AttestationHistoryDto>();
        foreach (var item in items)
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Id == item.UserId);
            var user = users.FirstOrDefault();
            var templates = await _unitOfWork.AttestationTemplates.FindAsync(t => t.Id == item.AttestationTemplateId);
            var template = templates.FirstOrDefault();

            string? generatedBy = null;
            if (item.GeneratedByUserId.HasValue)
            {
                var genUsers = await _unitOfWork.Users.FindAsync(u => u.Id == item.GeneratedByUserId.Value);
                var genUser = genUsers.FirstOrDefault();
                generatedBy = genUser?.Matricule;
            }

            result.Add(new AttestationHistoryDto
            {
                Id = item.Id,
                Matricule = user?.Matricule ?? string.Empty,
                NomCollaborateur = user?.Nom ?? string.Empty,
                PrenomCollaborateur = user?.Prenom ?? string.Empty,
                AttestationNom = template?.Nom ?? string.Empty,
                AttestationCode = template?.Code ?? string.Empty,
                GeneratedAt = item.GeneratedAt,
                GeneratedBy = generatedBy,
                IpAddress = item.IpAddress
            });
        }

        return new PagedResultDto<AttestationHistoryDto>
        {
            Items = result,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<List<AttestationHistoryDto>> GetUserHistoryAsync(string matricule, int limit = 10)
    {
        var users = await _unitOfWork.Users.FindAsync(u => u.Matricule == matricule);
        var user = users.FirstOrDefault();

        if (user == null) return new List<AttestationHistoryDto>();

        var histories = await _unitOfWork.AttestationHistories.FindAsync(h => h.UserId == user.Id);
        var orderedHistories = histories.OrderByDescending(h => h.GeneratedAt).Take(limit);

        var result = new List<AttestationHistoryDto>();
        foreach (var history in orderedHistories)
        {
            var templates = await _unitOfWork.AttestationTemplates.FindAsync(t => t.Id == history.AttestationTemplateId);
            var template = templates.FirstOrDefault();

            result.Add(new AttestationHistoryDto
            {
                Id = history.Id,
                Matricule = matricule,
                NomCollaborateur = user.Nom,
                PrenomCollaborateur = user.Prenom,
                AttestationNom = template?.Nom ?? string.Empty,
                AttestationCode = template?.Code ?? string.Empty,
                GeneratedAt = history.GeneratedAt,
                IpAddress = history.IpAddress
            });
        }

        return result;
    }

    private string GenerateHtmlContent(AttestationTemplate template, UserDto user, UserProfileDto profile)
    {
        var html = new StringBuilder();
        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html><head><meta charset='UTF-8'><style>");
        html.AppendLine("body { font-family: Arial, sans-serif; margin: 40px; }");
        html.AppendLine("h1 { color: #003366; text-align: center; }");
        html.AppendLine(".header { text-align: center; margin-bottom: 30px; }");
        html.AppendLine(".content { margin: 20px 0; line-height: 1.6; }");
        html.AppendLine(".footer { margin-top: 50px; text-align: right; }");
        html.AppendLine("</style></head><body>");

        html.AppendLine($"<div class='header'><h1>{template.Nom}</h1></div>");
        html.AppendLine("<div class='content'>");

        switch (template.Code)
        {
            case "EMPLOYEUR":
                html.AppendLine($"<p>Je soussigné(e), représentant la Caisse Régionale, atteste que :</p>");
                html.AppendLine($"<p><strong>{user.Civilite} {user.Prenom} {user.Nom}</strong></p>");
                html.AppendLine($"<p>Matricule : {user.Matricule}</p>");
                html.AppendLine($"<p>Né(e) le {user.DateNaissance:dd/MM/yyyy} à {user.LieuNaissance}</p>");
                html.AppendLine($"<p>Est employé(e) au sein de notre établissement en qualité de <strong>{user.Poste}</strong></p>");
                html.AppendLine($"<p>Direction : {user.Direction}</p>");
                html.AppendLine($"<p>Unité Organisationnelle : {user.UO}</p>");
                html.AppendLine($"<p>Ancienneté CR : {user.AncienneteCR} ans</p>");
                html.AppendLine($"<p>Ancienneté Groupe : {user.AncienneteGroupe} ans</p>");
                break;

            case "LIEU_TRAVAIL":
                html.AppendLine($"<p>Attestation de lieu de travail pour :</p>");
                html.AppendLine($"<p><strong>{user.Civilite} {user.Prenom} {user.Nom}</strong></p>");
                html.AppendLine($"<p>Matricule : {user.Matricule}</p>");
                html.AppendLine($"<p>Lieu de travail habituel : <strong>{user.LieuTravail}</strong></p>");
                html.AppendLine($"<p>Adresse : {user.AdressePostale}</p>");
                break;

            case "MUTUELLE":
                html.AppendLine($"<p>Attestation d'affiliation à la mutuelle pour :</p>");
                html.AppendLine($"<p><strong>{user.Civilite} {user.Prenom} {user.Nom}</strong></p>");
                html.AppendLine($"<p>Matricule : {user.Matricule}</p>");
                html.AppendLine($"<p>Date d'affiliation : {user.DateAffiliationMutuelle:dd/MM/yyyy}</p>");
                break;

            case "ORIAS":
                html.AppendLine($"<p>Attestation ORIAS (types 80-86) pour :</p>");
                html.AppendLine($"<p><strong>{user.Civilite} {user.Prenom} {user.Nom}</strong></p>");
                html.AppendLine($"<p>Matricule : {user.Matricule}</p>");
                html.AppendLine($"<p>Poste : {user.Poste}</p>");
                break;
        }

        html.AppendLine("</div>");
        html.AppendLine($"<div class='footer'><p>Fait le {DateTime.Now:dd/MM/yyyy}</p></div>");
        html.AppendLine("</body></html>");

        return html.ToString();
    }

    private byte[] ConvertHtmlToPdf(string htmlContent)
    {
        using var ms = new MemoryStream();
        HtmlConverter.ConvertToPdf(htmlContent, ms);
        return ms.ToArray();
    }
}
