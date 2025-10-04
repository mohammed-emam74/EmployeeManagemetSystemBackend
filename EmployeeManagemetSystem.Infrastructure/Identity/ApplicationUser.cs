using Microsoft.AspNetCore.Identity;

namespace EmployeeManagemetSystem.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.UtcNow;
    }
}
