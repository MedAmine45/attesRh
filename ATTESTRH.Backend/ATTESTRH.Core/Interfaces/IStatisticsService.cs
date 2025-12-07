using ATTESTRH.Core.DTOs;

namespace ATTESTRH.Core.Interfaces;

public interface IStatisticsService
{
    Task<AccessStatisticsDto> GetAccessStatisticsAsync(StatisticsRequestDto request);
    Task<AttestationStatisticsDto> GetAttestationStatisticsAsync(StatisticsRequestDto request);
    Task<ExportStatisticsDto> ExportStatisticsToExcelAsync(StatisticsRequestDto request);
}
