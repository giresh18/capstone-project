using Microsoft.AspNetCore.Mvc;
using PolicyManagementApp.Entities;
using PolicyManagementApp.Services;
using PolicyManagementApp.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;


namespace PolicyManagementApp.Controllers
{
    [ApiController]
    [Route("api/policies")]
    public class PolicyController : ControllerBase
    {
        private readonly IPolicyService _policyService;
        public PolicyController(IPolicyService policyService)
        {
            _policyService = policyService;
        }
 

        [HttpGet(Name = "GetPolicies")]
        public async Task<ActionResult<IEnumerable<Policy>>> GetPolicies()
        {
            var result = await _policyService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}", Name = "GetPolicyById")]
        public async Task<ActionResult<Policy>> GetPolicyById(int id)
        {
            var policy = await _policyService.GetByIdAsync(id);
            if (policy == null) return NotFound();
            return Ok(policy);
        }

        [HttpGet("search", Name = "SearchPolicies")]
        public async Task<ActionResult<IEnumerable<Policy>>> SearchPolicies(
            [FromQuery] string query,
            [FromQuery] decimal? minPremium,
            [FromQuery] decimal? maxPremium)
        {
            var result = await _policyService.SearchAsync(query, minPremium, maxPremium);
            return Ok(result);
        }

        [HttpGet("status", Name = "GetPolicyByStatus")]
        public async Task<ActionResult<IEnumerable<Policy>>> GetPolicyByStatus([FromQuery] string status)
        {
            var result = await _policyService.GetByStatusAsync(status);
            return Ok(result);
        }

        // Admin endpoints
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Policy>> CreatePolicy([FromBody] PolicyCreateDto dto)
        {
            var policy = await _policyService.AddAsync(dto);
            return CreatedAtRoute("GetPolicyById", new { id = policy.Id }, policy);
        }

        // Admin endpoints
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<Policy>> UpdatePolicy(int id, [FromBody] PolicyUpdateDto dto)
        {
            var updated = await _policyService.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePolicy(int id)
        {
            var policy = await _policyService.GetByIdAsync(id);
            if (policy == null) return NotFound();
            await _policyService.DeleteAsync(id);
            return NoContent();
        }
    }
}