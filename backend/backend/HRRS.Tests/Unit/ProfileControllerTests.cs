using HRRS.API.Controllers;
using HRRS.Core.DTOs;
using HRRS.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HRRS.Tests.Unit;

public class ProfileControllerTests
{
    [Fact]
    public async Task GetProfileReturnsProfileWhenFound()
    {
        var expected = new ProfileResponseDto(
            7, "Ari Guest", "0912345678", "ari@example.com");
        var controller = new ProfileController(
            new StubProfileService { Profile = expected });

        var action = await controller.GetProfile(7, CancellationToken.None);

        Assert.Equal(
            expected,
            Assert.IsType<OkObjectResult>(action.Result).Value);
    }

    [Fact]
    public async Task GetProfileReturnsNotFoundWhenMissing()
    {
        var controller = new ProfileController(new StubProfileService());

        var action = await controller.GetProfile(7, CancellationToken.None);

        Assert.IsType<NotFoundResult>(action.Result);
    }

    [Fact]
    public async Task UpdateProfileReturnsUpdatedProfile()
    {
        var expected = new ProfileResponseDto(
            7, "Ari Guest", "0912345678", null);
        var service = new StubProfileService { Profile = expected };
        var controller = new ProfileController(service);
        var request = new UpdateProfileDto("Ari Guest", "0912345678");

        var action = await controller.UpdateProfile(
            7, request, CancellationToken.None);

        Assert.Equal(request, service.LastRequest);
        Assert.Equal(
            expected,
            Assert.IsType<OkObjectResult>(action.Result).Value);
    }

    [Fact]
    public async Task UpdateProfileReturnsNotFoundWhenMissing()
    {
        var controller = new ProfileController(new StubProfileService());

        var action = await controller.UpdateProfile(
            7,
            new UpdateProfileDto("Ari Guest", "0912345678"),
            CancellationToken.None);

        Assert.IsType<NotFoundResult>(action.Result);
    }

    [Fact]
    public async Task UpdateProfileReturnsBadRequestForInvalidInput()
    {
        var controller = new ProfileController(new StubProfileService
        {
            Exception = new ArgumentException("Invalid profile details.")
        });

        var action = await controller.UpdateProfile(
            7,
            new UpdateProfileDto("", "0912345678"),
            CancellationToken.None);

        var result = Assert.IsType<BadRequestObjectResult>(action.Result);
        Assert.Equal(
            StatusCodes.Status400BadRequest,
            Assert.IsType<ProblemDetails>(result.Value).Status);
    }

    private sealed class StubProfileService : IProfileService
    {
        public ProfileResponseDto? Profile { get; init; }
        public ArgumentException? Exception { get; init; }
        public UpdateProfileDto? LastRequest { get; private set; }

        public Task<ProfileResponseDto?> GetAsync(
            int personId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(Profile);

        public Task<ProfileResponseDto?> UpdateAsync(
            int personId,
            UpdateProfileDto request,
            CancellationToken cancellationToken = default)
        {
            LastRequest = request;

            if (Exception is not null)
                throw Exception;

            return Task.FromResult(Profile);
        }
    }
}
