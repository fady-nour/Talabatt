using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Presistence.Data;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbcontext;
        //private Dictionary<string, object> _repository=new();
        private ConcurrentDictionary<string, object> _repository=new();

        public UnitOfWork(StoreDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
           var key =typeof(TEntity).Name;
            // if (!_repository.ContainsKey(key)) 
            // {
            //     _repository[key]=new GenericRepository<TEntity, TKey>(_dbcontext);

            // }
            // return (IGenericRepository<TEntity,TKey>)_repository[key];
            return (IGenericRepository<TEntity,TKey>)_repository.GetOrAdd(key, (_) => new GenericRepository<TEntity, TKey>(_dbcontext));

        }

        public async Task<int> SaveChangesAsync()
        =>await _dbcontext.SaveChangesAsync();
    }
}
