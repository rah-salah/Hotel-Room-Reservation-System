using HRRS.Core.DTOs;

namespace HRRS.Core.Services;

public interface IProfileService
{
    Task<ProfileResponseDto?> GetAsync(
        int personId,
        CancellationToken cancellationToken = default);

    Task<ProfileResponseDto?> UpdateAsync(
        int personId,
        UpdateProfileDto request,
        CancellationToken cancellationToken = default);
}
