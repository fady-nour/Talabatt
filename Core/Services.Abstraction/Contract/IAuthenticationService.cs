using Shared.Dtos.IdentityModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contract
{
    public interface IAuthenticationService
    {
        public Task<ResultUserDto> LoginAsync(LoginDto loginDto);
        public Task<ResultUserDto> RegisterAsync(RegisterDto registerDto);

    }
}
