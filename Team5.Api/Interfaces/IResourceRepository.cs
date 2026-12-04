using Team5.Api.Models;

namespace Team5.Api.Interfaces
{
    public interface IResourceRepository : IDisposable
    {
        IEnumerable<Resource> GetReservations();
        Resource GetReservationById(int resourceId);

        void CreateResource(Resource resource);
        void UpdateResource(Resource resource);
        void DeleteResource(int resourceId);

        void Save();
        }
    }

