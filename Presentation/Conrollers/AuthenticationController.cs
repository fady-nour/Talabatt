using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contract;
using Shared.Dtos.IdentityModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Conrollers
{
    public   class AuthenticationController(IServiceManager _serviceManager) :ApiController
    {
        [HttpPost("Login")]
        public async Task<ActionResult<ResultUserDto>> LoginAsync(LoginDto loginDto)
        =>await _serviceManager.AuthenticationService.LoginAsync(loginDto);
        [HttpPost("Register")]
        public async Task<ActionResult<ResultUserDto>> RegisterAsync(RegisterDto registerDto)
            =>await _serviceManager.AuthenticationService.RegisterAsync(registerDto);
        
    }
}
