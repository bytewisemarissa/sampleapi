using Microsoft.Extensions.DependencyInjection;
using SampleApi.Library.Services;
using SampleApi.Library.Services.Interfaces;

namespace SampleApi.Library;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSampleApiLibrary(this IServiceCollection services)
    {
        services.AddScoped<IMathService, MathService>();
        return services;
    }

    public static IServiceCollection AddWeirdSampleApiLibrary(this IServiceCollection services)
    {
        services.AddScoped<IMathService, WeirdMathService>();
        return services;
    }
}
