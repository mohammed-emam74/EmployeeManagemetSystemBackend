using EmployeeManagemetSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagemetSystem.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public EducationLevel EducationLevel { get; set; }
        public string? ImagePath { get; set; }
        public string OwnerId { get; set; } = null!; // Identity user Id
        public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.UtcNow;
    }
}
