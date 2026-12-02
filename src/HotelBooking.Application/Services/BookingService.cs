using HotelBooking.Application.Abstractions;
using HotelBooking.Application.Dtos;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Services;

public class BookingService(IRoomRepository rooms, IBookingRepository bookings, IUnitOfWork uow)
{
    public async Task<BookingDto> CreateAsync(CreateBookingRequest request, CancellationToken ct = default)
    {
        var room = await rooms.GetByIdAsync(request.RoomId, ct)
                   ?? throw new NotFoundException($"Room {request.RoomId} not found.");

        // Domain validates dates and guest count, and computes the price.
        var booking = Booking.Create(room, request.GuestName, request.Guests, request.CheckIn, request.CheckOut);

        if (await bookings.HasOverlapAsync(room.Id, booking.CheckIn, booking.CheckOut, ct))
            throw new ConflictException("The room is already booked for the selected dates.");

        await bookings.AddAsync(booking, ct);
        await uow.SaveChangesAsync(ct);
        return BookingDto.From(booking);
    }

    public async Task<BookingDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var booking = await bookings.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Booking {id} not found.");
        return BookingDto.From(booking);
    }

    public async Task<BookingDto> CancelAsync(Guid id, CancellationToken ct = default)
    {
        var booking = await bookings.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Booking {id} not found.");
        booking.Cancel();
        await uow.SaveChangesAsync(ct);
        return BookingDto.From(booking);
    }
}
