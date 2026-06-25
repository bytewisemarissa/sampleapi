using Microsoft.Extensions.Options;
using SampleApi.WebApi.Configuration;
using SampleApi.WebApi.Services.Interfaces;

namespace SampleApi.WebApi.Services;

public class ApiKeyService(IOptions<AuthenticationOptions> options, ILogger<ApiKeyService> logger) : IApiKeyService
{
    private readonly AuthenticationOptions _options = options.Value;

    public bool IsValid(string apiKey)
    {
        var isValid = _options.ApiKeys.Contains(apiKey);

        if (isValid)
            logger.LogDebug("API key validated successfully");
        else
            logger.LogDebug("API key validation failed — key not recognised");

        return isValid;
    }
}
