using HRRS.Core.DTOs;
using HRRS.Core.Services;
using HRRS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HRRS.Infrastructure.Services;

public sealed class ProfileService(HrrsDbContext dbContext) : IProfileService
{
    public async Task<ProfileResponseDto?> GetAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        var person = await dbContext.People
            .AsNoTracking()
            .SingleOrDefaultAsync(
                p => p.PersonId == personId,
                cancellationToken);

        return person is null
            ? null
            : new ProfileResponseDto(
                person.PersonId,
                person.FullName,
                person.PhoneNumber,
                person.Email);
    }

    public async Task<ProfileResponseDto?> UpdateAsync(
        int personId,
        UpdateProfileDto request,
        CancellationToken cancellationToken = default)
    {
        var person = await dbContext.People
            .SingleOrDefaultAsync(
                p => p.PersonId == personId,
                cancellationToken);

        if (person is null)
            return null;

        var response = ProfileDetails.Update(person, request);
        await dbContext.SaveChangesAsync(cancellationToken);
        return response;
    }
}
