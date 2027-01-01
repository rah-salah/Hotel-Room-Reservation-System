using HRRS.Core.DTOs;
using HRRS.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRRS.API.Controllers;

[ApiController]
[Route("api/people/{personId:int}/profile")]
public class ProfileController(IProfileService profileService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ProfileResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProfileResponseDto>> GetProfile(
        int personId,
        CancellationToken cancellationToken)
    {
        var profile = await profileService.GetAsync(
            personId,
            cancellationToken);

        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPut]
    [ProducesResponseType<ProfileResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProfileResponseDto>> UpdateProfile(
        int personId,
        UpdateProfileDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var profile = await profileService.UpdateAsync(
                personId,
                request,
                cancellationToken);
 return profile is null ? NotFound() : Ok(profile);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid profile details",
                Detail = exception.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }
}
