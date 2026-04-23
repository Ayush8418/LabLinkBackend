using LabLinkBackend.Models;

namespace LabLinkBackend.Repositories;

public interface IAccessionRepository
{
    // ✅ Single record lookups
    Task<Accession?> GetByIdAsync(int accessionId);
    Task<Accession?> GetByOrderIdAsync(int orderId);
    Task<bool> ExistsForOrderAsync(int orderId);

    Task<List<Accession>> GetAsync(
        string? section = null,
        DateTime? fromDate = null
    );

    Task AddAsync(Accession accession);
    Task UpdateAsync(Accession accession);
}