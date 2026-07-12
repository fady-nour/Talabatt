using Domain.Entities.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IBasketRepository
    {
        public Task<CustomerBasket?> CraeteOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLife=null);
        public Task<CustomerBasket?> GetBasketAsync(string id);
        public Task<bool> DeleteBasketAsync(string id);
    }
}
