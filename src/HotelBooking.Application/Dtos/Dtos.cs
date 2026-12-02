using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Dtos;

public record CreateRoomRequest(string Number, int Capacity, decimal PricePerNight);
public record RoomDto(Guid Id, string Number, int Capacity, decimal PricePerNight)
{
    public static RoomDto From(Room r) => new(r.Id, r.Number, r.Capacity, r.PricePerNight);
}

public record CreateBookingRequest(Guid RoomId, string GuestName, int Guests, DateOnly CheckIn, DateOnly CheckOut);
public record BookingDto(Guid Id, Guid RoomId, string GuestName, int Guests, DateOnly CheckIn, DateOnly CheckOut, decimal TotalPrice, string Status)
{
    public static BookingDto From(Booking b) =>
        new(b.Id, b.RoomId, b.GuestName, b.Guests, b.CheckIn, b.CheckOut, b.TotalPrice, b.Status.ToString());
}
