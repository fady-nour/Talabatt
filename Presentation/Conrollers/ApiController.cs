using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos;
using Shared.Modelerror;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Conrollers
{
    [ApiController]
    [Route("api/[controller]")]


    [ProducesResponseType(typeof(ProductResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Errordetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Errordetails), StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
    public class ApiController :ControllerBase 
    {
    }
}
