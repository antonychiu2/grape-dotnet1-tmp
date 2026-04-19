# grape-dotnet1

Sonatype sample app — **.NET 8 / ASP.NET Core MVC** dependency explorer.

Part of a 10-app set for testing Sonatype Lifecycle scanning, golden versions, continuous monitoring, and automated remediation.

## Quick Start

```bash
make up
# → http://localhost:8088
```

## What This App Does

A web UI for browsing this app's direct dependencies. Search by name or version, click through to a detail page with a link to Sonatype's OSS Index for component research.

## Dependencies

This app ships with **19 direct dependencies** intentionally chosen to produce interesting Sonatype Lifecycle scan results. Some are shared with `huckleberry-dotnet2` (the paired .NET/Blazor app) at different versions to exercise cross-app upgrade recommendations.

## Commands

| Command | What it does |
|---------|-------------|
| `make up` | Build and start via Docker |
| `make down` | Stop |
| `make test` | Run tests in Docker |
| `make scan` | Sonatype CLI scan (requires IQ_SERVER_URL, IQ_USERNAME, IQ_TOKEN) |
| `make logs` | Tail container logs |
| `make build` | Build production Docker image |

## Endpoints

| Path | Description |
|------|-------------|
| `/` | Homepage — search bar + dependency grid |
| `/dep/{name}/{version}` | Dependency detail page with Sonatype research link |
| `/info` | JSON: app name, framework, ecosystem, dep count |
| `/health` | Health check |
| `/api/search?q=term` | JSON search API for dependencies |

## Paired With

**huckleberry-dotnet2** (Blazor) — shares Newtonsoft.Json, Serilog.AspNetCore, FluentValidation, Swashbuckle.AspNetCore at different versions plus Markdig, System.Text.Json, Microsoft.Extensions.Caching.Memory at the same version.
