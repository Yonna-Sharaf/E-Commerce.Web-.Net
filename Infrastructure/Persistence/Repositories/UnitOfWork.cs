using DomainLayer.Contracts;
using Persistence.Data.Contexts;
using E_Commerce.Web.DomainLayer.Models;

namespace Persistence.Repositories
{
    public class UnitOfWork(StoreDbContext _dbcontext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = new();
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            if (_repositories.ContainsKey(typeof(TEntity).Name))
            {
                return (IGenericRepository<TEntity, TKey>)_repositories[typeof(TEntity).Name];
            }
            else
            {
                var repo = new GenericRepository<TEntity, TKey>(_dbcontext);
                _repositories.Add(typeof(TEntity).Name, repo);
                return repo;
            }
        }
    

    public async Task<int> SaveChangesAsync()
        {
            return await _dbcontext.SaveChangesAsync();
        }
        }
    }
