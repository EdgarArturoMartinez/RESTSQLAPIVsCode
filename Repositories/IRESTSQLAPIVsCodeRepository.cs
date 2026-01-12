using RESTSQLAPIVsCode.Models;

namespace RESTSQLAPIVsCode.Repositories
{
    public interface IRESTSQLAPIVsCodeRepository
    {
        Task<IEnumerable<RESTSQLAPIVsCodeItem>> GetAllAsync();
        Task<RESTSQLAPIVsCodeItem?> GetByIdAsync(int id);
        Task<RESTSQLAPIVsCodeItem> CreateAsync(RESTSQLAPIVsCodeItem item);
        Task UpdateAsync(RESTSQLAPIVsCodeItem item);
        Task DeleteAsync(int id);
    }
}