# PharmaFlow Full-Stack Architecture

## Overview

The full-stack upgrade extends PharmaFlow with an ASP.NET Core
reporting API, GraphQL, a Next.js frontend and validated Aurora
PostgreSQL infrastructure.

## Architecture Layers

| Layer | Implementation |
|---|---|
| Presentation | React, Next.js, TypeScript |
| Frontend reporting route | Next.js Route Handler |
| Backend | ASP.NET Core |
| API interfaces | REST and GraphQL |
| Business reporting | ReportsService |
| Database access | NpgsqlDataSource |
| Active database | PostgreSQL 16 |
| Data processing | Python ETL |
| Orchestration | Apache Airflow |
| Infrastructure design | Terraform and Amazon Aurora |

## Request Flow

```mermaid
sequenceDiagram
    participant U as User
    participant N as Next.js Dashboard
    participant R as Next.js Reports Route
    participant G as ASP.NET GraphQL API
    participant S as ReportsService
    participant P as PostgreSQL

    U->>N: Open analytics dashboard
    N->>R: GET /api/reports
    R->>G: POST /graphql
    G->>S: Request analytics
    S->>P: Execute SQL queries
    P-->>S: Aggregated results
    S-->>G: Reporting models
    G-->>R: GraphQL response
    R-->>N: JSON reports
    N-->>U: Interactive charts and metrics
```

## Backend Design

The ASP.NET Core application uses a shared ReportsService
for REST and GraphQL reporting.

NpgsqlDataSource provides pooled PostgreSQL connections.

Database credentials are supplied through configuration
rather than embedded in application source code.

## Frontend Design

The Next.js dashboard uses TypeScript, React, Tailwind CSS
and Recharts.

A server-side route communicates with the GraphQL API.
The browser consumes the Next.js reporting endpoint.

The frontend does not connect directly to PostgreSQL.

## Aurora Deployment Design

```mermaid
flowchart TD
    A[Application Server Security Group]
    A -->|TCP 5432| B[Aurora Database Security Group]
    B --> C[Aurora PostgreSQL Writer]
    C --> D[(Encrypted Aurora Storage)]
    E[Private Subnet Group] --- C
    F[AWS Secrets Manager] --- C
    C --> G[CloudWatch PostgreSQL Logs]
    H[Terraform] -. Configures .-> C
```

The Aurora module is statically validated but not deployed.

Future deployment requires verified private subnet routing,
AWS permissions, supported engine and instance combinations,
schema migration, data migration and TLS configuration.

The reporting application should use a separate
least-privilege database account.

## CI Architecture

The GitHub Actions workflow includes five independent jobs:

- Python testing
- Docker image build
- .NET integration testing
- Next.js compilation and validation
- Terraform formatting and validation

## Verified Full-Stack Milestone

25 December 2026:

- 14 Python tests passed locally
- 14 C# integration tests passed locally
- Successful Next.js production build
- Five successful GitHub Actions jobs
- Cross-platform Aurora Terraform validation

## Deployment Boundaries

The existing hosted Streamlit dashboard uses synthetic
Gold-layer data.

The Next.js frontend and ASP.NET Core backend have been
verified locally and through CI.

Amazon Aurora has not been provisioned.

This project is a portfolio implementation, not a
production healthcare service.