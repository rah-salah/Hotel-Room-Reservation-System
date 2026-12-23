using HRRS.Core.DTOs;
using HRRS.Core.Entities;
using HRRS.Core.Services;
using Xunit;

namespace HRRS.Tests.Unit;

public class ProfileDetailsTests
{
    [Fact]
    public void UpdateChangesNameAndPhone()
    {
        var person = new Person
        {
            PersonId = 1,
            FullName = "Old Name",
            PhoneNumber = "0911111111"
        };

        var result = ProfileDetails.Update(
            person,
            new UpdateProfileDto("New Name", "0922222222")
        );

        Assert.Equal("New Name", result.FullName);
        Assert.Equal("0922222222", person.PhoneNumber);
    }

    [Fact]
    public void InvalidPhoneLeavesProfileUnchanged()
    {
        var person = new Person
        {
            FullName = "Old Name",
            PhoneNumber = "0911111111"
        };

        Assert.Throws<ArgumentException>(() =>
            ProfileDetails.Update(
                person,
                new UpdateProfileDto("New Name", "")
            ));

        Assert.Equal("Old Name", person.FullName);
    }
}