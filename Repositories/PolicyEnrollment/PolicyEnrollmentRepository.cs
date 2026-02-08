using PolicyManagementApp.Entities;
using PolicyManagementApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PolicyManagementApp.Repositories
{
    public class PolicyEnrollmentRepository : IPolicyEnrollmentRepository
    {
        private readonly AppDbContext _context;
        public PolicyEnrollmentRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(PolicyEnrollment enrollment)
            => await _context.PolicyEnrollments.AddAsync(enrollment);

        public async Task<PolicyEnrollment> GetByIdAsync(int id)
            => await _context.PolicyEnrollments.FindAsync(id);

        public async Task<IEnumerable<PolicyEnrollment>> GetByUserIdAsync(int userId)
            => await _context.PolicyEnrollments.Where(e => e.UserId == userId).ToListAsync();

        public async Task<IEnumerable<PolicyEnrollment>> GetByStatusAsync(string status)
            => await _context.PolicyEnrollments.Where(e => e.Status == status).ToListAsync();

        public async Task<IEnumerable<PolicyEnrollment>> GetAllAsync()
            => await _context.PolicyEnrollments.ToListAsync();

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}