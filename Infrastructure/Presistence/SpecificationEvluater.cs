using Domain.Contracts;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence
{
    internal static class SpecificationEvluater
    {
        public static IQueryable<TEntity> CreateQuery<TEntity,TKey>(IQueryable<TEntity> Query,ISpecifications<TEntity,TKey> specifications) where TEntity : BaseEntity<TKey>
        {
            var query = Query;
            if(specifications.Carteria is not null)
                query=query.Where(specifications.Carteria);
            if(specifications.OrderBy is not null)
                query=query.OrderBy(specifications.OrderBy);
            if(specifications.OrderByDesending is not null)
                query=query.OrderByDescending(specifications.OrderByDesending);
            if(specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Count > 0)
            {
                foreach(var expression in specifications.IncludeExpressions)
                {
                    query=query.Include(expression);

                }
                //query = specifications.IncludeExpressions.Aggregate(Query,(Currenquery,expression)=>Currenquery.Include(expression));
            }
            if (specifications.IsPaginated)
            {
                query=query.Skip(specifications.Skip).Take(specifications.Take);

            }
                
        return query;
        }
    }
}
