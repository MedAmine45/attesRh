using ATTESTRH.Core.DTOs;
using ATTESTRH.Core.Interfaces;
using ClosedXML.Excel;

namespace ATTESTRH.Infrastructure.Services;

public class StatisticsService : IStatisticsService
{
    private readonly IUnitOfWork _unitOfWork;

    public StatisticsService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AccessStatisticsDto> GetAccessStatisticsAsync(StatisticsRequestDto request)
    {
        var accessLogs = await _unitOfWork.AccessLogs.FindAsync(
            log => log.AccessDate >= request.StartDate && log.AccessDate <= request.EndDate
        );

        var totalAccess = accessLogs.Count();
        var uniqueUsers = accessLogs.Select(log => log.UserId).Distinct().Count();

        var dailyAccess = accessLogs
            .GroupBy(log => log.AccessDate.Date)
            .Select(group => new DailyAccessDto
            {
                Date = group.Key,
                Count = group.Count()
            })
            .OrderBy(d => d.Date)
            .ToList();

        return new AccessStatisticsDto
        {
            TotalAccess = totalAccess,
            UniqueUsers = uniqueUsers,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            DailyAccess = dailyAccess
        };
    }

    public async Task<AttestationStatisticsDto> GetAttestationStatisticsAsync(StatisticsRequestDto request)
    {
        var histories = await _unitOfWork.AttestationHistories.FindAsync(
            h => h.GeneratedAt >= request.StartDate && h.GeneratedAt <= request.EndDate
        );

        var totalGenerated = histories.Count();

        // Récupérer tous les templates
        var allTemplates = await _unitOfWork.AttestationTemplates.GetAllAsync();
        var templateDict = allTemplates.ToDictionary(t => t.Id, t => t);

        // Statistiques par type avec regroupement ORIAS
        var typeStats = new Dictionary<string, int>();
        foreach (var history in histories)
        {
            if (templateDict.TryGetValue(history.AttestationTemplateId, out var template))
            {
                var code = template.Code;

                // Regrouper les types ORIAS 80-86
                if (code.StartsWith("ORIAS"))
                {
                    code = "ORIAS";
                }

                if (typeStats.ContainsKey(code))
                {
                    typeStats[code]++;
                }
                else
                {
                    typeStats[code] = 1;
                }
            }
        }

        var byType = typeStats.Select(kvp => new AttestationTypeStatDto
        {
            AttestationCode = kvp.Key,
            AttestationNom = kvp.Key == "ORIAS" ? "ORIAS (Types 80-86)" : templateDict.Values.FirstOrDefault(t => t.Code == kvp.Key)?.Nom ?? kvp.Key,
            Count = kvp.Value,
            IsGrouped = kvp.Key == "ORIAS"
        }).ToList();

        // Données journalières
        var dailyData = histories
            .GroupBy(h => h.GeneratedAt.Date)
            .Select(group => new DailyAttestationDto
            {
                Date = group.Key,
                CountByType = group.GroupBy(h =>
                {
                    var template = templateDict.GetValueOrDefault(h.AttestationTemplateId);
                    var code = template?.Code ?? "UNKNOWN";
                    return code.StartsWith("ORIAS") ? "ORIAS" : code;
                })
                .ToDictionary(g => g.Key, g => g.Count())
            })
            .OrderBy(d => d.Date)
            .ToList();

        return new AttestationStatisticsDto
        {
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalGenerated = totalGenerated,
            ByType = byType,
            DailyData = dailyData
        };
    }

    public async Task<ExportStatisticsDto> ExportStatisticsToExcelAsync(StatisticsRequestDto request)
    {
        var accessStats = await GetAccessStatisticsAsync(request);
        var attestationStats = await GetAttestationStatisticsAsync(request);

        using var workbook = new XLWorkbook();

        // Feuille 1: Statistiques d'accès
        var accessSheet = workbook.Worksheets.Add("Statistiques d'Accès");
        accessSheet.Cell(1, 1).Value = "Période";
        accessSheet.Cell(1, 2).Value = $"{request.StartDate:dd/MM/yyyy} - {request.EndDate:dd/MM/yyyy}";
        accessSheet.Cell(2, 1).Value = "Total Accès";
        accessSheet.Cell(2, 2).Value = accessStats.TotalAccess;
        accessSheet.Cell(3, 1).Value = "Utilisateurs Uniques";
        accessSheet.Cell(3, 2).Value = accessStats.UniqueUsers;

        accessSheet.Cell(5, 1).Value = "Date";
        accessSheet.Cell(5, 2).Value = "Nombre d'Accès";

        int row = 6;
        foreach (var daily in accessStats.DailyAccess)
        {
            accessSheet.Cell(row, 1).Value = daily.Date.ToString("dd/MM/yyyy");
            accessSheet.Cell(row, 2).Value = daily.Count;
            row++;
        }

        // Feuille 2: Statistiques des attestations
        var attestSheet = workbook.Worksheets.Add("Statistiques Attestations");
        attestSheet.Cell(1, 1).Value = "Période";
        attestSheet.Cell(1, 2).Value = $"{request.StartDate:dd/MM/yyyy} - {request.EndDate:dd/MM/yyyy}";
        attestSheet.Cell(2, 1).Value = "Total Généré";
        attestSheet.Cell(2, 2).Value = attestationStats.TotalGenerated;

        attestSheet.Cell(4, 1).Value = "Type d'Attestation";
        attestSheet.Cell(4, 2).Value = "Nombre";

        row = 5;
        foreach (var type in attestationStats.ByType)
        {
            attestSheet.Cell(row, 1).Value = type.AttestationNom;
            attestSheet.Cell(row, 2).Value = type.Count;
            row++;
        }

        // Formater les en-têtes
        accessSheet.Range(1, 1, 1, 2).Style.Font.Bold = true;
        accessSheet.Range(5, 1, 5, 2).Style.Font.Bold = true;
        attestSheet.Range(1, 1, 1, 2).Style.Font.Bold = true;
        attestSheet.Range(4, 1, 4, 2).Style.Font.Bold = true;

        accessSheet.Columns().AdjustToContents();
        attestSheet.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        var fileContent = ms.ToArray();

        return new ExportStatisticsDto
        {
            FileContent = fileContent,
            FileName = $"Statistiques_ATTESTRH_{request.StartDate:yyyyMMdd}_{request.EndDate:yyyyMMdd}.xlsx",
            ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        };
    }
}
