using Domain.Entities.ProductModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifcations
{
    internal class ProductCountSpecifications: BaseSpecifications<Product, int>
    {
        public ProductCountSpecifications(ProductParameters parameters) : base(p => (!parameters.typeid.HasValue || p.TypeId == parameters.typeid)
                                                                                 && (!parameters.brandid.HasValue || p.BrandId == parameters.brandid) &&                                                                        (string.IsNullOrEmpty(parameters.search) || p.Name.ToLower().Contains(parameters.search.ToLower()))
      )
        { }
    }
}
