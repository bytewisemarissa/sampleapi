# SampleApi

A reference implementation .NET 10 Web API demonstrating modern ASP.NET Core best practices including structured logging, API key authentication, and strongly-typed configuration.

## Prerequisites

- .NET 10 SDK

## Running the API

```bash
dotnet run --project SampleApi.WebApi
```

The API starts on `http://localhost:5236`. The OpenAPI JSON spec is available at `/openapi/v1.json` in Development.

## Making Requests

The project includes `SampleApi.WebApi/SampleApi.WebApi.http` — an IDE-native HTTP client file with pre-built requests for every endpoint.

### IDE setup

**Rider / Visual Studio:** open the `.http` file and use the environment dropdown (top-right of the editor) to pick an environment before running a request.

**VS Code:** install the [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension, then open the `.http` file.

### Environments

Environments are defined in `SampleApi.WebApi/http-client.env.json`:

| Environment | API key | Organization |
|---|---|---|
| `dev` | `12345` | Acme Corp |
| `globex` | `globex-api-key-456` | Globex |
| `initech` | `initech-api-key-789` | Initech |

Switching environments changes the `{{api-key}}` variable injected into the `X-Api-Key` header, letting you test as different organizations without editing any request.

### Available requests

Each math operation has a JSON and XML variant:

```
GET /foobar/add?a=10&b=5
GET /foobar/subtract?a=10&b=5
GET /foobar/multiply?a=10&b=5
```

## Running Tests

```bash
dotnet test
```

## Project Structure

```
SampleApi/
├── SampleApi.WebApi/           # Main API project
├── SampleApi.WebApi.Tests/     # Unit tests for WebApi
├── SampleApi.Library/          # Class library (MathService etc.)
└── SampleApi.Library.Tests/    # Unit tests for Library
```

## Authentication

All endpoints require an `X-Api-Key` header. Keys are configured in `appsettings.Development.json` and resolved to an organization at request time. Sending an unknown or missing key returns `401 Unauthorized`.
