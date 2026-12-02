using HotelBooking.Application;
using HotelBooking.Application.Dtos;
using HotelBooking.Application.Services;
using HotelBooking.Domain;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Tests;

public class BookingServiceTests
{
    private static readonly DateOnly D1 = new(2027, 1, 10);

    private static (BookingService service, Room room) Arrange()
    {
        var store = new FakeStore();
        var room = new Room("101", capacity: 2, pricePerNight: 100m);
        store.Rooms.Add(room);
        return (new BookingService(store, store, store), room);
    }

    [Fact]
    public async Task Create_computes_total_price_from_nights()
    {
        var (service, room) = Arrange();
        var dto = await service.CreateAsync(new CreateBookingRequest(room.Id, "Ali", 2, D1, D1.AddDays(3)));
        Assert.Equal(300m, dto.TotalPrice);
        Assert.Equal("Confirmed", dto.Status);
    }

    [Fact]
    public async Task Create_rejects_overlapping_dates()
    {
        var (service, room) = Arrange();
        await service.CreateAsync(new CreateBookingRequest(room.Id, "Ali", 1, D1, D1.AddDays(3)));
        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(new CreateBookingRequest(room.Id, "Sara", 1, D1.AddDays(2), D1.AddDays(5))));
    }

    [Fact]
    public async Task Create_allows_back_to_back_stays()
    {
        var (service, room) = Arrange();
        await service.CreateAsync(new CreateBookingRequest(room.Id, "Ali", 1, D1, D1.AddDays(3)));
        var second = await service.CreateAsync(new CreateBookingRequest(room.Id, "Sara", 1, D1.AddDays(3), D1.AddDays(5)));
        Assert.Equal(200m, second.TotalPrice);
    }

    [Fact]
    public async Task Create_rejects_too_many_guests()
    {
        var (service, room) = Arrange();
        await Assert.ThrowsAsync<DomainException>(() =>
            service.CreateAsync(new CreateBookingRequest(room.Id, "Ali", 3, D1, D1.AddDays(1))));
    }

    [Fact]
    public async Task Create_rejects_invalid_date_range()
    {
        var (service, room) = Arrange();
        await Assert.ThrowsAsync<DomainException>(() =>
            service.CreateAsync(new CreateBookingRequest(room.Id, "Ali", 1, D1, D1)));
    }

    [Fact]
    public async Task Create_throws_not_found_for_unknown_room()
    {
        var (service, _) = Arrange();
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.CreateAsync(new CreateBookingRequest(Guid.NewGuid(), "Ali", 1, D1, D1.AddDays(1))));
    }

    [Fact]
    public async Task Cancel_frees_the_room_for_new_bookings()
    {
        var (service, room) = Arrange();
        var first = await service.CreateAsync(new CreateBookingRequest(room.Id, "Ali", 1, D1, D1.AddDays(3)));
        await service.CancelAsync(first.Id);
        var again = await service.CreateAsync(new CreateBookingRequest(room.Id, "Sara", 1, D1, D1.AddDays(3)));
        Assert.Equal("Confirmed", again.Status);
    }

    [Fact]
    public async Task Cancel_twice_is_rejected()
    {
        var (service, room) = Arrange();
        var b = await service.CreateAsync(new CreateBookingRequest(room.Id, "Ali", 1, D1, D1.AddDays(1)));
        await service.CancelAsync(b.Id);
        await Assert.ThrowsAsync<DomainException>(() => service.CancelAsync(b.Id));
    }
}
