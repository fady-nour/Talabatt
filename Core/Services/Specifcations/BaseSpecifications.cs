using Domain.Contracts;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifcations
{
    internal abstract class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        protected BaseSpecifications(Expression<Func<TEntity, bool>> carteria) 
        {
        Carteria = carteria;
        }
        public Expression<Func<TEntity, bool>> Carteria {  get; private set; }

        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = new();
        protected void AddIncludes(Expression<Func<TEntity, object>> includeExpressions)
        {
            IncludeExpressions.Add(includeExpressions);

        }

        #region Orderbyanddesending
        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        public Expression<Func<TEntity, object>> OrderByDesending { get; private set; }



        protected void AddOrderBy(Expression<Func<TEntity, object>> orderBy)
        => OrderBy = orderBy;
        protected void AddOrderByDesending(Expression<Func<TEntity, object>> orderByDesending)
        => OrderByDesending = orderByDesending;

        #endregion
        #region Pagination



        public int Skip {  get; private set; }  
        public int Take { get; private set; }

        public bool IsPaginated { get; private set; }
        public void ApplyPagination(int pagesize, int pageindex)
        {
            IsPaginated = true;
           Take = pagesize;
            Skip = (pageindex - 1) * pagesize;

        }
        #endregion



    }
}
