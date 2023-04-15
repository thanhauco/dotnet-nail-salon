# Nail Salon Management System

A modern, distributed Nail Salon Management System built with **.NET Aspire**, **Azure**, and **Cloud Native Patterns**.

## ✨ Features

### Completed
- ✅ Service catalog management with categories
- ✅ Appointment booking system
- ✅ Customer management with loyalty points
- ✅ Staff/technician scheduling
- ✅ E-commerce product catalog
- ✅ Order processing
- ✅ Modern Blazor UI with gradient design
- ✅ Event-driven architecture foundation
- ✅ Repository pattern and Unit of Work
- ✅ FluentValidation for DTOs
- ✅ Comprehensive API documentation

### In Progress
- 🚧 SAGA orchestrator for distributed transactions
- 🚧 SignalR for real-time updates
- 🚧 Azure cloud integration

## Tech Stack
- **Framework**: .NET 8 / .NET Aspire
- **Cloud**: Azure (Service Bus, Key Vault, Container Apps)
- **Database**: PostgreSQL / SQL Server
- **Messaging**: MassTransit (RabbitMQ / Azure Service Bus)

## 🚀 Getting Started

### Prerequisites
- .NET 9 SDK
- Docker Desktop
- PostgreSQL (or use Docker container)

### Running the Application
```bash
# Clone the repository
git clone <repository-url>
cd dotnet-nail-salon

# Install Aspire workload
dotnet workload install aspire

# Run with Aspire
cd NailSalonManager.AppHost
dotnet run
```

Access:
- **Web UI**: http://localhost:5001
- **API**: http://localhost:5000/swagger
- **Aspire Dashboard**: http://localhost:15000

## 📚 Documentation
- [Architecture](Architecture.md) - System architecture and design patterns
- [API Documentation](API_DOCUMENTATION.md) - Complete API reference
- [Deployment Guide](DEPLOYMENT.md) - Local and Azure deployment
- [Contributing](CONTRIBUTING.md) - Development guidelines
- [Changelog](CHANGELOG.md) - Version history
