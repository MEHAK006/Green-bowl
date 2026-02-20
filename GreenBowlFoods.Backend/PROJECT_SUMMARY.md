# GreenBowl Foods Backend System

Food Manufacturing ERP & Traceability Platform

---

## 1. Project Overview

GreenBowl Foods Backend is a RESTful ASP.NET Core Web API designed to manage food production, quality inspection, inventory, and product traceability in a food manufacturing environment. The system tracks the lifecycle of food products from raw material intake to final shipment, ensuring safety compliance and operational transparency.

The architecture follows Clean Architecture principles with strict separation of concerns across Domain, Infrastructure, and Web layers.

---

## 2. Technology Stack

* ASP.NET Core Web API
* Entity Framework Core
* SQLite (local development) / SQL Server compatible
* JWT Authentication
* Swagger API Documentation
* Clean Architecture Pattern
* Repository & Unit of Work Pattern

Target Frameworks:

* .NET 8.0 (Primary)
* .NET 10.0 (SDK build artifacts)

---

## 3. System Architecture

The application is divided into three logical layers:

### 3.1 Domain Layer (Core Business Logic)

Contains entities representing the business model and manufacturing workflow.

Key Concepts Covered:

* Production lifecycle tracking
* HACCP and Critical Control Points (CCP)
* Inventory management
* Order and shipment management
* Quality inspection workflow
* Product traceability

Total Domain Entities: 26

Examples:

* ProductionBatch
* ProductionLot
* RawMaterial
* FinishedGoodsInventory
* QualityTest
* InboundInspection
* OutboundInspection
* Shipment
* Invoice
* User

The domain layer contains no database or framework dependencies.

---

### 3.2 Infrastructure Layer (Data Access Layer)

Responsible for database communication using Entity Framework Core.

Components:

* GreenBowlDbContext
* Generic Repository
* Specialized Repositories
* Unit of Work

Repository Pattern ensures abstraction of database operations.
Unit of Work ensures transaction consistency across operations.

Supported Databases:

* SQLite (included for demo)
* SQL Server (production compatible)

---

### 3.3 Web Layer (API Layer)

Implements REST endpoints and handles authentication and request processing.

Controllers:

* AuthController
* InventoryController
* ProductionController
* QualityController
* TraceabilityController

DTO Models:

* AuthModels
* InventoryModels
* ProductionModels
* QualityModels

Features:

* JWT-based login authentication
* Request validation
* Data transfer isolation using DTOs
* Swagger interactive API testing

---

## 4. Core Functional Modules

### 4.1 Production Management

* Create and manage production batches
* Manage production lots
* Link ingredients to batches

### 4.2 Inventory Management

* Raw material inventory tracking
* Finished goods stock tracking
* Warehouse visibility

### 4.3 Quality & Safety

* Inbound inspection
* Outbound inspection
* Critical Control Point monitoring
* X-Ray checks
* Laboratory quality tests

### 4.4 Traceability System

Tracks product journey:
Raw Material → Batch → Lot → Shipment → Customer

Supports recall capability and compliance auditing.

### 4.5 Authentication & Security

* User login
* JWT token generation
* Secure endpoints

---

## 5. Database

The project includes a preconfigured SQLite database for demonstration purposes.

The schema supports relational mapping between production, inspection, and shipment entities, enabling full forward and backward traceability.

---

## 6. Design Patterns Used

* Clean Architecture
* Repository Pattern
* Unit of Work Pattern
* DTO Pattern
* Dependency Injection

Benefits:

* Scalability
* Maintainability
* Testability
* Database independence

---

## 7. Project Statistics

| Component                  | Count  |
| -------------------------- | ------ |
| Domain Entities            | 26     |
| Controllers                | 5      |
| Repository Interfaces      | 6      |
| Repository Implementations | 6      |
| DbContext                  | 1      |
| DTO Model Files            | 4      |
| Database                   | SQLite |

---

## 8. Conclusion

GreenBowl Foods Backend is a modular and scalable enterprise-style backend system designed for food manufacturing operations. The system ensures production tracking, quality monitoring, and regulatory traceability using industry-standard architectural practices.

The project demonstrates real-world backend engineering concepts beyond CRUD operations and is suitable for enterprise ERP-style applications.
