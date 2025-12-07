using ATTESTRH.Core.DTOs;

namespace ATTESTRH.Core.Interfaces;

public interface IAttestationService
{
    Task<List<AttestationTemplateDto>> GetAvailableTemplatesAsync(string matricule);
    Task<byte[]> GenerateAttestationAsync(GenerateAttestationRequestDto request, string matriculeRequester, string ipAddress, string userAgent);
    Task<PagedResultDto<AttestationHistoryDto>> SearchHistoryAsync(AttestationSearchRequestDto request);
    Task<List<AttestationHistoryDto>> GetUserHistoryAsync(string matricule, int limit = 10);
}
