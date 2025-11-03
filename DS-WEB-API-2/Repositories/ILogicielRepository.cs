using DS_WEB_API_2.Models.EntityFramework;

namespace DS_WEB_API_2.Repositories;

public interface ILogicielRepository
{
    Task<IEnumerable<Logiciel>> GetAllAsync();
    Task<Logiciel?> GetByIdAsync(int id);
    Task<Logiciel?> GetByCodeAsync(string codeNormalized);
    Task<bool> CodeExistsAsync(string codeNormalized, int? excludeId = null);
    Task<Logiciel> AddAsync(Logiciel logiciel);
    Task UpdateAsync(Logiciel logiciel);
    Task DeleteAsync(Logiciel logiciel);
    Task SaveChangesAsync();
}
