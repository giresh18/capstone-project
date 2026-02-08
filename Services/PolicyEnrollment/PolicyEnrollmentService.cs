using PolicyManagementApp.DTOs;
using PolicyManagementApp.Entities;
using PolicyManagementApp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PolicyManagementApp.Services
{
    public class PolicyEnrollmentService : IPolicyEnrollmentService
    {
        private readonly IPolicyEnrollmentRepository _enrollmentRepo;

        public PolicyEnrollmentService(IPolicyEnrollmentRepository enrollmentRepo)
        {
            _enrollmentRepo = enrollmentRepo;
        }

        public async Task<PolicyEnrollmentResponseDto> RequestEnrollmentAsync(int userId, int policyId)
        {
            // Check if user already enrolled in this policy
            var existing = await _enrollmentRepo.GetByUserIdAsync(userId);
            if (existing.Any(e => e.PolicyId == policyId))
                throw new Exception("User already enrolled in this policy.");

            var enrollment = new PolicyEnrollment
            {
                UserId = userId,
                PolicyId = policyId,
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };
            await _enrollmentRepo.AddAsync(enrollment);
            await _enrollmentRepo.SaveChangesAsync();

            return ToResponseDto(enrollment);
        }

        public async Task<IEnumerable<PolicyEnrollmentResponseDto>> GetUserEnrollmentsAsync(int userId)
        {
            var enrollments = await _enrollmentRepo.GetByUserIdAsync(userId);
            return enrollments.Select(ToResponseDto);
        }

        public async Task<IEnumerable<PolicyEnrollmentResponseDto>> GetEnrollmentsByStatusAsync(string status)
        {
            var enrollments = await _enrollmentRepo.GetByStatusAsync(status);
            return enrollments.Select(ToResponseDto);
        }

        public async Task<PolicyEnrollmentResponseDto> ApproveEnrollmentAsync(int enrollmentId)
        {
            var enrollment = await _enrollmentRepo.GetByIdAsync(enrollmentId);
            if (enrollment == null) return null;
            enrollment.Status = "Approved";
            enrollment.ApprovedAt = DateTime.UtcNow;
            await _enrollmentRepo.SaveChangesAsync();
            return ToResponseDto(enrollment);
        }

        public async Task<PolicyEnrollmentResponseDto> RejectEnrollmentAsync(int enrollmentId)
        {
            var enrollment = await _enrollmentRepo.GetByIdAsync(enrollmentId);
            if (enrollment == null) return null;
            enrollment.Status = "Rejected";
            enrollment.ApprovedAt = DateTime.UtcNow;
            await _enrollmentRepo.SaveChangesAsync();
            return ToResponseDto(enrollment);
        }

        private PolicyEnrollmentResponseDto ToResponseDto(PolicyEnrollment e) => new PolicyEnrollmentResponseDto
        {
            Id = e.Id,
            UserId = e.UserId,
            PolicyId = e.PolicyId,
            Status = e.Status,
            RequestedAt = e.RequestedAt,
            ApprovedAt = e.ApprovedAt
        };
    }
}