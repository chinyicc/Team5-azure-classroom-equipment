using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Team5.Api.Enums;
using Team5.Api.Exceptions;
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

    public IEnumerable<Resource> GetResources()
    {
      return context.Resources.ToList();
    }

    public Resource GetResourceById(int resourceId)
    {
      return context.Find<Resource>(resourceId) ?? throw new NotFoundException(
            $"Resource with ID {resourceId} was not found."); ;
    }

    public void Save()
    {
      context.SaveChanges();
    }

    public void CreateResource(Resource resource)
    {
      if (resource == null)
      {
        throw new InvalidDataException("Resource cannot be null.");
      }

      if (string.IsNullOrWhiteSpace(resource.Name))
      {
        throw new InvalidDataException("Resource name is required.");
      }

      if (string.IsNullOrWhiteSpace(resource.Description))
      {
        throw new InvalidDataException("Resource description is required.");
      }
      context.Add(resource);

    }

    public void UpdateResource(Resource resource)
    {
      if (resource == null)
      {
        throw new InvalidDataException("Resource cannot be null.");
      }

      if (!context.Resources.Any(r => r.Id == resource.Id))
      {
        throw new NotFoundException($"Resource with ID {resource.Id} was not found.");
      }
      context.Entry(resource).State = EntityState.Modified;
    }

    public void DeleteResource(int resourceId)
    {
        if (!context.Resources.Any(r => r.Id == resourceId))
      {
        throw new NotFoundException($"Resource with ID {resourceId} was not found.");
      }
  
      Resource res = context.Resources.Find(resourceId) ?? throw new NotFoundException(
            $"Resource with ID {resourceId} was not found."); ;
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