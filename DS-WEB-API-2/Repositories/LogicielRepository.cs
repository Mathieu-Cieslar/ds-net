using DS_WEB_API_2.Models.EntityFramework;
using Microsoft.EntityFrameworkCore;

namespace DS_WEB_API_2.Repositories;

public class LogicielRepository : ILogicielRepository
{
    private readonly DSContext _context;
    public LogicielRepository(DSContext context) => _context = context;

    public async Task<IEnumerable<Logiciel>> GetAllAsync() => await _context.Logiciels.AsNoTracking().ToListAsync();

    public async Task<Logiciel?> GetByIdAsync(int id) => await _context.Logiciels.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);

    public async Task<Logiciel?> GetByCodeAsync(string codeNormalized) => await _context.Logiciels.AsNoTracking().FirstOrDefaultAsync(l => l.Code == codeNormalized);

    public async Task<bool> CodeExistsAsync(string codeNormalized, int? excludeId = null)
        => await _context.Logiciels.AnyAsync(l => l.Code == codeNormalized && (!excludeId.HasValue || l.Id != excludeId));

    public async Task<Logiciel> AddAsync(Logiciel logiciel)
    {
        _context.Logiciels.Add(logiciel);
        await Task.CompletedTask;
        return logiciel;
    }

    public async Task UpdateAsync(Logiciel logiciel)
    {
        _context.Entry(logiciel).State = EntityState.Modified;
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Logiciel logiciel)
    {
        _context.Logiciels.Remove(logiciel);
        await Task.CompletedTask;
    }

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}
