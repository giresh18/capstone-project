using PolicyManagementApp.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PolicyManagementApp.Services
{
    public interface IPolicyEnrollmentService
    {
        Task<PolicyEnrollmentResponseDto> RequestEnrollmentAsync(int userId, int policyId);
        Task<IEnumerable<PolicyEnrollmentResponseDto>> GetUserEnrollmentsAsync(int userId);
        Task<IEnumerable<PolicyEnrollmentResponseDto>> GetEnrollmentsByStatusAsync(string status);
        Task<PolicyEnrollmentResponseDto> ApproveEnrollmentAsync(int enrollmentId);
        Task<PolicyEnrollmentResponseDto> RejectEnrollmentAsync(int enrollmentId);
    }
}