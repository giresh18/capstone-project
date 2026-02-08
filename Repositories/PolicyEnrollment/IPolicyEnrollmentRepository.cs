using PolicyManagementApp.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PolicyManagementApp.Repositories
{
    public interface IPolicyEnrollmentRepository
    {
        Task AddAsync(PolicyEnrollment enrollment);
        Task<PolicyEnrollment> GetByIdAsync(int id);
        Task<IEnumerable<PolicyEnrollment>> GetByUserIdAsync(int userId);
        Task<IEnumerable<PolicyEnrollment>> GetByStatusAsync(string status);
        Task<IEnumerable<PolicyEnrollment>> GetAllAsync();
        Task SaveChangesAsync();
    }
}