using HRRS.Core.DTOs;
using HRRS.Core.Entities;

namespace HRRS.Core.Services;

public static class ProfileDetails
{
    public static ProfileResponseDto Update(
        Person person,
        UpdateProfileDto request)
    {
        var name = request.FullName?.Trim();
        var phone = request.PhoneNumber?.Trim();

        if (string.IsNullOrWhiteSpace(name) || name.Length > 150)
            throw new ArgumentException(
                "Full name must contain 1 to 150 characters.");

        if (string.IsNullOrWhiteSpace(phone) || phone.Length > 20)
            throw new ArgumentException(
                "Phone number must contain 1 to 20 characters.");

        person.FullName = name;
        person.PhoneNumber = phone;

        return new ProfileResponseDto(
            person.PersonId,
            person.FullName,
            person.PhoneNumber,
            person.Email
        );
    }
}