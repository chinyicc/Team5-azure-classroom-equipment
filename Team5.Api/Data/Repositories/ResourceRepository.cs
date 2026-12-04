using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Team5.Api.Enums;
using Team5.Api.Interfaces;
using Team5.Api.Models;
namespace Team5.Api.Data.Repositories
{
  public class ResourceRepository : IResourceRepository, IDisposable
  {
    private ApplicationDbContext context;

    public ResourceRepository(ApplicationDbContext context)
    {
        this.context = context;
    }

    public IEnumerable<Resource> GetReservations()
    {
      return context.Resources.ToList();
    }

    public Resource GetReservationById(int resourceId)
    {
      return context.Find<Resource>(resourceId) ?? throw new Exception("Resource Not Found");
    }

    public void Save()
    {
      context.SaveChanges();
    }

    public void CreateResource(Resource resource)
    {
      context.Add(resource);
    }

    public void UpdateResource(Resource resource)
    {
      context.Entry(resource).State = EntityState.Modified;
    }

    public void DeleteResource(int resourceId)
    {
      Resource res = context.Resources.Find(resourceId) ?? throw new Exception("Reservation not found");
      context.Remove(res);
    }
    private bool disposed = false;

    protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

  }
}