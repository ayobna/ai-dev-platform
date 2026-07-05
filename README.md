# AI Development Platform — Agentic SDLC Assistant

A full-stack AI-augmented development platform that analyzes software projects using specialized AI agents. Built with .NET 10, Angular 18, SQL Server, and Docker.

## Overview

This platform demonstrates a real-world approach to AI-assisted software development — not a ChatGPT clone, but a structured system that:

- Analyzes codebases for architecture issues, code smells, security vulnerabilities, and missing tests
- Uses **multi-agent architecture** where each agent has a focused responsibility
- Validates AI outputs with structured schemas and quality-control workflows
- Provides an **MCP-ready integration layer** for external developer tools

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    Angular Frontend                       │
│         Dashboard │ Projects │ Analysis Results           │
└──────────────────────────┬──────────────────────────────┘
                           │ REST API (JWT)
┌──────────────────────────┴──────────────────────────────┐
│                    ASP.NET Core API                       │
│              Controllers │ Middleware │ Swagger           │
├──────────────────────────────────────────────────────────┤
│                  Application Layer                        │
│           Services │ DTOs │ Validators │ Interfaces       │
├──────────────────────────────────────────────────────────┤
│                 Infrastructure Layer                      │
│        EF Core │ Repositories │ Auth │ AI Services        │
├──────────────────────────────────────────────────────────┤
│                    Domain Layer                           │
│              Entities │ Enums │ Value Objects             │
└──────────────────────────────────────────────────────────┘
         │                              │
    ┌────┴────┐                   ┌─────┴─────┐
    │SQL Server│                   │  AI Agents │
    └─────────┘                   └───────────┘
```

## AI Agents

| Agent | Responsibility |
|-------|---------------|
| ArchitectureAgent | Detect layering violations, circular dependencies, coupling issues |
| CodeReviewAgent | Find code smells, potential bugs, style issues |
| TestSuggestionAgent | Identify untested paths, suggest test cases |
| DocumentationAgent | Generate API docs, architecture docs, README content |
| SecurityReviewAgent | Detect OWASP vulnerabilities, insecure patterns |
| RefactoringAgent | Suggest refactoring opportunities, simplifications |

Each agent has: prompt template, input/output models, validation logic, structured JSON output, and quality status tracking (Pending → Completed/Failed/NeedsReview).

## MCP Integration Layer

The platform includes an abstraction for Model Context Protocol tools:

- **FileSystemTool** — Read/analyze project files
- **GitHubTool** — Repository metadata and PR analysis (mock in Phase 1)
- **DatabaseSchemaTool** — Analyze database structures

Designed for extensibility — new MCP tools can be added without modifying core logic.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend | .NET 10, ASP.NET Core Web API |
| Frontend | Angular 18, Standalone Components, SCSS |
| Database | SQL Server 2022, Entity Framework Core |
| Auth | JWT Bearer tokens, BCrypt password hashing |
| Validation | FluentValidation |
| Logging | Serilog (structured logging) |
| API Docs | Swagger / OpenAPI |
| DevOps | Docker, docker-compose, GitHub Actions |

## Setup Instructions

### Prerequisites
- .NET 10 SDK (Preview)
- Node.js 22+
- Docker & Docker Compose

### Quick Start (Docker)

```bash
git clone <repo-url>
cd ai-dev-platform
docker-compose up --build
```

- Frontend: http://localhost:4200
- Backend API: http://localhost:5000
- Swagger UI: http://localhost:5000/swagger

### Local Development

**Backend:**
```bash
# Start SQL Server
docker-compose up sqlserver -d

# Run API
cd src/AiDevPlatform.Api
dotnet run
```

**Frontend:**
```bash
cd frontend
npm install
ng serve
```

## Project Structure

```
ai-dev-platform/
├── src/
│   ├── AiDevPlatform.Domain/          # Entities, enums
│   ├── AiDevPlatform.Application/     # Services, DTOs, validators
│   ├── AiDevPlatform.Infrastructure/  # EF Core, repos, auth
│   └── AiDevPlatform.Api/            # Controllers, middleware
├── tests/
├── frontend/                          # Angular 18 SPA
├── docker-compose.yml
└── .github/workflows/ci.yml
```

## Roadmap

- [x] **Phase 1:** Solution structure, entities, JWT auth, Swagger, Angular app, Docker
- [ ] **Phase 2:** AI agent implementations, OpenAI integration, analysis pipeline
- [ ] **Phase 3:** MCP tool implementations, file upload, GitHub integration
- [ ] **Phase 4:** Dashboard analytics, real-time progress, export reports
- [ ] **Phase 5:** Unit tests, integration tests, E2E tests

## CV Highlights

- Built an AI-augmented development platform using .NET 10, Angular, SQL Server, and Docker.
- Designed a multi-agent architecture for code review, architecture analysis, documentation, testing, and security review.
- Implemented structured AI output validation and quality-control workflows.
- Designed an MCP-ready integration layer for external developer tools.
- Built scalable clean architecture with REST APIs, JWT authentication, EF Core, and CI/CD.

## License

MIT
