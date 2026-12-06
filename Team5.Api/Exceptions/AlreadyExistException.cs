using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Team5.Api.Exceptions
{
[Serializable]
public class AlreadyExistsException : Exception
{
    public AlreadyExistsException(string message) : base(message)
    {
    }
}
}