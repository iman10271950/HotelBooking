using HotelBooking.Application.Abstractions;
using HotelBooking.Application.Dtos;
using HotelBooking.Domain;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Services;

public class RoomService(IRoomRepository rooms, IUnitOfWork uow)
{
    public async Task<RoomDto> CreateAsync(CreateRoomRequest request, CancellationToken ct = default)
    {
        var room = new Room(request.Number, request.Capacity, request.PricePerNight);
        await rooms.AddAsync(room, ct);
        await uow.SaveChangesAsync(ct);
        return RoomDto.From(room);
    }

    public async Task<RoomDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var room = await rooms.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Room {id} not found.");
        return RoomDto.From(room);
    }

    public async Task<IReadOnlyList<RoomDto>> ListAsync(CancellationToken ct = default) =>
        (await rooms.ListAsync(ct)).Select(RoomDto.From).ToList();

    public async Task<IReadOnlyList<RoomDto>> ListAvailableAsync(DateOnly checkIn, DateOnly checkOut, int guests, CancellationToken ct = default)
    {
        if (checkOut <= checkIn) throw new DomainException("Check-out must be after check-in.");
        return (await rooms.ListAvailableAsync(checkIn, checkOut, guests, ct)).Select(RoomDto.From).ToList();
    }
}
