using HotelBooking.Application.Abstractions;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Tests;

public class FakeStore : IRoomRepository, IBookingRepository, IUnitOfWork
{
    public List<Room> Rooms { get; } = new();
    public List<Booking> Bookings { get; } = new();

    Task IRoomRepository.AddAsync(Room room, CancellationToken ct) { Rooms.Add(room); return Task.CompletedTask; }
    Task<Room?> IRoomRepository.GetByIdAsync(Guid id, CancellationToken ct) => Task.FromResult(Rooms.FirstOrDefault(r => r.Id == id));
    Task<IReadOnlyList<Room>> IRoomRepository.ListAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<Room>>(Rooms.ToList());
    Task<IReadOnlyList<Room>> IRoomRepository.ListAvailableAsync(DateOnly checkIn, DateOnly checkOut, int guests, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Room>>(Rooms.Where(r => r.Capacity >= guests &&
            !Bookings.Any(b => b.RoomId == r.Id && b.Status == BookingStatus.Confirmed && b.CheckIn < checkOut && b.CheckOut > checkIn)).ToList());

    Task IBookingRepository.AddAsync(Booking booking, CancellationToken ct) { Bookings.Add(booking); return Task.CompletedTask; }
    Task<Booking?> IBookingRepository.GetByIdAsync(Guid id, CancellationToken ct) => Task.FromResult(Bookings.FirstOrDefault(b => b.Id == id));
    Task<bool> IBookingRepository.HasOverlapAsync(Guid roomId, DateOnly checkIn, DateOnly checkOut, CancellationToken ct) =>
        Task.FromResult(Bookings.Any(b => b.RoomId == roomId && b.Status == BookingStatus.Confirmed && b.CheckIn < checkOut && b.CheckOut > checkIn));

    public Task SaveChangesAsync(CancellationToken ct = default) => Task.CompletedTask;
}
