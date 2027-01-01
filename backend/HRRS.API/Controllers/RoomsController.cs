using HRRS.Core.DTOs;
using HRRS.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRRS.API.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController(IRoomManagementService rooms) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<RoomResponseDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RoomResponseDto>>> GetRooms(
        CancellationToken cancellationToken) =>
        Ok(await rooms.GetRoomsAsync(cancellationToken));

    [HttpGet("{roomId:int}", Name = "GetRoom")]
    [ProducesResponseType<RoomResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoomResponseDto>> GetRoom(
        int roomId, CancellationToken cancellationToken)
    {
        var room = await rooms.GetRoomAsync(roomId, cancellationToken);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpPost]
    [ProducesResponseType<RoomResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoomResponseDto>> CreateRoom(
        CreateRoomRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var room = await rooms.CreateRoomAsync(request, cancellationToken);
            return CreatedAtRoute("GetRoom", new { roomId = room.RoomId }, room);
        }
        catch (KeyNotFoundException exception)
        {
            return Problem(statusCode: 404, title: "Room type not found",
                detail: exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return Problem(statusCode: 409, title: "Room conflict",
                detail: exception.Message);
        }
    }

    [HttpPut("{roomId:int}")]
    [ProducesResponseType<RoomResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoomResponseDto>> UpdateRoom(
        int roomId, UpdateRoomRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var room = await rooms.UpdateRoomAsync(
                roomId, request, cancellationToken);
            return room is null ? NotFound() : Ok(room);
        }
        catch (KeyNotFoundException exception)
        {
            return Problem(statusCode: 404, title: "Room type not found",
                detail: exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return Problem(statusCode: 409, title: "Room conflict",
                detail: exception.Message);
        }
    }
}
