using EmployeeManagemetSystem.Domain.Entities;

namespace EmployeeManagemetSystem.Application.DTOs
{
    public class CreateEmployeeDto
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public EducationLevel EducationLevel { get; set; } 
    }
}
