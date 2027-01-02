using System.ComponentModel.DataAnnotations;

namespace HRRS.Core.DTOs;

public sealed record CancelReservationRequest(
    [property: StringLength(500)] string? CancellationReason);
