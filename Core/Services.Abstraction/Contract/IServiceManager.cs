using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contract
{
    public interface IServiceManager
    {
        public  IProductServices ProductServices { get; }
        public  IBasketServices BasketServices { get; }
         public IAuthenticationService AuthenticationService { get; }

    }
}
