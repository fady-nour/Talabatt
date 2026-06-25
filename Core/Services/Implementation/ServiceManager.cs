using AutoMapper;
using Domain.Contracts;
using Services.Abstraction.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementation
{
    public class ServiceManager(IUnitOfWork _unitOfWork,IMapper _mapper) : IServiceManager
    {
        private readonly Lazy<IProductServices>_productSrvice =new Lazy<IProductServices>(()=>new ProductServices(_unitOfWork,_mapper));
        public IProductServices ProductServices =>_productSrvice.Value;
    }
}
