namespace HotelBooking.Domain.Entities;

public enum BookingStatus { Confirmed = 1, Cancelled = 2 }

public class Booking
{
    private Booking() { } // EF Core

    public Guid Id { get; private set; }
    public Guid RoomId { get; private set; }
    public string GuestName { get; private set; } = string.Empty;
    public int Guests { get; private set; }
    public DateOnly CheckIn { get; private set; }
    public DateOnly CheckOut { get; private set; }
    public decimal TotalPrice { get; private set; }
    public BookingStatus Status { get; private set; }

    public static Booking Create(Room room, string guestName, int guests, DateOnly checkIn, DateOnly checkOut)
    {
        if (string.IsNullOrWhiteSpace(guestName)) throw new DomainException("Guest name is required.");
        if (checkOut <= checkIn) throw new DomainException("Check-out must be after check-in.");
        if (guests <= 0) throw new DomainException("At least one guest is required.");
        if (guests > room.Capacity) throw new DomainException($"Room {room.Number} sleeps at most {room.Capacity} guests.");

        var nights = checkOut.DayNumber - checkIn.DayNumber;
        return new Booking
        {
            Id = Guid.NewGuid(),
            RoomId = room.Id,
            GuestName = guestName.Trim(),
            Guests = guests,
            CheckIn = checkIn,
            CheckOut = checkOut,
            TotalPrice = nights * room.PricePerNight,
            Status = BookingStatus.Confirmed
        };
    }

    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled) throw new DomainException("Booking is already cancelled.");
        Status = BookingStatus.Cancelled;
    }
}
