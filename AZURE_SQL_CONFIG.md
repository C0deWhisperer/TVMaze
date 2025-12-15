# Azure SQL Configuration Guide

## Overview

The TVMaze solution is configured with a **single source of truth** for database configuration in the AppHost. The AppHost automatically detects and uses either:

1. **Azure SQL Database** (if connection string is configured)
2. **Local SQL Server container** (default for local development with Docker/Podman)

## Local Development with Docker/Podman (Default)

Just run:

```bash
cd src/TVMaze.AppHost
dotnet run
```

The AppHost will automatically start a SQL Server container.

## Using Azure SQL Database

### Option 1: User Secrets (Recommended for Local Development)

```bash
cd src/TVMaze.AppHost
dotnet user-secrets set "ConnectionStrings:tvmazedb" "Server=dwecmhosprogrammingassignment.database.windows.net;Database=Assignment-Backend;User Id=mcahill;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;"
```

### Option 2: Environment Variable

**PowerShell:**
```powershell
$env:ConnectionStrings__tvmazedb="Server=dwecmhosprogrammingassignment.database.windows.net;Database=Assignment-Backend;User Id=mcahill;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;"
```

## Database Migrations

### Apply Migrations to Azure SQL

```powershell
cd src/TVMaze.Data

# Set connection string temporarily
$env:ConnectionStrings__tvmazedb="Server=dwecmhosprogrammingassignment.database.windows.net;Database=Assignment-Backend;User Id=mcahill;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;"

# Apply migrations
dotnet ef database update
```

Or use the connection string directly:

```powershell
dotnet ef database update --connection "Server=dwecmhosprogrammingassignment.database.windows.net;Database=Assignment-Backend;User Id=mcahill;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;"
```

### Create New Migration

```powershell
cd src/TVMaze.Data
dotnet ef migrations add MigrationName
```

## Running the Application

Once configured, simply run the AppHost:

```bash
cd src/TVMaze.AppHost
dotnet run
```

The AppHost will:
1. Detect the Azure SQL connection string
2. Configure and start Shows.API and Scraper.Worker
3. Automatically propagate the connection string to both services
4. Apply database migrations on first run