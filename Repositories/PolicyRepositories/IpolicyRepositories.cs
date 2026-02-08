using System.Collections.Generic;
using System.Threading.Tasks;
using PolicyManagementApp.Entities;

namespace PolicyManagementApp.Repositories
{
    public interface IPolicyRepositories
    {
        Task<IEnumerable<Policy>> GetAllAsync();
        Task<Policy> GetByIdAsync(int id);
        Task<IEnumerable<Policy>> SearchAsync(string query, decimal? minPremium, decimal? maxPremium);
        Task<IEnumerable<Policy>> GetByStatusAsync(string status);

        Task AddAsync(Policy policy);
        Task UpdateAsync(Policy policy);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }


}