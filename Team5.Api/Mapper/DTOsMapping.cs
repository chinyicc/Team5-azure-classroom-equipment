using Team5.Api.DTOs;
using Team5.Api.Models;

namespace Team5.Api.Mapper
{
    public static class DTOsMapping
    {

        //Resources

        public static ResourceDto ToDto(this Resource resource) => new ResourceDto
        {
            Id = resource.Id,
            Name = resource.Name,
            Description = resource.Description,
            Type = resource.Type,
            Capacity = resource.Capacity,
            Specifications = resource.Specifications,
            Status = resource.Status
        };

        public static Resource ToEntity(this CreateResourceDto dto) => new Resource
        {
            Name = dto.Name,
            Description = dto.Description,
            Type = dto.Type!.Value,
            Capacity = dto.Capacity,
            Specifications = dto.Specifications,
            Status = dto.Status
        };

        public static Resource ToEntity(this UpdateResourceDto dto) => new Resource
        {
            Name = dto.Name,
            Description = dto.Description,
            Type = dto.Type!.Value,
            Capacity = dto.Capacity,
            Specifications = dto.Specifications
        };

        //Reservations

        public static ReservationDto ToDto(this Reservation reservation) => new ReservationDto
        {
            Id = reservation.Id,
            ResourceId = reservation.ResourceId,
            ResourceName = reservation.Resource?.Name,
            UserId = reservation.UserId,
            StartTime = reservation.StartTime,
            EndTime = reservation.EndTime,
            Status = reservation.Status,
            CreatedAt = reservation.CreatedAt,
            CancelledAt = reservation.CancelledAt,
            ReturnedAt = reservation.ReturnedAt
        };

        public static Reservation ToEntity(this CreateReservationDto dto, string userId) => new Reservation
        {
            ResourceId = dto.ResourceId,
            UserId = userId,
            StartTime = dto.StartTime!.Value.UtcDateTime,
            EndTime = dto.EndTime!.Value.UtcDateTime
        };

        public static Reservation ToEntity(this UpdateReservationDto dto, string userId) => new Reservation
        {
            ResourceId = dto.ResourceId,
            UserId = userId,
            StartTime = dto.StartTime!.Value.UtcDateTime,
            EndTime = dto.EndTime!.Value.UtcDateTime
        };
    }
}
