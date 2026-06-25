using AwesomeAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using SampleApi.WebApi.Attributes;
using SampleApi.WebApi.Extensions;
using SampleApi.WebApi.Middleware;
using SampleApi.WebApi.Models;
using SampleApi.WebApi.Services.Interfaces;

namespace SampleApi.WebApi.Tests.Middleware;

public class AuthenticationMiddlewareTests
{
    private readonly Mock<IApiKeyService> _apiKeyService = new();
    private readonly Mock<IOrganizationService> _organizationService = new();

    private AuthenticationMiddleware BuildSut() =>
        new(_apiKeyService.Object, _organizationService.Object, new Mock<ILogger<AuthenticationMiddleware>>().Object);

    private static DefaultHttpContext ContextWithEndpoint(bool requiresApiKey)
    {
        var metadata = requiresApiKey
            ? new EndpointMetadataCollection(new RequireApiKeyAttribute())
            : EndpointMetadataCollection.Empty;

        var context = new DefaultHttpContext();
        context.SetEndpoint(new Endpoint(null, metadata, "Test"));
        return context;
    }

    [Fact]
    public async Task InvokeAsync_WhenEndpointDoesNotRequireApiKey_CallsNext()
    {
        var context = ContextWithEndpoint(requiresApiKey: false);
        var nextCalled = false;

        await BuildSut().InvokeAsync(context, _ => { nextCalled = true; return Task.CompletedTask; });

        nextCalled.Should().BeTrue();
    }

    [Fact]
    public async Task InvokeAsync_WhenApiKeyHeaderMissing_Returns401()
    {
        var context = ContextWithEndpoint(requiresApiKey: true);

        await BuildSut().InvokeAsync(context, _ => Task.CompletedTask);

        context.Response.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
    }

    [Fact]
    public async Task InvokeAsync_WhenApiKeyInvalid_Returns401()
    {
        _apiKeyService.Setup(s => s.IsValid(It.IsAny<string>())).Returns(false);

        var context = ContextWithEndpoint(requiresApiKey: true);
        context.Request.Headers[Constants.Headers.ApiKey] = "bad-key";

        await BuildSut().InvokeAsync(context, _ => Task.CompletedTask);

        context.Response.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
    }

    [Fact]
    public async Task InvokeAsync_WhenKeyValidButNoOrganization_Returns401()
    {
        _apiKeyService.Setup(s => s.IsValid(It.IsAny<string>())).Returns(true);
        _organizationService.Setup(s => s.GetByApiKey(It.IsAny<string>())).Returns((Organization?)null);

        var context = ContextWithEndpoint(requiresApiKey: true);
        context.Request.Headers[Constants.Headers.ApiKey] = "valid-key";

        await BuildSut().InvokeAsync(context, _ => Task.CompletedTask);

        context.Response.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
    }

    [Fact]
    public async Task InvokeAsync_WhenKeyValid_SetsOrganizationInContextAndCallsNext()
    {
        var org = new Organization { Id = 1, Name = "Acme Corp", ApiKey = "valid-key" };
        _apiKeyService.Setup(s => s.IsValid("valid-key")).Returns(true);
        _organizationService.Setup(s => s.GetByApiKey("valid-key")).Returns(org);

        var context = ContextWithEndpoint(requiresApiKey: true);
        context.Request.Headers[Constants.Headers.ApiKey] = "valid-key";
        var nextCalled = false;

        await BuildSut().InvokeAsync(context, _ => { nextCalled = true; return Task.CompletedTask; });

        nextCalled.Should().BeTrue();
        context.Organization().Should().Be(org);
    }
}
