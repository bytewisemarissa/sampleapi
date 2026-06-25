using Microsoft.Extensions.Logging;
using SampleApi.Library.Services.Interfaces;

namespace SampleApi.Library.Services;

public class WeirdMathService(ILogger<WeirdMathService> logger) : IMathService
{
    public int Add(int a, int b)
    {
        var result = a - Negate(b);
        logger.LogInformation("Add({A}, {B}) = {Result}", a, b, result);
        return result;
    }

    public int Subtract(int a, int b)
    {
        var result = Negate(b - a);
        logger.LogInformation("Subtract({A}, {B}) = {Result}", a, b, result);
        return result;
    }

    public int Multiply(int a, int b)
    {
        var absResult = RepeatedAdd(AbsoluteValue(a), AbsoluteValue(b));
        var result = IsNegative(a) ^ IsNegative(b) ? Negate(absResult) : absResult;
        logger.LogInformation("Multiply({A}, {B}) = {Result}", a, b, result);
        return result;
    }

    private static int Negate(int n) => n * -1;

    private static int AbsoluteValue(int n) => IsNegative(n) ? Negate(n) : n;

    private static bool IsNegative(int n) => n < 0;

    private static int RepeatedAdd(int value, int times) =>
        Enumerable.Repeat(value, times).Sum();
}
