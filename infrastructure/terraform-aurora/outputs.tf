output "aurora_cluster_id" {
  description = "Aurora PostgreSQL cluster identifier"
  value       = aws_rds_cluster.pharmaflow.id
}

output "aurora_writer_endpoint" {
  description = "Aurora writer endpoint for database connections"
  value       = aws_rds_cluster.pharmaflow.endpoint
}

output "aurora_database_name" {
  description = "PharmaFlow database name"
  value       = aws_rds_cluster.pharmaflow.database_name
}

output "aurora_port" {
  description = "Aurora PostgreSQL connection port"
  value       = aws_rds_cluster.pharmaflow.port
}

output "aurora_security_group_id" {
  description = "Aurora database security group ID"
  value       = aws_security_group.aurora.id
}

output "aurora_subnet_group" {
  description = "Aurora database subnet group"
  value       = aws_db_subnet_group.aurora.name
}

output "aurora_instance_id" {
  description = "Primary Aurora database instance identifier"
  value       = aws_rds_cluster_instance.writer.id
}