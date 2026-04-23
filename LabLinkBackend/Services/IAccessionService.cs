using LabLinkBackend.DTO;

namespace LabLinkBackend.Services;

public interface IAccessionService
{
    Task<AccessionDto?> CreateAsync(int orderId, string? section);
    Task<AccessionDto?> GetByIdAsync(int accessionId);
    Task<AccessionDto?> GetByOrderIdAsync(int orderId);
    Task<List<AccessionDto>> GetAsync(
        string? section = null,
        DateTime? fromDate = null
    );
    Task<AccessionDto?> UpdateSectionAsync(int accessionId, string? section);
    Task<bool> CancelAsync(int accessionId);
}