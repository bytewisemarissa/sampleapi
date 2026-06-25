using SampleApi.WebApi.Models;
using SampleApi.WebApi.Services.Interfaces;

namespace SampleApi.WebApi.Services;

public class OrganizationService(ILogger<OrganizationService> logger) : IOrganizationService
{
    private static readonly IReadOnlyList<Organization> Organizations =
    [
        new Organization { Id = 1, Name = "Acme Corp", ApiKey = "12345" },
        new Organization { Id = 2, Name = "Globex", ApiKey = "globex-api-key-456" },
        new Organization { Id = 3, Name = "Initech", ApiKey = "initech-api-key-789" }
    ];

    public Organization? GetByApiKey(string apiKey)
    {
        logger.LogInformation("Looking up organization by API key");

        var org = Organizations.FirstOrDefault(o => o.ApiKey == apiKey);

        if (org is null)
            logger.LogWarning("No organization found for provided API key");
        else
            logger.LogInformation("Resolved organization {Name}", org.Name);

        return org;
    }
}
