using Microsoft.EntityFrameworkCore;
using RESTSQLAPIVsCode.Data;
using RESTSQLAPIVsCode.Models;
using RESTSQLAPIVsCode.Repositories;

namespace RESTSQLAPIVsCode.Repositories
{
    public class RESTSQLAPIVsCodeRepository : IRESTSQLAPIVsCodeRepository
    {
        private readonly AppDbContext _db;
        public RESTSQLAPIVsCodeRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<RESTSQLAPIVsCodeItem>> GetAllAsync() =>
            await _db.RESTSQLAPIVsCodes.AsNoTracking().OrderBy(t => t.Id).ToListAsync();

        public async Task<RESTSQLAPIVsCodeItem?> GetByIdAsync(int id) =>
            await _db.RESTSQLAPIVsCodes.FindAsync(id);
        public async Task<RESTSQLAPIVsCodeItem> CreateAsync(RESTSQLAPIVsCodeItem item)
        {
            _db.RESTSQLAPIVsCodes.Add(item);
            await _db.SaveChangesAsync();
            return item;
        }

        public async Task UpdateAsync(RESTSQLAPIVsCodeItem item)
        {
            _db.RESTSQLAPIVsCodes.Update(item);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _db.RESTSQLAPIVsCodes.FindAsync(id);
            if (existing != null)
            {
                _db.RESTSQLAPIVsCodes.Remove(existing);
                await _db.SaveChangesAsync();
            }
        }
    }
}