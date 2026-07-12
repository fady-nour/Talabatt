using Domain.Entities.IdentityModule;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Services.Abstraction.Contract;
using Shared.Dtos.Commen;
using Shared.Dtos.IdentityModule;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementation
{
    public class AuthenticationService(UserManager<User> _userManager,IOptions<JwtOptions> _options) : IAuthenticationService
    {
        public async Task<ResultUserDto> LoginAsync(LoginDto loginDto)
        {
            var user =await _userManager.FindByEmailAsync(loginDto.Email);
            if (user is null)  throw new UnAuthorizedException();
            var result =await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!result) throw new UnAuthorizedException();
            return new ResultUserDto(user.DisplayName, await CreateTokenAsync(user), user.Email);

        }

        public async Task<ResultUserDto> RegisterAsync(RegisterDto registerDto)
        {
            var user = new User
            {
                DisplayName= registerDto.DisplayName,
                Email=registerDto.Email,
                UserName=registerDto.DisplayName,
                PhoneNumber=registerDto.PhoneNumber,

            };
            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                var error=result.Errors.Select(p => p.Description).ToList();
                throw new Domain.Exceptions.ValidationException(error);
            }
            return new ResultUserDto(user.DisplayName,await CreateTokenAsync(user),user.Email);
        }
         private async Task<string> CreateTokenAsync(User user)
        {
            var jwtoption = _options.Value;
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,user.DisplayName),
                new Claim(ClaimTypes.Email,user.Email)

            };
            var roles =await _userManager.GetRolesAsync(user);
            foreach (var role in roles) 
                claims.Add(new Claim(ClaimTypes.Role,role));
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtoption.SecretKey));
            var signcrd=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: jwtoption.Issuer,
                 audience: jwtoption.Audience,
                 claims: claims,
                   notBefore: DateTime.UtcNow,
                    expires: DateTime.UtcNow.AddDays(jwtoption.ExpirationsInDays),
    signingCredentials: signcrd
);
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
