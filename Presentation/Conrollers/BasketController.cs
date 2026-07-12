using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contract;
using Shared.Dtos.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Conrollers
{
    [Authorize]
    public class BasketController(IServiceManager serviceManager) :ApiController
    {
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasketAsync(string id)
       => Ok(await serviceManager.BasketServices.GetBasketAsync(id));
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket)
            => Ok(await serviceManager.BasketServices.CreateOrUpdateBasketAsync(basket));
        [HttpDelete]
        public async Task<ActionResult> DeleteBasketAsync(string id)
        {
            await serviceManager.BasketServices.DeleteBasketAsync(id);
            return NoContent();
        }

    }
}
