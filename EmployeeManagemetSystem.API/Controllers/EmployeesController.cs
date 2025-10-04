using EmployeeManagemetSystem.Application.DTOs;
using EmployeeManagemetSystem.Application.Interfaces;
using EmployeeManagemetSystem.Application.Specifications.EmployeeSpecifications;
using EmployeeManagemetSystem.Domain.Entities;
using EmployeeManagemetSystem.Infrastructure.Helper;
using EmployeeManagemetSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUploadFileManager _uploadFileManager;


    public EmployeesController(IUnitOfWork uow, UserManager<ApplicationUser> userManager, IWebHostEnvironment env, IUploadFileManager uploadFileManager)
    {
        _uow = uow;
        _userManager = userManager;
        _uploadFileManager = uploadFileManager;
    }


    private string CurrentUserId => User.FindFirstValue("uid")!;


    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateEmployeeDto dto, IFormFile? image)
    {
        var emp = new Employee
        {
            Name = dto.Name,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            EducationLevel = dto.EducationLevel,
            OwnerId = CurrentUserId,
            CreatedDate = DateTimeOffset.UtcNow
        };

        if (image != null)
        {
            if (!image.ImageFilter())
            {
                return BadRequest("Only image files are allowed.");
            }

            var uploadedFiles = await _uploadFileManager.UploadFile(
                new List<IFormFile> { image },
                "Employees",
                CurrentUserId, 
                "ProfilePictures"           
            );

            if (uploadedFiles == null || !uploadedFiles.Any())
            {
                return BadRequest("Failed to upload the image.");
            }

            emp.ImagePath = uploadedFiles.First(); // Save first uploaded file path
        }

        var repo = _uow.Repository<Employee>();
        await repo.AddAsync(emp);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = emp.Id }, emp);
    }


    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
        var user = await _userManager.GetUserAsync(User);
        var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");
        var repo = _uow.Repository<Employee>();

        if (isAdmin)
        {
            var all = await repo.ListAsync(new AllEmployeesSpec());
            return Ok(all);
        }
        else
        {
            var mineSpec = new EmployeeByOwnerSpec(CurrentUserId);
            var mine = await repo.ListAsync(mineSpec);
            return Ok(mine);
        }
    }


    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var repo = _uow.Repository<Employee>();
        var emp = await repo.GetByIdAsync(id);
        if (emp == null) return NotFound();
        var user = await _userManager.GetUserAsync(User);
        var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");
        if (!isAdmin && emp.OwnerId != CurrentUserId) return Forbid();
        return Ok(emp);
    }


    [HttpPut("Update/{id}")]
    [Authorize(Roles ="Admin")]
    public async Task<IActionResult> Update(Guid id, [FromForm] UpdateEmployeeDto dto, IFormFile? image)
    {
        var repo = _uow.Repository<Employee>();
        var emp = await repo.GetByIdAsync(id);
        if (emp == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");
        if (!isAdmin && emp.OwnerId != CurrentUserId) return Forbid();

        emp.Name = dto.Name;
        emp.Email = dto.Email;
        emp.PhoneNumber = dto.PhoneNumber;
        emp.EducationLevel = dto.EducationLevel;

        if (image != null)
        {
            if (!image.ImageFilter())
                return BadRequest("Only image files are allowed.");

            var uploadedFiles = await _uploadFileManager.UploadFile(
                new List<IFormFile> { image },
                "Employees",
                CurrentUserId,
                "ProfilePictures"
            );

            if (uploadedFiles == null || !uploadedFiles.Any())
                return BadRequest("Failed to upload the image.");

            emp.ImagePath = uploadedFiles.First();
        }

        repo.Update(emp);
        await _uow.SaveChangesAsync();

        return NoContent();
    }



    [HttpDelete("Delete/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var repo = _uow.Repository<Employee>();
        var emp = await repo.GetByIdAsync(id);
        if (emp == null) return NotFound();
        var user = await _userManager.GetUserAsync(User);
        var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");
        if (!isAdmin && emp.OwnerId != CurrentUserId) return Forbid();


        repo.Remove(emp);
        await _uow.SaveChangesAsync();
        return NoContent();
    }
}
