namespace SampleApi.WebApi.Models;

public class Organization
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string ApiKey { get; init; } = string.Empty;
}
