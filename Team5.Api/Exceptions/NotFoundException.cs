using System;
using System.Data;
namespace Team5.Api.Exceptions
{
using System.Data;

[Serializable]
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

}
