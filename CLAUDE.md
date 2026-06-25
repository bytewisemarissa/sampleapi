# SampleApi

An example ASP.NET Core Web API demonstrating modern .NET best practices.

## Goal

Build a clean, well-tested .NET 10 Web API that serves as a reference implementation for:

- Structured logging with Serilog
- API key authentication via custom middleware
- Organization resolution from API key, stored on `HttpContext` for the request lifetime
- Unit testing with xUnit, AwesomeAssertions, and Moq
- OpenAPI documentation

## Project Structure

```
SampleApi/
├── SampleApi.WebApi/           # Main API project
├── SampleApi.WebApi.Tests/     # Unit tests for WebApi
├── SampleApi.Library/          # Class library (MathService etc.)
└── SampleApi.Library.Tests/    # Unit tests for Library
```

### WebApi folder layout

```
SampleApi.WebApi/
├── Attributes/         # Custom attributes (e.g. RequireApiKeyAttribute)
├── Configuration/      # Strongly-typed options classes
├── Controllers/        # API controllers
├── Extensions/         # Extension methods (e.g. HttpContextExtensions)
├── Logging/            # Custom Serilog formatters
├── Middleware/         # Custom middleware
├── Models/             # Response models
└── Services/
    ├── Interfaces/     # Service interfaces
    └── *.cs            # Service implementations
```

## Technology Choices

| Concern | Choice |
|---|---|
| Framework | ASP.NET Core (.NET 10) |
| Logging | Serilog (structured, sink-configurable) |
| Authentication | API key middleware (`AuthenticationMiddleware`) |
| Dependency injection | Built-in `Microsoft.Extensions.DependencyInjection` + **Scrutor** for assembly scanning |
| Testing framework | xUnit |
| Assertions | AwesomeAssertions |
| Mocking | Moq |
| API docs | Microsoft.AspNetCore.OpenApi |

## Authentication

API key authentication is opt-in via the `[RequireApiKey]` attribute (`Attributes/RequireApiKeyAttribute.cs`). `AuthenticationMiddleware` checks the resolved endpoint's metadata — if `[RequireApiKey]` is not present, the request passes through without any auth check.

Apply at the controller level to protect all actions, or at the action level for finer control:

```csharp
[RequireApiKey]           // whole controller
public class FooBarController : ControllerBase { ... }

[RequireApiKey]           // single action
public IActionResult Add(...) { ... }
```

When auth is required the middleware:

1. Reads the key from the `X-Api-Key` request header
2. Validates it via `IApiKeyService` against keys configured in `appsettings.Development.json` (never hardcoded)
3. Resolves the `Organization` via `IOrganizationService` using the same key
4. Returns `401 Unauthorized` if the key is missing, invalid, or has no associated organization
5. Stores the resolved `Organization` in `HttpContext.Items` for the rest of the pipeline

Retrieve the organization downstream via the `HttpContext.Organization()` extension method (`Extensions/HttpContextExtensions.cs`).

`app.UseRouting()` must be called before `AuthenticationMiddleware` so that `context.GetEndpoint()` is populated when the middleware runs.

## Logging

Serilog is the only logger — the built-in `Microsoft.Extensions.Logging` abstractions are replaced at the host level via `builder.Host.UseSerilog()` in `Program.cs`. Configuration lives in `serilog.json` (loaded explicitly via `builder.Configuration.AddJsonFile`) so logging settings can be changed without touching other config.

**Sinks:**
- **Console** — human-readable format with `{SourceContext}` so every line shows which class emitted it
- **File** — writes to `logs/sampleapi.log`, overwritten fresh on each startup. Uses `PrettyJsonFormatter` (`Logging/PrettyJsonFormatter.cs`) which outputs indented JSON with all properties fully destructured

**Request enrichment:** `RequestLoggingMiddleware` pushes `RequestId` (`HttpContext.TraceIdentifier`) and `Organization` (resolved org name, or `"unauthenticated"`) into the Serilog `LogContext` for every request. These properties appear on every log statement made during that request.

`UseSerilogRequestLogging()` adds a single structured summary line per request.

**Adding sinks:** add the sink NuGet package then add an entry to `serilog.json` under `WriteTo` — no code changes needed.

**Injecting the logger:** accept `ILogger<T>` via constructor injection; never use the static `Log.*` methods outside of `Program.cs` startup.

## Testing Conventions

- Two test projects: `SampleApi.WebApi.Tests` and `SampleApi.Library.Tests`
- Use xUnit `[Fact]` for single-case tests, `[Theory]` + `[InlineData]` for parameterized cases
- Assertions use AwesomeAssertions fluent syntax (e.g., `result.Should().Be(...)`)
- Mocks are created with Moq (`new Mock<IFoo>()`)
- Test only public interfaces — private methods are covered by the public tests that call them

## HTTP Request Files

Each project that exposes HTTP endpoints has a `.http` file alongside it (e.g., `SampleApi.WebApi/SampleApi.WebApi.http`). These are IDE-native HTTP client files supported by Rider, Visual Studio, and the VS Code REST Client extension.

- Variables are defined in `http-client.env.json` — switch environments (dev/globex/initech) via the IDE dropdown to test as different organizations
- Use `{{api-key}}` for the `X-Api-Key` header — never hardcode keys in the `.http` file
- Commit both files — they serve as living examples of how to call the API

## Dependency Injection

Uses the built-in `Microsoft.Extensions.DependencyInjection` container with **Scrutor** for assembly scanning. Services do not need to be manually registered — Scrutor scans `SampleApi.WebApi.Services` at startup and wires each class to its implemented interface automatically with `Scoped` lifetime.

```csharp
builder.Services.Scan(scan => scan
    .FromAssemblyOf<Program>()
    .AddClasses(classes => classes.InNamespaces("SampleApi.WebApi.Services"))
    .AsImplementedInterfaces()
    .WithScopedLifetime());
```

> **Note:** Do not manually register services that live in `Services/` — Scrutor picks them up automatically. If a service isn't resolving, check that its class is in the `SampleApi.WebApi.Services` namespace and implements an interface in the same assembly before adding a manual registration.

Only register explicitly in `Program.cs` for things outside the `Services/` namespace (e.g., middleware, framework services). Prefer constructor injection everywhere; avoid `IServiceProvider` as a service locator. Lifetime rules: `Singleton` for stateless/thread-safe services, `Scoped` for per-request state (default), `Transient` for lightweight stateless helpers.

Libraries expose a `ServiceCollectionExtensions` class with an `AddX()` extension method — call it in `Program.cs` rather than scanning library assemblies.

## Constants

All constants live in `SampleApi.WebApi/Constants.cs` using nested static classes to group related values:

```csharp
public static class Constants
{
    public static class Headers
    {
        public const string ApiKey = "X-Api-Key";
    }

    public static class HttpContextItems
    {
        public const string Organization = "Organization";
    }
}
```

Add new groups as nested static classes rather than flat constants or separate files. Never define constants inline in middleware, controllers, or services.

## Self-Check Reminder

After every few operations (file edits, additions, or config changes), pause and verify:

- Does `CLAUDE.md` still accurately reflect the project? If not, update it before continuing.
- Have any file/folder renames, new patterns, or removed features made anything here stale?

## Code Conventions

- Use primary constructor syntax (`public class Foo(IBar bar)`) — no backing fields or explicit constructor bodies unless logic is required during construction
- Controller-based API style (`[ApiController]`, `ControllerBase`) with `[Route("[controller]/[action]")]` — the `[action]` token automatically uses the method name as the route segment, no string literals needed on individual verb attributes
- Nullable reference types enabled; no `!` suppressions without a comment explaining why
- No hardcoded secrets; all configuration via `IConfiguration` / environment variables — use strongly-typed options classes in `Configuration/` bound via `builder.Services.Configure<T>()`
- `appsettings.Development.json` is safe to commit; never commit secrets to `appsettings.json`
