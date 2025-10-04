namespace EmployeeManagemetSystem.Application.DTOs
{
    public class CreateUserDto
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
        //public bool IsAdmin { get; set; } = false;
        public string Role { get; set; } = "User";
    }
}
