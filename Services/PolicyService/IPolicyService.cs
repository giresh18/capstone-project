using PolicyManagementApp.Entities;
using PolicyManagementApp.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PolicyManagementApp.Services
{
    public interface IPolicyService
    {
        Task<IEnumerable<Policy>> GetAllAsync();
        Task<Policy> GetByIdAsync(int id);
        Task<IEnumerable<Policy>> SearchAsync(string query, decimal? minPremium, decimal? maxPremium);
        Task<IEnumerable<Policy>> GetByStatusAsync(string status);

        Task<Policy> AddAsync(PolicyCreateDto dto);
        Task<Policy> UpdateAsync(int id, PolicyUpdateDto dto);
        Task DeleteAsync(int id);
    }
}