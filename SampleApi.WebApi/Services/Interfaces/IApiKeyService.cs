namespace SampleApi.WebApi.Services.Interfaces;

public interface IApiKeyService
{
    bool IsValid(string apiKey);
}
