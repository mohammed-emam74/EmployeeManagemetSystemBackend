using EmployeeManagemetSystem.Application.Interfaces;
using EmployeeManagemetSystem.Domain.Common;
using EmployeeManagemetSystem.Infrastructure.Persistence;
using System.Collections.Concurrent;

namespace EmployeeManagemetSystem.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;
        private readonly ConcurrentDictionary<string, object> _repos = new();


        public UnitOfWork(AppDbContext db) { _db = db; }


        public IGenericRepository<T> Repository<T>() where T : BaseEntity
        {
            var type = typeof(T).FullName!;
            if (_repos.ContainsKey(type))
                return (IGenericRepository<T>)_repos[type]!;


            var repo = new Infrastructure.Repositories.GenericRepository<T>(_db);
            _repos[type] = repo;
            return repo;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
