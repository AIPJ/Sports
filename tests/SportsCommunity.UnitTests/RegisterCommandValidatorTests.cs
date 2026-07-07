using FluentAssertions;
using SportsCommunity.Application.Features.Auth.Commands.Register;

namespace SportsCommunity.UnitTests;

public class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new();

    [Fact]
    public void Should_Fail_When_Email_Invalid()
    {
        var result = _validator.Validate(new RegisterCommand(
            "not-an-email", "Password123!", "John", "Doe", null));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RegisterCommand.Email));
    }

    [Fact]
    public void Should_Pass_When_Valid()
    {
        var result = _validator.Validate(new RegisterCommand(
            "user@example.com", "Password123!", "John", "Doe", "+911234567890"));
        result.IsValid.Should().BeTrue();
    }
}
