# Nail Salon Management System - Architecture

## System Overview

The Nail Salon Management System is built using a **microservices architecture** orchestrated by **.NET Aspire**. The system leverages cloud-native patterns including SAGA for distributed transactions, CQRS for performance optimization, and event-driven communication.

## High-Level Architecture

```
┌─────────────────────────────────────────────────────────────────────────┐
│                          Client Layer                                   │
│  ┌──────────────────┐  ┌──────────────────┐  ┌──────────────────┐     │
│  │  Blazor Web App  │  │   Mobile App     │  │   Admin Portal   │     │
│  │   (Customer)     │  │     (MAUI)       │  │   (Dashboard)    │     │
│  └──────────────────┘  └──────────────────┘  └──────────────────┘     │
└─────────────────────────────────────────────────────────────────────────┘
                                  │
                                  │ HTTPS / SignalR
                                  ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                        API Gateway / BFF                                │
│                      (Backend for Frontend)                             │
└─────────────────────────────────────────────────────────────────────────┘
                                  │
                ┌─────────────────┼─────────────────┐
                │                 │                 │
                ▼                 ▼                 ▼
┌───────────────────┐  ┌──────────────────┐  ┌─────────────────┐
│  Service Catalog  │  │  Staff Management│  │  Booking API    │
│       API         │  │       API        │  │  (SAGA Orch.)   │
└───────────────────┘  └──────────────────┘  └─────────────────┘
        │                      │                      │
        │                      │                      │
        ▼                      ▼                      ▼
┌───────────────────┐  ┌──────────────────┐  ┌─────────────────┐
│   PostgreSQL      │  │   PostgreSQL     │  │   PostgreSQL    │
│  (Services DB)    │  │   (Staff DB)     │  │  (Booking DB)   │
└───────────────────┘  └──────────────────┘  └─────────────────┘
                                  │
                                  │
                ┌─────────────────┴─────────────────┐
                │                                   │
                ▼                                   ▼
┌───────────────────────┐              ┌─────────────────────┐
│    Commerce API       │              │  Notification API   │
│   (E-commerce)        │              │   (Email/SMS)       │
└───────────────────────┘              └─────────────────────┘
        │                                        │
        ▼                                        │
┌───────────────────┐                            │
│   PostgreSQL      │                            │
│  (Commerce DB)    │                            │
└───────────────────┘                            │
                                                 │
                ┌────────────────────────────────┘
                │
                ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                     Message Bus (RabbitMQ / Azure Service Bus)          │
│                         Event-Driven Communication                      │
└─────────────────────────────────────────────────────────────────────────┘
```

## Microservices Architecture

### Service Breakdown

```
┌────────────────────────────────────────────────────────────────┐
│                    NailSalonManager.AppHost                    │
│                   (.NET Aspire Orchestrator)                   │
│                                                                │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐        │
│  │   Service    │  │    Staff     │  │   Booking    │        │
│  │  Catalog API │  │   Mgmt API   │  │     API      │        │
│  └──────────────┘  └──────────────┘  └──────────────┘        │
│                                                                │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐        │
│  │  Commerce    │  │ Notification │  │   Identity   │        │
│  │     API      │  │     API      │  │     API      │        │
│  └──────────────┘  └──────────────┘  └──────────────┘        │
│                                                                │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐        │
│  │  PostgreSQL  │  │   RabbitMQ   │  │    Redis     │        │
│  │  Container   │  │  Container   │  │   (Cache)    │        │
│  └──────────────┘  └──────────────┘  └──────────────┘        │
└────────────────────────────────────────────────────────────────┘
```

## SAGA Pattern - Booking Workflow

The booking system implements the **Orchestration-based SAGA** pattern to ensure data consistency across distributed services.

```
┌─────────────────────────────────────────────────────────────────────┐
│                      Booking SAGA Orchestrator                      │
└─────────────────────────────────────────────────────────────────────┘
                              │
                              │ 1. Create Booking Request
                              ▼
                    ┌─────────────────────┐
                    │   Validate Service  │
                    │  (Service Catalog)  │
                    └─────────────────────┘
                              │
                              │ Success
                              ▼
                    ┌─────────────────────┐
                    │  Check Technician   │
                    │    Availability     │
                    │  (Staff Mgmt API)   │
                    └─────────────────────┘
                              │
                              │ Success
                              ▼
                    ┌─────────────────────┐
                    │  Reserve Time Slot  │
                    │  (Create Booking)   │
                    │   Status: Reserved  │
                    └─────────────────────┘
                              │
                              │ Success
                              ▼
                    ┌─────────────────────┐
                    │  Process Payment    │
                    │  (Payment Service)  │
                    └─────────────────────┘
                              │
                ┌─────────────┴─────────────┐
                │                           │
           Success                       Failure
                │                           │
                ▼                           ▼
    ┌─────────────────────┐    ┌─────────────────────┐
    │  Confirm Booking    │    │  Compensate:        │
    │ Status: Confirmed   │    │  - Release Slot     │
    │                     │    │  - Refund Payment   │
    │  Send Notification  │    │  - Cancel Booking   │
    └─────────────────────┘    └─────────────────────┘
```

## CQRS Pattern

Separation of read and write operations for optimal performance.

```
┌─────────────────────────────────────────────────────────────┐
│                      Client Request                         │
└─────────────────────────────────────────────────────────────┘
                    │
        ┌───────────┴───────────┐
        │                       │
        ▼                       ▼
┌───────────────┐       ┌───────────────┐
│   Commands    │       │    Queries    │
│   (Writes)    │       │    (Reads)    │
└───────────────┘       └───────────────┘
        │                       │
        ▼                       ▼
┌───────────────┐       ┌───────────────┐
│  Write Model  │       │   Read Model  │
│  (Normalized) │       │ (Denormalized)│
└───────────────┘       └───────────────┘
        │                       │
        │                       │
        ▼                       ▼
┌───────────────┐       ┌───────────────┐
│  PostgreSQL   │       │  Redis Cache  │
│  (Source DB)  │       │  (Fast Reads) │
└───────────────┘       └───────────────┘
        │
        │ Events
        ▼
┌───────────────────────┐
│    Message Bus        │
│  (Event Publishing)   │
└───────────────────────┘
```

## Event-Driven Architecture

```
┌──────────────┐         ┌──────────────┐         ┌──────────────┐
│  Booking API │         │  Staff API   │         │ Commerce API │
│              │         │              │         │              │
│  Publishes:  │         │  Publishes:  │         │  Publishes:  │
│  - BookingCreated     │  - ShiftUpdated        │  - OrderPlaced│
│  - BookingCancelled   │  - TechAdded           │  - OrderShipped│
└──────┬───────┘         └──────┬───────┘         └──────┬───────┘
       │                        │                        │
       └────────────────────────┼────────────────────────┘
                                │
                                ▼
                ┌───────────────────────────────┐
                │      Message Bus (RabbitMQ)   │
                │                               │
                │  Topics:                      │
                │  - booking.events             │
                │  - staff.events               │
                │  - commerce.events            │
                └───────────────┬───────────────┘
                                │
                ┌───────────────┼───────────────┐
                │               │               │
                ▼               ▼               ▼
        ┌──────────────┐ ┌──────────────┐ ┌──────────────┐
        │ Notification │ │  Analytics   │ │   Audit      │
        │    Service   │ │   Service    │ │   Service    │
        └──────────────┘ └──────────────┘ └──────────────┘
```

## Data Flow - Appointment Booking

```
Customer (Web UI)
    │
    │ 1. Select Service, Technician, Date/Time
    ▼
┌─────────────────────┐
│   Blazor Web App    │
└─────────────────────┘
    │
    │ 2. POST /api/bookings
    ▼
┌─────────────────────┐
│   Booking API       │
│   (SAGA Start)      │
└─────────────────────┘
    │
    │ 3. Validate Service
    ▼
┌─────────────────────┐
│ Service Catalog API │
└─────────────────────┘
    │
    │ 4. Check Availability
    ▼
┌─────────────────────┐
│  Staff Mgmt API     │
└─────────────────────┘
    │
    │ 5. Reserve Slot (Optimistic Lock)
    ▼
┌─────────────────────┐
│   Booking DB        │
│ Status: Reserved    │
└─────────────────────┘
    │
    │ 6. Process Payment
    ▼
┌─────────────────────┐
│  Payment Service    │
└─────────────────────┘
    │
    │ 7. Publish Event: BookingConfirmed
    ▼
┌─────────────────────┐
│    Message Bus      │
└─────────────────────┘
    │
    ├─────────────────────┬─────────────────────┐
    │                     │                     │
    ▼                     ▼                     ▼
┌──────────┐      ┌──────────┐        ┌──────────┐
│ Email    │      │  SMS     │        │ Push     │
│ Service  │      │ Service  │        │ Notif.   │
└──────────┘      └──────────┘        └──────────┘
```

## Database Schema (Simplified)

```
┌─────────────────────┐       ┌─────────────────────┐
│     Customers       │       │    Technicians      │
├─────────────────────┤       ├─────────────────────┤
│ Id (PK)             │       │ Id (PK)             │
│ FirstName           │       │ FirstName           │
│ LastName            │       │ LastName            │
│ Email               │       │ Email               │
│ Phone               │       │ Specialties         │
│ LoyaltyPoints       │       │ HiredDate           │
└─────────┬───────────┘       └─────────┬───────────┘
          │                             │
          │                             │
          └──────────┬──────────────────┘
                     │
                     │
            ┌────────▼────────┐
            │  Appointments   │
            ├─────────────────┤
            │ Id (PK)         │
            │ CustomerId (FK) │
            │ TechnicianId(FK)│
            │ ServiceId (FK)  │
            │ ScheduledDate   │
            │ Status          │
            │ Price           │
            └─────────────────┘
                     │
                     │
            ┌────────▼────────┐
            │    Services     │
            ├─────────────────┤
            │ Id (PK)         │
            │ Name            │
            │ Duration        │
            │ Price           │
            │ CategoryId (FK) │
            └─────────────────┘
```

## Deployment Architecture (Azure)

```
┌─────────────────────────────────────────────────────────────────┐
│                        Azure Cloud                              │
│                                                                 │
│  ┌───────────────────────────────────────────────────────┐     │
│  │              Azure Front Door (CDN)                   │     │
│  └───────────────────────────────────────────────────────┘     │
│                            │                                    │
│  ┌─────────────────────────┴─────────────────────────┐         │
│  │                                                     │         │
│  ▼                                                     ▼         │
│  ┌─────────────────────┐              ┌─────────────────────┐  │
│  │  Azure Container    │              │   Azure Static      │  │
│  │      Apps           │              │   Web Apps          │  │
│  │  (Microservices)    │              │  (Blazor WASM)      │  │
│  └─────────────────────┘              └─────────────────────┘  │
│            │                                                    │
│  ┌─────────┴──────────────────────────────┐                    │
│  │                                        │                    │
│  ▼                                        ▼                    │
│  ┌─────────────────────┐    ┌─────────────────────┐           │
│  │  Azure Database     │    │  Azure Service Bus  │           │
│  │  for PostgreSQL     │    │  (Message Queue)    │           │
│  └─────────────────────┘    └─────────────────────┘           │
│                                                                 │
│  ┌─────────────────────┐    ┌─────────────────────┐           │
│  │  Azure Key Vault    │    │  Azure Redis Cache  │           │
│  │  (Secrets)          │    │  (Distributed Cache)│           │
│  └─────────────────────┘    └─────────────────────┘           │
│                                                                 │
│  ┌─────────────────────┐    ┌─────────────────────┐           │
│  │ Application Insights│    │  Azure Monitor      │           │
│  │  (Telemetry)        │    │  (Logging/Alerts)   │           │
│  └─────────────────────┘    └─────────────────────┘           │
└─────────────────────────────────────────────────────────────────┘
```

## Security Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Client Application                       │
└─────────────────────────────────────────────────────────────┘
                            │
                            │ 1. Login Request
                            ▼
                ┌─────────────────────┐
                │  Identity Server    │
                │  (OAuth 2.0/OIDC)   │
                └─────────────────────┘
                            │
                            │ 2. JWT Token
                            ▼
                ┌─────────────────────┐
                │   API Gateway       │
                │  (Token Validation) │
                └─────────────────────┘
                            │
                            │ 3. Authorized Request
                            ▼
                ┌─────────────────────┐
                │  Microservices      │
                │  (Role-based Auth)  │
                └─────────────────────┘
                            │
                            │ 4. Audit Log
                            ▼
                ┌─────────────────────┐
                │   Audit Service     │
                │  (Compliance)       │
                └─────────────────────┘
```

## Technology Stack Summary

| Layer                | Technology                          |
|----------------------|-------------------------------------|
| **Orchestration**    | .NET Aspire                         |
| **Backend**          | ASP.NET Core 9.0 Web API            |
| **Frontend**         | Blazor WebAssembly                  |
| **Database**         | PostgreSQL                          |
| **Caching**          | Redis                               |
| **Messaging**        | RabbitMQ / Azure Service Bus        |
| **Authentication**   | ASP.NET Core Identity / OAuth 2.0   |
| **API Documentation**| Swagger / OpenAPI                   |
| **Monitoring**       | Application Insights / OpenTelemetry|
| **Cloud Platform**   | Azure                               |
| **CI/CD**            | GitHub Actions / Azure DevOps       |

## Key Design Patterns

1. **SAGA Pattern**: Distributed transaction management for booking workflow
2. **CQRS**: Separate read/write models for performance
3. **Event Sourcing**: Audit trail and state reconstruction
4. **Repository Pattern**: Data access abstraction
5. **Unit of Work**: Transaction management
6. **Outbox Pattern**: Reliable event publishing
7. **Circuit Breaker**: Fault tolerance
8. **API Gateway**: Single entry point for clients
9. **Service Discovery**: Dynamic service location via Aspire
10. **Health Checks**: Service monitoring and auto-recovery
