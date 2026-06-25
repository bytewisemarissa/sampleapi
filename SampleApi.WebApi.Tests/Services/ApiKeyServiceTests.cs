using AwesomeAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using SampleApi.WebApi.Configuration;
using SampleApi.WebApi.Services;

namespace SampleApi.WebApi.Tests.Services;

public class ApiKeyServiceTests
{
    private static ApiKeyService BuildSut(params string[] keys) =>
        new(Options.Create(new AuthenticationOptions { ApiKeys = keys }), new Mock<ILogger<ApiKeyService>>().Object);

    [Fact]
    public void IsValid_WithNoKeysConfigured_ReturnsFalse()
    {
        var sut = BuildSut();
        sut.IsValid("any-key").Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithWrongKey_ReturnsFalse()
    {
        var sut = BuildSut("correct-key");
        sut.IsValid("wrong-key").Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithCorrectKey_ReturnsTrue()
    {
        var sut = BuildSut("correct-key");
        sut.IsValid("correct-key").Should().BeTrue();
    }

    [Fact]
    public void IsValid_WithMultipleKeys_ReturnsTrueForAny()
    {
        var sut = BuildSut("key-one", "key-two", "key-three");
        sut.IsValid("key-two").Should().BeTrue();
    }
}
