# PharmaFlow — Full-Stack Data Engineering & Agentic AI Platform

## Live Demonstration

PharmaFlow is publicly deployed as an end-to-end
pharmacy retail and wholesale analytics platform.

- [Live Analytics Dashboard](https://pharmaflow-dashboard.vercel.app/)
- [REST API Health](https://pharmaflow-api-c8c8.onrender.com/api/health)
- [GraphQL API](https://pharmaflow-api-c8c8.onrender.com/graphql)

### Cloud Deployment

| Component | Hosting Platform |
|---|---|
| React and Next.js | Vercel |
| ASP.NET Core and GraphQL | Render |
| PostgreSQL | Neon |

The platform uses 13,050 synthetic database records,
including 10,000 retail transactions and 3,000 wholesale orders.

Note: Free-tier hosting may introduce cold-start delays.
All data is synthetic and intended for demonstration purposes.

[![PharmaFlow CI](https://github.com/Sesay-samuel/pharmaflow-data-platform/actions/workflows/pharmaflow-ci.yml/badge.svg)](https://github.com/Sesay-samuel/pharmaflow-data-platform/actions/workflows/pharmaflow-ci.yml)

**C# | .NET | React | Next.js | TypeScript | GraphQL | Python | AWS | PostgreSQL | Terraform | Agentic AI**

## Overview

PharmaFlow is an end-to-end software engineering, data engineering
and Agentic AI portfolio project simulating pharmacy retail and
wholesale operations.

The platform combines full-stack application development, automated
data pipelines, cloud analytics, infrastructure as code, AI-powered
analytics and continuous integration.

All pharmacy datasets are synthetic.

## Live Analytics Dashboard

[Launch PharmaFlow Analytics Dashboard](https://pharmaflow-analytics-dashboard.streamlit.app/)

The hosted Streamlit dashboard provides interactive pharmacy
analytics using curated Gold-layer Parquet datasets.

The Next.js dashboard, ASP.NET Core API and Agentic AI assistant
are separate local development applications.

## Key Features

### Full-Stack Software Engineering

- ASP.NET Core Web API using C# and .NET 10
- REST API and GraphQL reporting endpoints
- Hot Chocolate GraphQL integration
- OpenAPI documentation
- PostgreSQL database integration using Npgsql
- Next.js and React analytics dashboard
- TypeScript, Tailwind CSS and Recharts
- Interactive charts and business reporting
- Shared backend reporting service
- Automated REST and GraphQL integration testing

### Data Engineering

- Python ETL pipelines using pandas and SQLAlchemy
- Bronze, Silver and Gold medallion architecture
- Automated data cleaning and quality validation
- Apache Airflow workflow orchestration
- PostgreSQL relational data storage
- Amazon S3 data lake integration
- AWS Glue Data Catalog
- Amazon Athena SQL analytics
- Curated Parquet analytics datasets

### Agentic AI

- Local Ollama and Qwen3 4B integration
- Model Context Protocol (MCP)
- Approved read-only analytics tools
- Natural-language pharmacy analytics
- Tool argument validation and dataset restrictions
- Structured JSONL audit logging
- AI execution monitoring
- Streamlit AI analytics interface

### Cloud Engineering and DevOps

- Amazon S3, Lambda and IAM
- AWS Glue and Athena
- Amazon CloudWatch and SNS
- Terraform infrastructure as code
- EC2 and RDS infrastructure definitions
- Aurora PostgreSQL infrastructure design
- Private subnet and security group configuration
- Docker containerisation
- GitHub Actions continuous integration
- Cross-platform Terraform provider validation

## System Architecture

```mermaid
flowchart TD
    A[Synthetic Pharmacy Data] --> B[Python ETL Pipeline]
    B --> C[Bronze Layer]
    C --> D[Silver Layer]
    D --> E[Gold Layer]

    F[Apache Airflow] -. Orchestration .-> B

    D --> G[(PostgreSQL 16)]
    E --> H[Gold Parquet Datasets]
    E --> I[Amazon S3]

    G --> J[ASP.NET Core API]
    J --> K[REST API]
    J --> L[GraphQL]
    L --> M[Next.js Reporting Route]
    M --> N[React and TypeScript Dashboard]

    I --> O[AWS Glue Data Catalog]
    O --> P[Amazon Athena]

    H --> Q[Streamlit Dashboard]
    H --> R[MCP Analytics Tools]
    R --> S[Ollama Qwen3 4B]
    S --> T[Agentic AI Dashboard]

    R --> U[AI Audit Logging and Monitoring]

    V[Terraform Aurora Configuration] -. Future Deployment .-> W[(Amazon Aurora PostgreSQL)]
```

The diagram includes implemented local applications, previously
verified AWS integrations and proposed cloud infrastructure.

It does not represent a single continuously deployed production system.

## Technology Stack

| Category | Technologies |
|---|---|
| Frontend | Next.js, React, TypeScript, Tailwind CSS |
| Data Visualisation | Recharts, Streamlit |
| Backend | C#, .NET 10, ASP.NET Core |
| APIs | REST, GraphQL, Hot Chocolate, OpenAPI |
| Database | PostgreSQL 16, SQLAlchemy, Npgsql |
| Data Engineering | Python 3.12, pandas, PyArrow |
| Orchestration | Apache Airflow |
| Cloud Storage | Amazon S3 |
| Cloud Integration | AWS Lambda, IAM, API Gateway |
| Cloud Analytics | AWS Glue, Amazon Athena |
| Database Infrastructure | Amazon Aurora and RDS Terraform |
| Compute Infrastructure | Amazon EC2 Terraform |
| Artificial Intelligence | Ollama, Qwen3 4B |
| AI Integration | Model Context Protocol |
| Monitoring | CloudWatch, SNS, JSONL audit logs |
| Testing | pytest, xUnit |
| DevOps | Docker, Git, GitHub Actions, Terraform |

## Synthetic Dataset

| Dataset | Records |
|---|---:|
| Pharmacy branches | 8 |
| Medicines | 30 |
| Suppliers | 12 |
| Retail sales | 10,000 |
| Wholesale orders | 3,000 |
| Total transaction records | 13,000 |

## Medallion Architecture

### Bronze

Raw synthetic pharmacy source data.

### Silver

Cleaned, standardised and validated operational datasets.

### Gold

Curated business analytics datasets:

- Branch revenue
- Medicine revenue
- Supplier spending

## REST API

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/health` | Application and database health |
| GET | `/api/reports/branches` | Branch revenue |
| GET | `/api/reports/medicines` | Medicine revenue |
| GET | `/api/reports/suppliers` | Supplier spending |

## GraphQL API

Local endpoint:

`http://127.0.0.1:5090/graphql`

Example query:

```graphql
query {
  branchRevenue {
    branchName
    transactions
    revenue
  }
  medicineRevenue {
    medicineName
    unitsSold
    revenue
  }
  supplierSpending {
    supplierName
    totalOrders
    totalSpend
  }
}
```

The REST and GraphQL endpoints use a shared reporting service.

## AWS Implementation Status

| Component | Status |
|---|---|
| Amazon S3 | Previously integrated and verified |
| AWS Lambda | Previously deployed and tested |
| AWS Glue | Three external tables previously verified |
| Amazon Athena | Three successful SQL validation queries |
| CloudWatch and SNS | Monitoring previously verified |
| Amazon EC2 | Terraform infrastructure configuration |
| Amazon RDS | Terraform infrastructure configuration |
| Amazon Aurora PostgreSQL | Terraform validated; not deployed |

### Amazon Aurora PostgreSQL

The Aurora module is available at:

`infrastructure/terraform-aurora/`

It includes:

- Aurora PostgreSQL cluster and writer instance
- Private database subnet configuration
- Restricted PostgreSQL security group
- Encryption at rest
- AWS-managed master credentials
- Automated backups
- Deletion protection
- CloudWatch PostgreSQL logging
- Windows and Linux provider checksums

The Terraform configuration has passed local and GitHub Actions
validation.

The Aurora database has not been deployed. Local PostgreSQL remains
the active application database.

See [Aurora Infrastructure](infrastructure/terraform-aurora/README.md).

## Agentic AI and Observability

The local AI assistant uses approved MCP analytics tools to analyse
synthetic Gold-layer datasets.

Example questions:

- Which pharmacy branches generate the most revenue?
- Which medicines have the highest sales revenue?
- What is the total supplier spending?

The monitoring application records tool execution statistics,
success rates, execution durations and audit events.

See [Agentic AI Documentation](docs/agentic-ai.md).

## Local Development

### Prerequisites

- Python 3.12
- .NET 10 SDK
- Node.js 24
- Docker
- Git
- Terraform for infrastructure validation
- AWS CLI for optional cloud operations
- Ollama for optional local AI analytics

### 1. Clone Repository

```bash
git clone https://github.com/Sesay-samuel/pharmaflow-data-platform.git
cd pharmaflow-data-platform
```

### 2. Set Up Python

Windows Command Prompt:

```cmd
python -m venv .venv
.venv\Scripts\activate.bat
python -m pip install -r requirements.txt
```

Create `.env` from `.env.example` if it does not already exist,
and configure the local database connection.

Never commit real credentials.

### 3. Start PostgreSQL

```bash
docker compose up -d
```

### 4. Generate and Load Data

```bash
python -m src.generate_data
python -m src.etl_pipeline
```

### 5. Configure and Start the ASP.NET Core API

Open a separate terminal:

```cmd
cd services\PharmaFlow.Api
```

Configure `ConnectionStrings:PharmaFlow` using .NET user secrets
or environment variables.

Connection string template:

```text
Host=localhost;Port=5433;Database=pharmacy_db;Username=pharmacy_user;Password=YOUR_LOCAL_PASSWORD
```

Start the API using Windows Command Prompt:

```cmd
set ASPNETCORE_ENVIRONMENT=Development
set DOTNET_ENVIRONMENT=Development
dotnet run --no-launch-profile --urls http://127.0.0.1:5090
```

Health check:

```bash
curl http://127.0.0.1:5090/api/health
```

### 6. Start Next.js Frontend

Open another terminal from the repository root:

```bash
cd frontend
npm ci
```

Create `frontend/.env.local` containing:

```env
PHARMAFLOW_GRAPHQL_URL=http://127.0.0.1:5090/graphql
```

Start the development server:

```bash
npm run dev -- --hostname 127.0.0.1 --port 3000
```

## Application URLs

| Application | URL |
|---|---|
| Next.js Dashboard | http://127.0.0.1:3000 |
| REST API Health | http://127.0.0.1:5090/api/health |
| GraphQL | http://127.0.0.1:5090/graphql |
| Next.js Reports Route | http://127.0.0.1:3000/api/reports |
| Apache Airflow | http://localhost:8081 |

## Automated Testing

### Python

```bash
python -m pytest -q
```

### .NET

Keep the ASP.NET Core API running before executing:

```bash
dotnet test services/PharmaFlow.Api.Tests/PharmaFlow.Api.Tests.csproj
```

### Frontend

```bash
cd frontend
npm ci
npm run lint -- src
npm run build
npx tsc --noEmit
```

### Terraform

```bash
cd infrastructure/terraform-aurora
terraform init -backend=false -lockfile=readonly
terraform fmt -check
terraform validate
```

## Verified Results

Latest full-stack validation: 25 December 2026.

| Validation | Result |
|---|---|
| Python tests | 14 passed |
| C# REST and GraphQL tests | 14 passed |
| Latest local automated test results | 28 passed |
| Next.js production build | Passed |
| TypeScript validation | Passed |
| ESLint validation | Passed |
| Aurora Terraform formatting | Passed |
| Aurora Terraform validation | Passed |
| GitHub Actions jobs | 5 out of 5 passed |
| Successful CI workflow duration | 1 minute 34 seconds |

Earlier project milestones included:

- Four successful Airflow DAG runs
- Three successful Athena SQL queries
- Three verified AWS Glue tables
- Five deployed Glue and Athena infrastructure resources
- Successful SNS email notification
- Additional AI-specific testing and monitoring validation

Historical AI test results are separate from the latest
28-test full-stack verification.

## Continuous Integration

GitHub Actions automatically executes five jobs:

1. Python automated tests
2. Docker dashboard image build
3. .NET REST and GraphQL integration tests
4. Next.js frontend build and validation
5. Aurora Terraform validation

The integration testing job starts an isolated PostgreSQL service,
initialises the schema, generates synthetic data, executes ETL,
starts the API and checks application health before running tests.

CI does not automatically provision AWS infrastructure.

## Security and Cost Controls

- AWS IAM Identity Center
- Scoped IAM permissions
- S3 encryption and public-access blocking
- Infrastructure state and credential exclusions
- Private database networking
- AWS Secrets Manager configuration for future Aurora deployment
- Read-only AI analytics tools
- AI execution audit logging
- AWS budget notifications

The application uses synthetic data and is intended for portfolio
demonstration.

Production authentication, authorisation, tenant isolation,
security testing and operational deployment require further work.

AWS budget notifications are not hard spending limits.

## Future Enhancements

- Incremental and change-data-capture pipelines
- Production application authentication and authorisation
- Live Aurora PostgreSQL deployment and migration
- Amazon Redshift integration
- Kafka and SQS event-driven processing
- Neo4j knowledge graph integration
- Additional data-quality observability
- Automated deployment and production monitoring

## Documentation

- [Architecture](docs/architecture.md)
- [Full-Stack Architecture](docs/fullstack-architecture.md)
- [Testing](docs/testing.md)
- [AWS Glue and Athena](docs/aws-glue-athena.md)
- [Agentic AI Analytics](docs/agentic-ai.md)
- [Aurora Terraform Infrastructure](infrastructure/terraform-aurora/README.md)

## Data Privacy

All datasets are synthetic.

No real patient, customer or pharmacy transaction data is used.

## Author

**Samuel Sesay**

[GitHub Repository](https://github.com/Sesay-samuel/pharmaflow-data-platform)