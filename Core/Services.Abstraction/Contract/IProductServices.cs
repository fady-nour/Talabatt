using Shared;
using Shared.Dtos;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contract
{
    public interface IProductServices
    {

        public Task<PaginatedResult<ProductResultDto>> GetAllProductAsync(ProductParameters parameters);
        public Task<IEnumerable<BrandResultDto>> GetAllBrandAsync();
        public Task<IEnumerable<TypeResultDto>> GetAlltypeAsync();
        public Task<ProductResultDto> GetByIdProductAsync(int id);

    }
}
