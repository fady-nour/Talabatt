using AutoMapper;
using Domain.Contracts;
using Domain.Entities.BasketModule;
using Domain.Exceptions;
using Services.Abstraction.Contract;
using Shared.Dtos.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementation
{
    public class BasketServices(IBasketRepository _basketRepository,IMapper _mapper) : IBasketServices
    {
        public async Task<BasketDto> CreateOrUpdateBasketAsync(BasketDto basketDto)
        {
            var basket= _mapper.Map<CustomerBasket>(basketDto);
            var Createorupdatebasket =await _basketRepository.CraeteOrUpdateBasketAsync(basket);
            return Createorupdatebasket is null ? throw new Exception("Failed Create Or Update basket") :
                _mapper.Map<BasketDto>(basket);
           
        }

        public async Task<bool> DeleteBasketAsync(string id)
       => await _basketRepository.DeleteBasketAsync(id);

        public async Task<BasketDto> GetBasketAsync(string id)
        {
          var basket=await _basketRepository.GetBasketAsync(id);
            return basket is null?throw new BasketNotFoundException(id):
                _mapper.Map<BasketDto>(basket);
        }
    }
}
