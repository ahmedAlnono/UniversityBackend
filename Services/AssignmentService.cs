using System.Security.Authentication;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using University.Data;
using University.DTOs;
using University.Models;

namespace University.Services
{
    public class AssignmentService(
        AppDbContext context,
        ILogger<AssignmentService> logger
    )
    {
        public async Task<int?> CreateAssingmentAsyn(CreateAssignmentDto dto, int doctorId)
        {
            try
            {
                if(!await context.Doctors.AnyAsync(d=>d.Id == doctorId))
                    throw new AuthenticationException("Doctor not found");

                var assignment = new Assignment
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    CourseId = dto.CourseId,
                    DueDate = dto.DueDate,
                    TotalMarks = dto.TotalMarks,
                    AssignmentType = dto.AssignmentType,
                    FileAttachments = JsonSerializer.Serialize(dto.FileAttachments),
                    IsGroupAssignment = dto.IsGroupAssignment
                };
                await context.Assignments.AddAsync(assignment);
                await context.SaveChangesAsync();
                return assignment.Id;
            }
            catch (System.Exception)
            {
                logger.LogError("fail to create assignment for docto {} and couser {}",doctorId, dto.CourseId);
                throw;
            }
        }
    
        public async Task<bool?> UpdateAssignment(UpdateAssignmentDto dto,int doctorId)
        {
            try
            {
                if(!await context.Doctors.AnyAsync(d=>d.Id == doctorId))
                    throw new AuthenticationException("doctor not found");
                
                var assignment = await context.Assignments
                .FirstOrDefaultAsync(a=>a.Id == dto.Id)
                ?? throw new KeyNotFoundException("Assignment not found");

                assignment.Title = dto.Title;
                assignment.Description =dto.Description;
                assignment.DueDate = dto.DueDate;
                assignment.TotalMarks = dto.TotalMarks;
                assignment.FileAttachments = JsonSerializer.Serialize(dto.FileAttachments);
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("doctor with id {doctorId} fail to update assignmnet with id {}",doctorId, dto.Id);
                throw;
            }
        }
    }
}