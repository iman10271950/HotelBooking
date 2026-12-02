namespace HotelBooking.Domain.Entities;

public class Room
{
    private Room() { } // EF Core

    public Room(string number, int capacity, decimal pricePerNight)
    {
        if (string.IsNullOrWhiteSpace(number)) throw new DomainException("Room number is required.");
        if (capacity <= 0) throw new DomainException("Capacity must be greater than zero.");
        if (pricePerNight <= 0) throw new DomainException("Price per night must be greater than zero.");

        Id = Guid.NewGuid();
        Number = number.Trim();
        Capacity = capacity;
        PricePerNight = pricePerNight;
    }

    public Guid Id { get; private set; }
    public string Number { get; private set; } = string.Empty;
    public int Capacity { get; private set; }
    public decimal PricePerNight { get; private set; }
}
