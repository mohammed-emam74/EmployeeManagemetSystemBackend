namespace EmployeeManagemetSystem.Application.DTOs
{
    public record EmployeeDto(Guid Id, string Name, string Email, string PhoneNumber,
        string EducationLevel, string? ImagePath, string OwnerId, DateTimeOffset CreatedDate);
}
