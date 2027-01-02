using HRRS.Core.DTOs;

namespace HRRS.Core.Interfaces;

public interface IProfileService
{
    Task<ProfileResponseDto?> GetProfileAsync(
        int personId,
        CancellationToken cancellationToken = default);

    Task<ProfileResponseDto> UpdateProfileAsync(
        int personId,
        UpdateProfileDto request,
        CancellationToken cancellationToken = default);
}
