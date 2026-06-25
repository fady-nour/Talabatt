using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contract;
using Shared;
using Shared.Dtos;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Conrollers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController(IServiceManager serviceManager) :ControllerBase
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
