using SampleApi.WebApi.Models;

namespace SampleApi.WebApi.Services.Interfaces;

public interface IOrganizationService
{
    Organization? GetByApiKey(string apiKey);
}
