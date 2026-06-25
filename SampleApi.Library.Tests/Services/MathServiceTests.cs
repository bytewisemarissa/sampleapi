using AwesomeAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using SampleApi.Library.Services;
using SampleApi.Library.Services.Interfaces;

namespace SampleApi.Library.Tests.Services;

public class MathServiceTests
{
    private readonly IMathService _sut = new MathService(new Mock<ILogger<MathService>>().Object);
    // private readonly IMathService _sut = new WeirdMathService(new Mock<ILogger<WeirdMathService>>().Object);

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-1, 1, 0)]
    [InlineData(-4, -6, -10)]
    [InlineData(0, 0, 0)]
    public void Add_ShouldReturnCorrectSum(int a, int b, int expected)
    {
        _sut.Add(a, b).Should().Be(expected);
    }

    [Theory]
    [InlineData(10, 3, 7)]
    [InlineData(0, 5, -5)]
    [InlineData(-2, -2, 0)]
    [InlineData(0, 0, 0)]
    public void Subtract_ShouldReturnCorrectDifference(int a, int b, int expected)
    {
        _sut.Subtract(a, b).Should().Be(expected);
    }

    [Theory]
    [InlineData(3, 4, 12)]
    [InlineData(-3, 4, -12)]
    [InlineData(-3, -4, 12)]
    [InlineData(0, 99, 0)]
    public void Multiply_ShouldReturnCorrectProduct(int a, int b, int expected)
    {
        _sut.Multiply(a, b).Should().Be(expected);
    }
}
