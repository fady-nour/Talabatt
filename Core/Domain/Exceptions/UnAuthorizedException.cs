using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public sealed class UnAuthorizedException:Exception
    {
        public UnAuthorizedException(string message =$"Email Or Password Invalid"):base(message) { }
    }
}
