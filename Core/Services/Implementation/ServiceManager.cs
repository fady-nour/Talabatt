using AutoMapper;
using Domain.Contracts;
using Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Services.Abstraction.Contract;
using Shared.Dtos.Commen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementation
{
    public class ServiceManager(IUnitOfWork _unitOfWork,IMapper _mapper,IBasketRepository _basketRepository,UserManager<User> _userManager
        ,IOptions<JwtOptions> _options) : IServiceManager
    {
        private readonly Lazy<IProductServices> _productSrvice =new Lazy<IProductServices>(()=>new ProductServices(_unitOfWork,_mapper));
        private readonly Lazy<IBasketServices>  _basketservice =new Lazy<IBasketServices>(()=>new BasketServices(_basketRepository, _mapper));
        private readonly Lazy<IAuthenticationService> _authenticationService = new Lazy<IAuthenticationService>(() => new AuthenticationService(_userManager, _options));
        public IProductServices ProductServices =>_productSrvice.Value;

        public IBasketServices BasketServices => _basketservice.Value;

        public IAuthenticationService AuthenticationService=>_authenticationService.Value;
    }
}
