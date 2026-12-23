namespace HRRS.Core.DTOs;

public record ProfileResponseDto(
    int PersonId,
    string FullName,
    string PhoneNumber,
    string? Email
);