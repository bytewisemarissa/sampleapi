using AwesomeAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using SampleApi.WebApi.Services;

namespace SampleApi.WebApi.Tests.Services;

public class OrganizationServiceTests
{
    private readonly OrganizationService _sut = new(new Mock<ILogger<OrganizationService>>().Object);

    [Fact]
    public void GetByApiKey_WithKnownKey_ReturnsOrganization()
    {
        var org = _sut.GetByApiKey("12345");
        org.Should().NotBeNull();
        org!.Name.Should().Be("Acme Corp");
    }

    [Fact]
    public void GetByApiKey_WithUnknownKey_ReturnsNull()
    {
        _sut.GetByApiKey("not-a-real-key").Should().BeNull();
    }

    [Theory]
    [InlineData("12345", "Acme Corp")]
    [InlineData("globex-api-key-456", "Globex")]
    [InlineData("initech-api-key-789", "Initech")]
    public void GetByApiKey_WithKnownKeys_ReturnsCorrectOrganization(string key, string expectedName)
    {
        _sut.GetByApiKey(key)!.Name.Should().Be(expectedName);
    }
}
