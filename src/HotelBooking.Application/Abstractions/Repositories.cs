using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Abstractions;

public interface IRoomRepository
{
    Task AddAsync(Room room, CancellationToken ct = default);
    Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Room>> ListAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Room>> ListAvailableAsync(DateOnly checkIn, DateOnly checkOut, int guests, CancellationToken ct = default);
}

public interface IBookingRepository
{
    Task AddAsync(Booking booking, CancellationToken ct = default);
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> HasOverlapAsync(Guid roomId, DateOnly checkIn, DateOnly checkOut, CancellationToken ct = default);
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct = default);
}
