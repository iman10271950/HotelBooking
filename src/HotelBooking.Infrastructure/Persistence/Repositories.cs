using HotelBooking.Application.Abstractions;
using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence;

public class RoomRepository(AppDbContext db) : IRoomRepository
{
    public async Task AddAsync(Room room, CancellationToken ct = default) => await db.Rooms.AddAsync(room, ct);

    public Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Rooms.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<Room>> ListAsync(CancellationToken ct = default) =>
        await db.Rooms.AsNoTracking().OrderBy(r => r.Number).ToListAsync(ct);

    public async Task<IReadOnlyList<Room>> ListAvailableAsync(DateOnly checkIn, DateOnly checkOut, int guests, CancellationToken ct = default) =>
        await db.Rooms.AsNoTracking()
            .Where(r => r.Capacity >= guests)
            .Where(r => !db.Bookings.Any(b =>
                b.RoomId == r.Id &&
                b.Status == BookingStatus.Confirmed &&
                b.CheckIn < checkOut && b.CheckOut > checkIn))
            .OrderBy(r => r.Number)
            .ToListAsync(ct);
}

public class BookingRepository(AppDbContext db) : IBookingRepository
{
    public async Task AddAsync(Booking booking, CancellationToken ct = default) => await db.Bookings.AddAsync(booking, ct);

    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);

    public Task<bool> HasOverlapAsync(Guid roomId, DateOnly checkIn, DateOnly checkOut, CancellationToken ct = default) =>
        db.Bookings.AnyAsync(b =>
            b.RoomId == roomId &&
            b.Status == BookingStatus.Confirmed &&
            b.CheckIn < checkOut && b.CheckOut > checkIn, ct);
}
