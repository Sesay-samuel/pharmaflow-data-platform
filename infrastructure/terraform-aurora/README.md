# PharmaFlow Amazon Aurora PostgreSQL Infrastructure

## Overview

This Terraform configuration prepares a secure Amazon
Aurora PostgreSQL database environment for the PharmaFlow
Data Engineering Platform.

The infrastructure is designed to support the ASP.NET Core
REST and GraphQL reporting API using Npgsql.

## Infrastructure Components

- Amazon Aurora PostgreSQL cluster
- Provisioned database writer instance
- Existing VPC integration
- Private database subnet group
- Multi-Availability-Zone subnet validation
- Restricted PostgreSQL security group
- AWS Secrets Manager managed master credentials
- Encryption at rest
- Automated database backups
- Deletion protection
- CloudWatch PostgreSQL log exports
- Terraform infrastructure outputs

## Security

Database access is restricted to the designated application
security group on TCP port 5432.

Public database access is disabled.

Master passwords are managed by AWS Secrets Manager rather
than hardcoded in Terraform.

A separate least-privilege database user should be created
for the reporting application before deployment.

Private subnet routing and application outbound permissions
must be verified before provisioning.

## Application Integration

The ASP.NET Core application uses NpgsqlDataSource and
the ConnectionStrings:PharmaFlow configuration setting.

The existing local PostgreSQL database remains the active
database for development and integration testing.

A future Aurora deployment will require schema migration,
data migration, database credentials and network access.

Production connections should use TLS with certificate
and hostname verification.

Example connection string:

```text
Host=YOUR_AURORA_WRITER_ENDPOINT;
Port=5432;
Database=pharmacy_db;
Username=YOUR_APPLICATION_USER;
Password=YOUR_APPLICATION_PASSWORD;
SSL Mode=VerifyFull;
Root Certificate=PATH_TO_RDS_CA_CERTIFICATE;
```

Real credentials must not be committed to Git.

## Terraform Files

| File | Purpose |
|---|---|
| providers.tf | AWS provider configuration |
| variables.tf | Configurable infrastructure inputs |
| network.tf | Database networking and security |
| aurora.tf | Aurora cluster and writer instance |
| outputs.tf | Database infrastructure outputs |
| terraform.tfvars.example | Example deployment inputs |

## Validation

```shell
terraform init -backend=false
terraform fmt -check
terraform validate
```

## Deployment Status

Implemented and statically validated using Terraform.

The Aurora cluster has not been provisioned.

AWS permissions, regional engine availability, instance
compatibility and live connectivity remain unverified.

The current design uses one writer instance. Additional
reader instances may be introduced for scalability and
compute failover.

## Cost Management

No Aurora resources have been provisioned as part of
this implementation.

Terraform apply must not be executed without explicit
approval and a review of AWS pricing.

## Technology Stack

- Amazon Aurora PostgreSQL
- AWS VPC
- AWS Secrets Manager
- Amazon CloudWatch
- Terraform
- C#
- ASP.NET Core
- Npgsql
- GraphQL
- Next.js
- React
- TypeScript