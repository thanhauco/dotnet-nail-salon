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

### Phase 6: Cloud Integration (Week 4)
- [ ] Azure Service Bus integration
- [ ] Azure Key Vault for secrets
- [ ] Application Insights for monitoring
- [ ] Container deployment preparation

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

### CQRS Pattern
- Separate read/write models for high-performance queries
- Optimized read models for dashboard analytics

### Outbox Pattern
- Reliable event publishing
- Transactional consistency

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
