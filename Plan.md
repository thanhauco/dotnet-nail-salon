# Nail Salon Management System - Master Plan

## 🎯 Project Overview
A modern, cloud-native Nail Salon Management System built with **.NET Aspire**, **Azure**, and **Cloud Design Patterns**. This system demonstrates enterprise-grade architecture with microservices, SAGA orchestration, and e-commerce capabilities.

## 🏗️ Architecture

### Technology Stack
- **Framework**: .NET 9 / .NET Aspire
- **Frontend**: Blazor WebAssembly
- **Backend**: ASP.NET Core Web API (Microservices)
- **Database**: PostgreSQL / SQL Server
- **Messaging**: RabbitMQ / Azure Service Bus (via MassTransit)
- **Cloud**: Azure (Service Bus, Key Vault, Container Apps)
- **Patterns**: SAGA, CQRS, Outbox, Event Sourcing

### Core Services Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Aspire AppHost                           │
│                  (Orchestration Layer)                      │
└─────────────────────────────────────────────────────────────┘
                            │
        ┌───────────────────┼───────────────────┐
        │                   │                   │
┌───────▼────────┐  ┌──────▼──────┐  ┌────────▼─────────┐
│  Service       │  │   Staff     │  │    Booking       │
│  Catalog API   │  │   Mgmt API  │  │    API (SAGA)    │
└────────────────┘  └─────────────┘  └──────────────────┘
        │                   │                   │
        └───────────────────┼───────────────────┘
                            │
                    ┌───────▼────────┐
                    │  Commerce API  │
                    │  (E-commerce)  │
                    └────────────────┘
```

## 📋 Feature Breakdown

### Phase 1: Foundation (Week 1)
- [x] Project initialization
- [ ] .NET Aspire solution setup
- [ ] Domain entities design
- [ ] Database schema & migrations
- [ ] Repository pattern implementation

### Phase 2: Core Services (Week 2)
- [ ] **Service Catalog API**
  - Manage nail services (Manicure, Pedicure, Gel, Nail Art)
  - Pricing & duration management
  - Category management
  
- [ ] **Staff Management API**
  - Technician profiles
  - Shift scheduling
  - Skill/specialty tracking
  - Availability management

### Phase 3: Booking System with SAGA (Week 2-3)
- [ ] **Booking API (SAGA Orchestrator)**
  - Appointment creation workflow
  - State management: `Pending → Reserved → Paid → Confirmed`
  - Compensation logic (rollback on failure)
  - Integration with Staff & Service APIs
  - Notification service integration

### Phase 4: E-commerce Module (Week 3)
- [ ] **Commerce API**
  - Product catalog (nail polish, kits, accessories)
  - Inventory management
  - Shopping cart
  - Order processing
  - Payment integration (Stripe/PayPal simulation)

### Phase 5: Frontend (Week 3-4)
- [ ] **Blazor Web Application**
  - Modern, responsive UI with Tailwind CSS
  - Dashboard for salon owners
  - Customer booking portal
  - Staff schedule view
  - E-commerce shop
  - Real-time updates (SignalR)

### Phase 6: Event-Driven Architecture (Week 3-4)
- [ ] **Domain Events Implementation**
  - Define domain event base class
  - Implement event dispatcher
  - Create domain event handlers
  
- [ ] **Integration Events with MassTransit**
  - Setup RabbitMQ/Azure Service Bus
  - Configure MassTransit
  - Implement event publishers
  - Create event consumers
  
- [ ] **Outbox Pattern**
  - Create OutboxMessage table
  - Implement outbox writer
  - Background job for publishing

### Phase 7: Cloud Integration (Week 4)
- [ ] Azure Service Bus integration
- [ ] Azure Key Vault for secrets
- [ ] Application Insights for monitoring
- [ ] Container deployment preparation
- [ ] Distributed tracing with OpenTelemetry

## 🎨 UI/UX Design Principles
- **Modern & Clean**: Minimalist design with vibrant accent colors
- **Responsive**: Mobile-first approach
- **Accessible**: WCAG 2.1 AA compliance
- **Fast**: Optimized loading with lazy loading & caching

## 🔄 Cloud Design Patterns

### SAGA Pattern (Booking Flow)
```
1. Reserve Time Slot (Staff API)
   ↓ Success
2. Create Booking Record (Booking API)
   ↓ Success
3. Process Payment (Payment Service)
   ↓ Success
4. Send Confirmation (Notification Service)
   ↓ Success
5. CONFIRMED

If any step fails → Compensation:
- Release time slot
- Cancel booking
- Refund payment
```

### Event-Driven Architecture

The system uses **Domain Events** and **Integration Events** for loose coupling and scalability.

#### Domain Events (Internal)
- `AppointmentCreatedEvent`
- `AppointmentConfirmedEvent`
- `AppointmentCancelledEvent`
- `CustomerRegisteredEvent`
- `OrderPlacedEvent`
- `PaymentProcessedEvent`

#### Integration Events (Cross-Service)
- Published via **RabbitMQ** or **Azure Service Bus**
- Consumed by multiple microservices
- Enable asynchronous communication

#### Event Flow Example
```
Booking API
    │
    │ 1. Create Appointment
    ▼
[AppointmentCreatedEvent]
    │
    ├──────────────┬──────────────┬──────────────┐
    │              │              │              │
    ▼              ▼              ▼              ▼
Notification   Analytics    Audit Log    Loyalty
  Service       Service       Service     Service
    │              │              │              │
    ├─ Email       ├─ Update      ├─ Record      ├─ Award
    ├─ SMS         │  Dashboard   │  Action      │  Points
    └─ Push        └─ Metrics     └─ Timestamp   └─ Update
```

#### Event Handlers
- **MassTransit** for message routing
- **Retry policies** for fault tolerance
- **Dead letter queues** for failed messages
- **Idempotency** to prevent duplicate processing

#### Benefits
- **Decoupling**: Services don't need direct dependencies
- **Scalability**: Independent service scaling
- **Resilience**: Async processing with retry logic
- **Audit Trail**: Complete event history

### CQRS Pattern
- Separate read/write models for high-performance queries
- Optimized read models for dashboard analytics
- Event sourcing for write model
- Materialized views for read model

### Outbox Pattern
- Reliable event publishing
- Transactional consistency
- Ensures events are published atomically with database changes
- Background worker polls outbox table and publishes events

## 📊 Database Schema (High-Level)

### Core Entities
- **Service**: Id, Name, Description, Duration, Price, CategoryId
- **Technician**: Id, Name, Email, Phone, Skills[], Shifts[]
- **Appointment**: Id, CustomerId, TechnicianId, ServiceId, DateTime, Status
- **Customer**: Id, Name, Email, Phone, LoyaltyPoints
- **Product**: Id, Name, Description, Price, Stock, CategoryId
- **Order**: Id, CustomerId, Items[], TotalAmount, Status

## 🧪 Testing Strategy
- **Unit Tests**: Domain logic, business rules
- **Integration Tests**: API endpoints, database operations
- **E2E Tests**: Booking flow, checkout process
- **Load Tests**: Performance under concurrent bookings

## 🚀 Deployment Strategy
- **Local**: Aspire Dashboard for development
- **Staging**: Azure Container Apps
- **Production**: Azure Kubernetes Service (AKS) or Container Apps

## 📅 Timeline
- **Week 1**: Foundation & Core Services
- **Week 2**: Booking SAGA & Staff Management
- **Week 3**: E-commerce & Frontend
- **Week 4**: Cloud Integration & Polish

## 🎯 Success Criteria
- ✅ Fully functional booking system with SAGA
- ✅ E-commerce with cart & checkout
- ✅ Modern, responsive UI
- ✅ Cloud-ready architecture
- ✅ Comprehensive test coverage (>80%)
