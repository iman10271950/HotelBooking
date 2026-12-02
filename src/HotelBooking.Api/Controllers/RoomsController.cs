using HotelBooking.Application.Dtos;
using HotelBooking.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController(RoomService rooms) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create(CreateRoomRequest request, CancellationToken ct)
    {
        var room = await rooms.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = room.Id }, room);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoomDto>> Get(Guid id, CancellationToken ct) => await rooms.GetAsync(id, ct);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoomDto>>> List(CancellationToken ct) =>
        Ok(await rooms.ListAsync(ct));

    /// <summary>Rooms free for the whole stay that can sleep the given number of guests.</summary>
    [HttpGet("available")]
    public async Task<ActionResult<IReadOnlyList<RoomDto>>> Available(
        [FromQuery] DateOnly checkIn, [FromQuery] DateOnly checkOut, [FromQuery] int guests = 1, CancellationToken ct = default) =>
        Ok(await rooms.ListAvailableAsync(checkIn, checkOut, guests, ct));
}
