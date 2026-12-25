variable "aws_region" {
  description = "AWS region for PharmaFlow"
  type        = string
  default     = "eu-west-2"
}

variable "aws_profile" {
  description = "AWS CLI authentication profile"
  type        = string
  default     = "pharmaflow-dev"
}

variable "vpc_id" {
  description = "Existing VPC for Aurora PostgreSQL"
  type        = string
}

variable "private_subnet_ids" {
  description = "Private subnets in at least two availability zones"
  type        = list(string)

  validation {
    condition     = length(distinct(var.private_subnet_ids)) >= 2
    error_message = "At least two distinct subnet IDs are required."
  }
}

variable "application_security_group_id" {
  description = "Security group belonging to the application server"
  type        = string
}

variable "cluster_identifier" {
  description = "Aurora PostgreSQL cluster identifier"
  type        = string
  default     = "pharmaflow-aurora-dev"
}

variable "database_name" {
  description = "PharmaFlow PostgreSQL database name"
  type        = string
  default     = "pharmacy_db"
}

variable "master_username" {
  description = "Aurora database administrator username"
  type        = string
  default     = "pharmacy_admin"
}

variable "backup_retention_period" {
  description = "Number of days to retain database backups"
  type        = number
  default     = 7
}


variable "aurora_engine_version" {
  description = "Supported Aurora PostgreSQL engine version"
  type        = string
}

variable "db_instance_class" {
  description = "Aurora database instance class"
  type        = string
  default     = "db.t4g.medium"
}