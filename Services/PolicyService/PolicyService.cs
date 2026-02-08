using PolicyManagementApp.Entities;
using PolicyManagementApp.Repositories;
using PolicyManagementApp.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PolicyManagementApp.Services
{
    public class PolicyService : IPolicyService
    {
        private readonly IPolicyRepositories _policyRepository;

        public PolicyService(IPolicyRepositories policyRepository)
        {
            _policyRepository = policyRepository;
        }

        public async Task<IEnumerable<Policy>> GetAllAsync() => await _policyRepository.GetAllAsync();

        public async Task<Policy> GetByIdAsync(int id) => await _policyRepository.GetByIdAsync(id);

        public async Task<IEnumerable<Policy>> SearchAsync(string query, decimal? minPremium, decimal? maxPremium)
            => await _policyRepository.SearchAsync(query, minPremium, maxPremium);

        public async Task<IEnumerable<Policy>> GetByStatusAsync(string status)
            => await _policyRepository.GetByStatusAsync(status);

        public async Task<Policy> AddAsync(PolicyCreateDto dto)
        {
            var policy = new Policy
            {
                Name = dto.Name,
                Description = dto.Description,
                PremiumAmount = dto.PremiumAmount,
                IsActive = dto.IsActive,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };
            await _policyRepository.AddAsync(policy);
            await _policyRepository.SaveChangesAsync();
            return policy;
        }

        public async Task<Policy> UpdateAsync(int id, PolicyUpdateDto dto)
        {
            var policy = await _policyRepository.GetByIdAsync(id);
            if (policy == null) return null;
            policy.Name = dto.Name;
            policy.Description = dto.Description;
            policy.PremiumAmount = dto.PremiumAmount;
            policy.IsActive = dto.IsActive;
            policy.UpdatedDate = DateTime.UtcNow;
            await _policyRepository.UpdateAsync(policy);
            await _policyRepository.SaveChangesAsync();
            return policy;
        }

        public async Task DeleteAsync(int id)
        {
            await _policyRepository.DeleteAsync(id);
            await _policyRepository.SaveChangesAsync();
        }
    }
}