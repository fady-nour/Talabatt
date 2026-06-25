using Domain.Entities.ProductModule;
using Shared;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifcations
{
    internal class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product, int>
    {
        public ProductWithBrandAndTypeSpecifications(ProductParameters parameters) : base(p=>(!parameters.typeid.HasValue||p.TypeId==parameters.typeid)
                                                                                   &&(!parameters.brandid.HasValue || p.BrandId == parameters.brandid)&&
                                                                                     (string.IsNullOrEmpty(parameters.search)||p.Name.ToLower().Contains(parameters.search.ToLower()))  
        )
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
            switch (parameters.sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(propa=>propa.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDesending(propa=>propa.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(propa=>propa.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDesending(propa=>propa.Price);
                    break;
                    default:
                    break;
                  

            }

            ApplyPagination(parameters.PageSize, parameters.PageIndex);
            
        }
        public ProductWithBrandAndTypeSpecifications(int id) : base(p=>p.Id==id)
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
            
        }
    }
}
