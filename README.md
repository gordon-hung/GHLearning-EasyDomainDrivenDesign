# ghlearning-easydomaindrivendesign

[![.NET](https://github.com/gordon-hung/ghlearning-easydomaindrivendesign/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-easydomaindrivendesign/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-easydomaindrivendesign) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-easydomaindrivendesign/graph/badge.svg?token=QyVN42dffl)](https://codecov.io/github/gordon-hung/ghlearning-easydomaindrivendesign)

**English** | [繁體中文](README.zh-TW.md)

## Overview

This project uses an **announcement management system** as its example, implementing CRUD plus a full lifecycle (draft → pending → published → archived). It shows how **Domain-Driven Design and Clean Architecture** help build a maintainable, extensible back end.

## Core design

* **Clean Architecture layers**: Domain, Application, Infrastructure, Web API
* **DDD building blocks**: entities, value objects, repositories, aggregate roots, domain events
* **CQRS**: commands and queries separated with MediatR
* **Event-driven**: domain events published and handled through RabbitMQ (MassTransit)
* **Persistence**: repositories implemented on MongoDB (EF Core provider), with FusionCache + Redis for caching

## Tech stack

| Component | Technology |
|---|---|
| Platform | .NET 11 / ASP.NET Core Web API |
| Commands / queries | MediatR 12 |
| Database | MongoDB (`MongoDB.EntityFrameworkCore`) |
| Messaging | RabbitMQ via MassTransit 8 |
| Caching | FusionCache with a Redis backplane |
| Observability | OpenTelemetry, Serilog (Seq), Sentry, Prometheus |
| API docs | OpenAPI + Scalar |
| Tests | xUnit + NSubstitute, `Microsoft.AspNetCore.Mvc.Testing` |

## Project structure

```
src/GHLearning.EasyDomainDrivenDesign.Domain          core domain model, value objects, domain events
src/GHLearning.EasyDomainDrivenDesign.Application     commands, queries, application logic
src/GHLearning.EasyDomainDrivenDesign.Infrastructure  MongoDB, RabbitMQ, Redis and other integrations
src/GHLearning.EasyDomainDrivenDesign.SharedKernel    shared building blocks
src/GHLearning.EasyDomainDrivenDesign.WebApi          RESTful API
tests/                                                application and integration tests
```

## Endpoints

| Method | Path | Description |
|---|---|---|
| `POST` | `/api/Announcement` | Create a draft announcement |
| `GET` | `/api/Announcement/{id}` | Get an announcement |
| `PUT` | `/api/Announcement/{id}` | Update an announcement |
| `DELETE` | `/api/Announcement/{id}` | Delete an announcement |
| `POST` | `/api/Announcement/{id}/pending` | Move to pending |
| `POST` | `/api/Announcement/{id}/Published` | Publish |
| `POST` | `/api/Announcement/{id}/Archived` | Archive |

## Getting started

1. Install the [.NET 11 SDK](https://dotnet.microsoft.com/download) and run **MongoDB**, **Redis** and **RabbitMQ** (for example with [ghlearning-easydocker](https://github.com/gordon-hung/ghlearning-easydocker)).
2. Clone the repository and adjust `appsettings.json`.
3. Build, test and run the Web API, then try the endpoints with Scalar or Postman.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/GHLearning.EasyDomainDrivenDesign.WebApi
```

## Learning goals

* Build **domain-centred** business logic
* Use **CQRS + event-driven** design to improve scalability
* Write a testable, maintainable architecture

## License

MIT, see [LICENSE](LICENSE).

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
