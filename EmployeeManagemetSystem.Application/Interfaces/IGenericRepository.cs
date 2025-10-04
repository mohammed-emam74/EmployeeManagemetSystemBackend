using EmployeeManagemetSystem.Domain.Common;

namespace EmployeeManagemetSystem.Application.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(Guid id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
        Task<System.Collections.Generic.List<T>> ListAsync(Application.Specifications.ISpecification<T> spec);
        Task<int> CountAsync(Application.Specifications.ISpecification<T> spec);
    }
}
