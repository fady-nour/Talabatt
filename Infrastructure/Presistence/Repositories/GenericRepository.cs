using Domain.Contracts;
using Domain.Entities;
using Presistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Repositories
{
    public class GenericRepository<TEntity, TKey>(StoreDbContext _dbcontext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task AddAsync(TEntity entity)
            =>await _dbcontext.Set<TEntity>().AddAsync(entity);

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications)
      => await SpecificationEvluater.CreateQuery(_dbcontext.Set<TEntity>(), specifications).CountAsync();

        public void Delete(TEntity entity)
        =>  _dbcontext.Set<TEntity>().Remove(entity);


        public async Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false)
        => asNoTracking ? await _dbcontext.Set<TEntity>().AsNoTracking().ToListAsync():
            await _dbcontext.Set<TEntity>().ToListAsync();

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specification)
        =>await
           SpecificationEvluater.CreateQuery(_dbcontext.Set<TEntity>(), specification).ToListAsync();
        

        public async Task<TEntity?> GetByIdAsync(TKey entity)
        => await _dbcontext.Set<TEntity>().FindAsync(entity);

        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specification)
        =>await SpecificationEvluater.CreateQuery(_dbcontext.Set<TEntity>(),specification).FirstOrDefaultAsync();

        public void Update(TEntity entity)
        => _dbcontext.Set<TEntity>().Update(entity);  
    }
}
