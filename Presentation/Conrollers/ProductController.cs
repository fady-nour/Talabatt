using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contract;
using Shared;
using Shared.Dtos;
using Shared.Enums;
using Shared.Modelerror;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Conrollers
{
  
    public class ProductController(IServiceManager serviceManager) :ApiController
    {
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<ProductResultDto>>> GetAllProductsAsync([FromQuery]ProductParameters parameters)
        => Ok(await serviceManager.ProductServices.GetAllProductAsync(parameters) );
        [HttpGet("Brands")]
        public async Task<ActionResult<IEnumerable<BrandResultDto>>> GetAllBeandsAsync()
            => Ok(await serviceManager.ProductServices.GetAllBrandAsync());
        [HttpGet("Types")]
        public async Task<ActionResult<IEnumerable<TypeResultDto>>> GetAllTypesAsync()
            => Ok(await serviceManager.ProductServices.GetAlltypeAsync());
        
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResultDto>> GetProductsByIdAsync(int id)
            =>Ok(await serviceManager.ProductServices.GetByIdProductAsync(id));

        
    }
}
