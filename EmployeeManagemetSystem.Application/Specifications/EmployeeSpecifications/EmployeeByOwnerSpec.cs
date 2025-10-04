using EmployeeManagemetSystem.Domain.Entities;

namespace EmployeeManagemetSystem.Application.Specifications.EmployeeSpecifications
{
    public class EmployeeByOwnerSpec : BaseSpecification<Employee>
    {
        public EmployeeByOwnerSpec(string ownerId)
        {
            Criteria = e => e.OwnerId == ownerId;
        }
    }
}
