using Microsoft.Extensions.Logging;
using SampleApi.Library.Services.Interfaces;

namespace SampleApi.Library.Services;

public class MathService(ILogger<MathService> logger) : IMathService
{
    public int Add(int a, int b)
    {
        var result = a + b;
        logger.LogInformation("Add({A}, {B}) = {Result}", a, b, result);
        return result;
    }

    public int Subtract(int a, int b)
    {
        var result = a - b;
        logger.LogInformation("Subtract({A}, {B}) = {Result}", a, b, result);
        return result;
    }

    public int Multiply(int a, int b)
    {
        var result = a * b;
        logger.LogInformation("Multiply({A}, {B}) = {Result}", a, b, result);
        return result;
    }
}
