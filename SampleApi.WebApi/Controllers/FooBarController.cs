using Microsoft.AspNetCore.Mvc;
using SampleApi.Library.Services.Interfaces;
using SampleApi.WebApi.Attributes;
using SampleApi.WebApi.Models;

namespace SampleApi.WebApi.Controllers;

[ApiController]
[Route("[controller]/[action]")]
[RequireApiKey]
public class FooBarController(ILogger<FooBarController> logger, IMathService mathService) : ControllerBase
{
    [HttpGet]
    public IActionResult Add([FromQuery] int a, [FromQuery] int b)
    {
        logger.LogInformation("FooBar Add called with {A} and {B}", a, b);
        return Ok(new MathOperationResult { A = a, B = b, Result = mathService.Add(a, b) });
    }

    [HttpGet]
    public IActionResult Subtract([FromQuery] int a, [FromQuery] int b)
    {
        logger.LogInformation("FooBar Subtract called with {A} and {B}", a, b);
        return Ok(new MathOperationResult { A = a, B = b, Result = mathService.Subtract(a, b) });
    }

    [HttpGet]
    public IActionResult Multiply([FromQuery] int a, [FromQuery] int b)
    {
        logger.LogInformation("FooBar Multiply called with {A} and {B}", a, b);
        return Ok(new MathOperationResult { A = a, B = b, Result = mathService.Multiply(a, b) });
    }
}
