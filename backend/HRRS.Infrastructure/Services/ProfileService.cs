using HRRS.Core.DTOs;
using HRRS.Core.Interfaces;
using HRRS.Core.Services;
using HRRS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HRRS.Infrastructure.Services;

public class ProfileService : IProfileService
{
    private readonly HRRSDbContext _context;

    public ProfileService(HRRSDbContext context)
    {
        _context = context;
    }

    public async Task<ProfileResponseDto?> GetProfileAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        var person = await _context.People
            .AsNoTracking()
            .SingleOrDefaultAsync(
                p => p.PersonId == personId,
                cancellationToken);

        if (person is null)
            return null;

        return new ProfileResponseDto(
            person.PersonId,
            person.FullName,
            person.PhoneNumber,
            person.Email);
    }

    public async Task<ProfileResponseDto> UpdateProfileAsync(
        int personId,
        UpdateProfileDto request,
        CancellationToken cancellationToken = default)
    {
        var person = await _context.People
            .SingleOrDefaultAsync(
                p => p.PersonId == personId,
                cancellationToken);

        if (person is null)
            throw new KeyNotFoundException("Profile was not found.");

        var response = ProfileDetails.Update(person, request);

        await _context.SaveChangesAsync(cancellationToken);

        return response;
    }
}
