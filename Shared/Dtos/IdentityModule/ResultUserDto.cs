using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.IdentityModule
{
    public record ResultUserDto(string DisplayName,string Token,string  Email);
    
    
}
