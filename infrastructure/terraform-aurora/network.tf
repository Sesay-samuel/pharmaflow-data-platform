# Look up existing database subnets
data "aws_subnet" "private" {
  for_each = toset(var.private_subnet_ids)

  id = each.value
}

# Look up the application security group
data "aws_security_group" "application" {
  id = var.application_security_group_id
}

# Aurora database subnet group
resource "aws_db_subnet_group" "aurora" {
  name        = "pharmaflow-aurora-subnet-group"
  description = "Private subnets for PharmaFlow Aurora PostgreSQL"

  subnet_ids = var.private_subnet_ids

  lifecycle {
    precondition {
      condition = alltrue([
        for subnet in data.aws_subnet.private :
        subnet.vpc_id == var.vpc_id
      ])

      error_message = "All database subnets must belong to the selected VPC."
    }

    precondition {
      condition = length(distinct([
        for subnet in data.aws_subnet.private :
        subnet.availability_zone
      ])) >= 2

      error_message = "Aurora requires subnets in at least two availability zones."
    }

    precondition {
      condition = alltrue([
        for subnet in data.aws_subnet.private :
        !subnet.map_public_ip_on_launch
      ])

      error_message = "Database subnets must not automatically assign public IP addresses."
    }
  }

  tags = {
    Name = "pharmaflow-aurora-subnet-group"
  }
}

# Aurora security group
resource "aws_security_group" "aurora" {
  name_prefix = "pharmaflow-aurora-"
  description = "Restricted PostgreSQL access for PharmaFlow"
  vpc_id      = var.vpc_id

  lifecycle {
    precondition {
      condition = (
        data.aws_security_group.application.vpc_id == var.vpc_id
      )

      error_message = "The application security group must belong to the selected VPC."
    }
  }

  tags = {
    Name = "pharmaflow-aurora-sg"
  }
}

# Allow PostgreSQL traffic from the application only
resource "aws_vpc_security_group_ingress_rule" "postgresql" {
  security_group_id = aws_security_group.aurora.id

  referenced_security_group_id = data.aws_security_group.application.id

  ip_protocol = "tcp"
  from_port   = 5432
  to_port     = 5432

  description = "Allow PostgreSQL access from PharmaFlow application"
}