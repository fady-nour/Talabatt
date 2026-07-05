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
        [ProducesResponseType(typeof(ProductResultDto),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Errordetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Errordetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResultDto>> GetProductsByIdAsync(int id)
            =>Ok(await serviceManager.ProductServices.GetByIdProductAsync(id));

        
    }
}
