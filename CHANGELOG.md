# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] - 2023-04-01

### Added
- Initial project setup with .NET Aspire
- Domain entities: Service, Technician, Customer, Appointment, Product, Order
- EF Core with PostgreSQL database
- Repository pattern and Unit of Work
- Domain events infrastructure
- FluentValidation for DTOs
- Custom exception handling
- REST API controllers for all entities
- Blazor Web UI with modern dashboard
- Appointments management page
- Services management page
- Database seeder with sample data
- Aspire AppHost configuration with PostgreSQL, RabbitMQ, Redis
- API documentation
- Deployment guide
- Contributing guidelines

### Features
- **Service Management**: CRUD operations for nail services
- **Appointment Booking**: Create, view, and manage appointments
- **Customer Management**: Track customers with loyalty points
- **E-commerce**: Product catalog and order management
- **Staff Management**: Technician scheduling and availability
- **Event-Driven Architecture**: Domain events for loose coupling

### Technical Highlights
- Clean Architecture with Domain-Driven Design
- CQRS pattern ready
- Event sourcing foundation
- Cloud-ready with Azure integration
- Modern UI with gradient cards and animations
- Responsive design
- Health checks and monitoring

## [0.0.1] - 2023-03-03

### Added
- Project initialization
- README and initial documentation
