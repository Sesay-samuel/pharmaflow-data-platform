# Aurora PostgreSQL database cluster
resource "aws_rds_cluster" "pharmaflow" {
  cluster_identifier = var.cluster_identifier

  engine         = "aurora-postgresql"
  engine_mode    = "provisioned"
  engine_version = var.aurora_engine_version

  database_name   = var.database_name
  master_username = var.master_username
  port            = 5432

  # AWS-managed credentials in Secrets Manager
  manage_master_user_password = true

  # Encryption at rest
  storage_encrypted = true

  # Private networking
  db_subnet_group_name = aws_db_subnet_group.aurora.name

  vpc_security_group_ids = [
    aws_security_group.aurora.id
  ]

  # Backup and recovery
  backup_retention_period = var.backup_retention_period

  preferred_backup_window      = "02:00-03:00"
  preferred_maintenance_window = "sun:04:00-sun:05:00"

  copy_tags_to_snapshot = true

  # Database protection
  deletion_protection       = true
  skip_final_snapshot       = false
  final_snapshot_identifier = "${var.cluster_identifier}-final"

  # PostgreSQL monitoring
  enabled_cloudwatch_logs_exports = [
    "postgresql"
  ]

  apply_immediately = false

  tags = {
    Name = "pharmaflow-aurora-cluster"
  }
}

# Primary Aurora database instance
resource "aws_rds_cluster_instance" "writer" {
  identifier         = "${var.cluster_identifier}-writer"
  cluster_identifier = aws_rds_cluster.pharmaflow.id

  engine         = aws_rds_cluster.pharmaflow.engine
  engine_version = aws_rds_cluster.pharmaflow.engine_version

  instance_class = var.db_instance_class

  db_subnet_group_name = aws_db_subnet_group.aurora.name

  # Prevent public database access
  publicly_accessible = false

  auto_minor_version_upgrade = true
  apply_immediately          = false

  tags = {
    Name = "pharmaflow-aurora-writer"
    Role = "Writer"
  }
}