using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Team5.Mvc.Models;

namespace Team5.Mvc.DAL.Interfaces
{
    public interface IServiceRepository : IDisposable
    {
        IEnumerable<Service> GetServices();
        
    }
}