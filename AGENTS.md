# AGENTS.md

This is a single-maintainer community project (`@ChrisKujawa`). Keep changes small, backwards-compatible, and covered by tests.

## What this is

`zeebe-client-csharp` publishes the [`zb-client`](https://www.nuget.org/packages/zb-client) NuGet package, a C# gRPC client for Camunda 8 / Zeebe.

## Solution layout (`Zeebe.sln`)

| Project | Purpose |
|---|---|
| `Client` | Core `zb-client` library (`Zeebe.Client` namespace), gRPC stubs, OAuth token providers, job worker |
| `Client.UnitTests` | Fast NUnit tests against an in-process gRPC test service (`GatewayTestService`) |
| `Client.IntegrationTests` | NUnit + Testcontainers tests against real `camunda/zeebe` (and optional Identity/Keycloak/Postgres) containers |
| `Client.Examples` | Standalone console usage sample |
| `Client.Cloud.Example` | Camunda SaaS connection sample |

## Build and verify

`global.json` pins the .NET SDK (`11.x` with `rollForward: latestMajor`), while the test projects target `net8.0`. Ensure both the SDK from `global.json` and the .NET 8 runtime are installed when running tests locally or in CI.

```bash
dotnet restore Zeebe.sln
dotnet build Zeebe.sln --configuration Release
dotnet test Client.UnitTests
dotnet test Client.IntegrationTests   # requires Docker (pulls camunda/zeebe:8.3.0)
```

## Code style and static analysis

- `Directory.Build.props` enables `StyleCop.Analyzers` with `StyleCop.ruleset` and `stylecop.json` across every project in the solution.
- `using` directives go **outside** the namespace (`usingDirectivesPlacement: outsideNamespace` in `stylecop.json`).
- Do not introduce new compiler (`CS*`), code-analysis (`CA*`), or StyleCop (`SA*`) warnings in touched files.
- Generated gRPC files live at `Client/Impl/proto/Gateway.cs` and `Client/Impl/proto/GatewayGrpc.cs` (produced by `generate-grpc/gen-grpc.sh`). Do not hand-edit those two files; `Client/Impl/proto/ClosedGatewayClient.cs` is hand-maintained.

## Commit and PR conventions

- Use Conventional Commits (`feat:`, `fix:`, `chore:`, `build:`, `test:`, `docs:`; optional scope allowed).
- Reference resolved issues in the PR body with `closes #<number>` (matching `PULL_REQUEST_TEMPLATE.md`).
- Reproduce bug fixes in `Client.UnitTests` first whenever an in-process `GatewayTestService` test can express the behavior; add or update `Client.IntegrationTests` when real broker interaction matters.

## Ask first

- Breaking public `Zeebe.Client` interfaces or method signatures under `Client/IZeebeClient.cs` and `Client/Api/**` (use `[Obsolete]` overloads instead when evolving APIs).
- Adding new runtime NuGet dependencies to `Client/Client.csproj`.
- Regenerating `Client/Impl/proto/Gateway*.cs` against a new Zeebe gateway protocol version.
- Modifying `.github/workflows/release.yaml` or NuGet packaging metadata.
