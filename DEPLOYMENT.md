# Deployment Guide

## Prerequisites
- .NET 9 SDK
- Docker Desktop
- PostgreSQL (or use Docker container)
- Azure CLI (for cloud deployment)

## Local Development

### 1. Clone Repository
```bash
git clone <repository-url>
cd dotnet-nail-salon
```

### 2. Install .NET Aspire Workload
```bash
dotnet workload install aspire
```

### 3. Run with Aspire
```bash
cd NailSalonManager.AppHost
dotnet run
```

This will start:
- API Service (http://localhost:5000)
- Web Frontend (http://localhost:5001)
- Aspire Dashboard (http://localhost:15000)
- PostgreSQL container
- RabbitMQ container
- Redis container

### 4. Access Applications
- **Web UI**: http://localhost:5001
- **API**: http://localhost:5000/swagger
- **Aspire Dashboard**: http://localhost:15000

## Database Setup

### Run Migrations
```bash
cd NailSalonManager.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../NailSalonManager.ApiService
dotnet ef database update --startup-project ../NailSalonManager.ApiService
```

### Seed Data
The database will be automatically seeded on first run with:
- Service categories and services
- Product categories and products
- Sample technicians
- Sample customers

## Azure Deployment

### 1. Create Azure Resources
```bash
# Login to Azure
az login

# Create resource group
az group create --name rg-nailsalon --location eastus

# Create Container Apps environment
az containerapp env create \
  --name nailsalon-env \
  --resource-group rg-nailsalon \
  --location eastus
```

### 2. Deploy with Aspire
```bash
azd init
azd up
```

### 3. Configure Secrets
```bash
# Create Key Vault
az keyvault create \
  --name kv-nailsalon \
  --resource-group rg-nailsalon \
  --location eastus

# Add connection strings
az keyvault secret set \
  --vault-name kv-nailsalon \
  --name "ConnectionStrings--DefaultConnection" \
  --value "<your-connection-string>"
```

## Environment Variables

### Development
```
ASPNETCORE_ENVIRONMENT=Development
ConnectionStrings__DefaultConnection=Host=localhost;Database=NailSalonDb;Username=postgres;Password=postgres
```

### Production
```
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=<from-azure-keyvault>
```

## Monitoring

### Application Insights
- Configured automatically with Aspire
- View telemetry in Azure Portal

### Health Checks
- API: http://localhost:5000/health
- Web: http://localhost:5001/health

## Troubleshooting

### Port Already in Use
```bash
# Find process using port
lsof -i :5000
# Kill process
kill -9 <PID>
```

### Database Connection Issues
- Ensure PostgreSQL container is running
- Check connection string in appsettings.json
- Verify firewall rules

### Aspire Dashboard Not Loading
- Clear browser cache
- Restart Aspire AppHost
- Check Docker Desktop is running
