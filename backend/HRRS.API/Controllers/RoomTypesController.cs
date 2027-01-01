using HRRS.Core.DTOs;
using HRRS.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRRS.API.Controllers;

[ApiController]
[Route("api/room-types")]
public class RoomTypesController(IRoomManagementService rooms) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<RoomTypeResponseDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RoomTypeResponseDto>>> GetRoomTypes(
        CancellationToken cancellationToken) =>
        Ok(await rooms.GetRoomTypesAsync(cancellationToken));

    [HttpGet("{roomTypeId:int}", Name = "GetRoomType")]
    [ProducesResponseType<RoomTypeResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoomTypeResponseDto>> GetRoomType(
        int roomTypeId, CancellationToken cancellationToken)
    {
        var roomType = await rooms.GetRoomTypeAsync(
            roomTypeId, cancellationToken);
        return roomType is null ? NotFound() : Ok(roomType);
    }

    [HttpPost]
    [ProducesResponseType<RoomTypeResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoomTypeResponseDto>> CreateRoomType(
        CreateRoomTypeRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var roomType = await rooms.CreateRoomTypeAsync(
                request, cancellationToken);
            return CreatedAtRoute(
                "GetRoomType",
                new { roomTypeId = roomType.RoomTypeId },
                roomType);
        }
        catch (InvalidOperationException exception)
        {
            return Problem(statusCode: 409, title: "Room type conflict",
                detail: exception.Message);
        }
    }

    [HttpPut("{roomTypeId:int}")]
    [ProducesResponseType<RoomTypeResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoomTypeResponseDto>> UpdateRoomType(
        int roomTypeId,
        UpdateRoomTypeRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var roomType = await rooms.UpdateRoomTypeAsync(
                roomTypeId, request, cancellationToken);
            return roomType is null ? NotFound() : Ok(roomType);
        }
        catch (InvalidOperationException exception)
        {
            return Problem(statusCode: 409, title: "Room type conflict",
                detail: exception.Message);
        }
    }
}
