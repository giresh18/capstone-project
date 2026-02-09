using Microsoft.AspNetCore.Mvc;
using PolicyManagementApp.Services;
using PolicyManagementApp.DTOs;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
namespace PolicyManagementApp.Controllers
{
    [ApiController]
    [Route("api/enrollments")]
    public class PolicyEnrollmentController : ControllerBase
    {
        private readonly IPolicyEnrollmentService _service;

        public PolicyEnrollmentController(IPolicyEnrollmentService service)
        {
            _service = service;
        }

        // User requests enrollment
        [HttpPost("{policyId}/request")]
        public async Task<ActionResult<PolicyEnrollmentResponseDto>> RequestEnrollment(int policyId)
        {
            // In real app, get userId from JWT claims
            int userId = 1; // Placeholder
            var result = await _service.RequestEnrollmentAsync(userId, policyId);
            return Ok(result);
        }

        // User views their enrollments
        [HttpGet("my")]
        public async Task<ActionResult> GetMyEnrollments()
        {
            int userId = 1; // Placeholder
            var result = await _service.GetUserEnrollmentsAsync(userId);
            return Ok(result);
        }

        // Admin views enrollments by status
        [Authorize(Roles = "Admin")]
        [HttpGet("status/{status}")]
        public async Task<ActionResult> GetByStatus(string status)
        {
            var result = await _service.GetEnrollmentsByStatusAsync(status);
            return Ok(result);
        }

        // Admin approves enrollment
        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/approve")]
        public async Task<ActionResult> Approve(int id)
        {
            var result = await _service.ApproveEnrollmentAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // Admin rejects enrollment
        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/reject")]
        public async Task<ActionResult> Reject(int id)
        {
            var result = await _service.RejectEnrollmentAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}