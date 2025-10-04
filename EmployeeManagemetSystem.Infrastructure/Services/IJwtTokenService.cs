using EmployeeManagemetSystem.Infrastructure.Identity;

namespace EmployeeManagemetSystem.Infrastructure.Services
{
    public interface IJwtTokenService
    {
        Task<string> CreateTokenAsync(ApplicationUser user);
    }
}
