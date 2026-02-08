using PolicyManagementApp.Entities;
using PolicyManagementApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PolicyManagementApp.Repositories
{
    public class PolicyRepositories : IPolicyRepositories
    {
        private readonly AppDbContext _context;

        public PolicyRepositories(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Policy>> GetAllAsync()
            => await _context.Policies.ToListAsync();

        public async Task<Policy> GetByIdAsync(int id)
            => await _context.Policies.FindAsync(id);

        public async Task<IEnumerable<Policy>> SearchAsync(string query, decimal? minPremium, decimal? maxPremium)
        {
            var policies = _context.Policies.AsQueryable();

            if (!string.IsNullOrEmpty(query))
                policies = policies.Where(p => p.Name.Contains(query) || p.Description.Contains(query));

            if (minPremium.HasValue)
                policies = policies.Where(p => p.PremiumAmount >= minPremium.Value);

            if (maxPremium.HasValue)
                policies = policies.Where(p => p.PremiumAmount <= maxPremium.Value);

            return await policies.ToListAsync();
        }

        public async Task<IEnumerable<Policy>> GetByStatusAsync(string status)
        {
            return await _context.Policies
                .Where(p => p.IsActive.ToString().ToLower() == status.ToLower())
                .ToListAsync();
        }
        public async Task AddAsync(Policy policy)
        {
            await _context.Policies.AddAsync(policy);
        }

        public Task UpdateAsync(Policy policy)
        {
            _context.Policies.Update(policy);
            return Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var policy = await _context.Policies.FindAsync(id);
            if (policy != null)
                _context.Policies.Remove(policy);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}