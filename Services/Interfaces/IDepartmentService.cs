using University.DTOs;
using University.Models;

namespace University.Services.Interfaces
{
    public interface IDepartmentService
    {
        public Task<int?> CreateDepartmentAsync(CreateDepartmentDto dto);
        public Task<bool?> UpdateDepartmentAsync(UpdateDepartmentDto dto, int HeadOfDepartmentId);
        public Task<bool?> UpdateHeadOfDepartment(UpdateHeadOfDepartment dto);
        public Task<IEnumerable<Department>> GetAllDepartmentsAsync(int adminId);
    }
}