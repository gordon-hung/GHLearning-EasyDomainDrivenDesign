# ghlearning-easydomaindrivendesign

[![.NET](https://github.com/gordon-hung/ghlearning-easydomaindrivendesign/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-easydomaindrivendesign/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-easydomaindrivendesign) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-easydomaindrivendesign/graph/badge.svg?token=QyVN42dffl)](https://codecov.io/github/gordon-hung/ghlearning-easydomaindrivendesign)

[English](README.md) | **繁體中文**

## 專案簡介

本專案以「公告管理系統」為例，實作 CRUD 與完整生命週期（草稿 → 待審 → 發布 → 歸檔）。重點在於展示 **DDD 與 Clean Architecture** 如何協助建立可維護、可擴充的後端系統架構。

## 核心設計

* **Clean Architecture 分層**：Domain、Application、Infrastructure、Web API
* **DDD 元件**：實體（Entity）、值物件（Value Object）、Repository、聚合根、領域事件
* **CQRS 模式**：以 MediatR 分離 Command / Query
* **事件驅動**：透過 RabbitMQ（MassTransit）發佈與處理領域事件
* **資料持久化**：以 MongoDB（EF Core provider）實作 Repository，並以 FusionCache + Redis 快取

## 技術棧

| 元件 | 技術 |
|---|---|
| 平台 | .NET 11 / ASP.NET Core Web API |
| 命令／查詢 | MediatR 12 |
| 資料庫 | MongoDB（`MongoDB.EntityFrameworkCore`） |
| 訊息佇列 | RabbitMQ（MassTransit 8） |
| 快取 | FusionCache + Redis backplane |
| 可觀測性 | OpenTelemetry、Serilog（Seq）、Sentry、Prometheus |
| API 文件 | OpenAPI + Scalar |
| 測試 | xUnit + NSubstitute、`Microsoft.AspNetCore.Mvc.Testing` |

## 專案結構

```
src/GHLearning.EasyDomainDrivenDesign.Domain          核心領域模型、值物件、領域事件
src/GHLearning.EasyDomainDrivenDesign.Application     Commands、Queries、應用邏輯
src/GHLearning.EasyDomainDrivenDesign.Infrastructure  MongoDB、RabbitMQ、Redis 等外部整合
src/GHLearning.EasyDomainDrivenDesign.SharedKernel    共用元件
src/GHLearning.EasyDomainDrivenDesign.WebApi          RESTful API
tests/                                                應用層與整合測試
```

## 端點

| 方法 | 路徑 | 說明 |
|---|---|---|
| `POST` | `/api/Announcement` | 建立草稿公告 |
| `GET` | `/api/Announcement/{id}` | 取得公告 |
| `PUT` | `/api/Announcement/{id}` | 更新公告 |
| `DELETE` | `/api/Announcement/{id}` | 刪除公告 |
| `POST` | `/api/Announcement/{id}/pending` | 轉為待審 |
| `POST` | `/api/Announcement/{id}/Published` | 發布 |
| `POST` | `/api/Announcement/{id}/Archived` | 歸檔 |

## 快速開始

1. 安裝 [.NET 11 SDK](https://dotnet.microsoft.com/download)，並啟動 **MongoDB**、**Redis**、**RabbitMQ**（例如使用 [ghlearning-easydocker](https://github.com/gordon-hung/ghlearning-easydocker)）。
2. Clone 專案並設定 `appsettings.json`。
3. 建置、測試並執行 Web API，再以 Scalar 或 Postman 測試端點。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/GHLearning.EasyDomainDrivenDesign.WebApi
```

## 學習重點

* 建立以 **領域為中心** 的業務邏輯
* 運用 **CQRS + 事件驅動** 提升系統擴展性
* 撰寫可測試、易維護的架構

## 授權

本專案採用 MIT 授權，詳見 [LICENSE](LICENSE)。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
