using EmployeeManagemetSystem.Application.Interfaces;
using EmployeeManagemetSystem.Application.Specifications;
using EmployeeManagemetSystem.Domain.Common;
using EmployeeManagemetSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagemetSystem.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _db;
        private readonly DbSet<T> _dbSet;


        public GenericRepository(AppDbContext db)
        {
            _db = db;
            _dbSet = db.Set<T>();
        }


        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
        public void Remove(T entity) => _dbSet.Remove(entity);
        public void Update(T entity) => _dbSet.Update(entity);
        public async Task<T?> GetByIdAsync(Guid id) => await _dbSet.FindAsync(id);


        public async Task<List<T>> ListAsync(ISpecification<T> spec)
        {
            var query = SpecificationEvaluator.GetQuery(_dbSet.AsQueryable(), spec);
            return await query.ToListAsync();
        }


        public async Task<int> CountAsync(ISpecification<T> spec)
        {
            var query = SpecificationEvaluator.GetQuery(_dbSet.AsQueryable(), spec);
            return await query.CountAsync();
        }
    }
}
