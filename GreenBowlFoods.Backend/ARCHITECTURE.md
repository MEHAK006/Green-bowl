# System Architecture

## Green Bowl Foods Digital Management System

---

## 🏗️ Architecture Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                       Client Applications                        │
│  (Web Browser, Mobile App, External Systems via REST API)       │
└─────────────────────┬───────────────────────────────────────────┘
                      │
                      │ HTTPS / JSON
                      │
┌─────────────────────▼───────────────────────────────────────────┐
│                   WEB LAYER (ASP.NET MVC)                        │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │  Controllers (API Endpoints)                                 │ │
│ │  - AuthController                                            │ │
│ │  - InventoryController                                       │ │
│ │  - ProductionController                                      │ │
│ │  - QualityController                                         │ │
│ │  - TraceabilityController                                    │ │
│ │  - ShippingController                                        │ │
│ └─────────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │  Middleware                                                  │ │
│ │  - JWT Authentication                                        │ │
│ │  - Role-based Authorization                                  │ │
│ │  - CORS Policy                                               │ │
│ │  - Exception Handling                                        │ │
│ └─────────────────────────────────────────────────────────────┘ │
└─────────────────────┬───────────────────────────────────────────┘
                      │
                      │ Service Calls
                      │
┌─────────────────────▼───────────────────────────────────────────┐
│              APPLICATION LAYER (Business Logic)                  │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │  Core Services                                               │ │
│ │  ┌──────────────────┐  ┌──────────────────┐                 │ │
│ │  │  AuthService     │  │  AuditService    │                 │ │
│ │  └──────────────────┘  └──────────────────┘                 │ │
│ │  ┌──────────────────┐  ┌──────────────────┐                 │ │
│ │  │ LotGeneration    │  │  Inventory       │                 │ │
│ │  │    Service       │  │    Service       │                 │ │
│ │  └──────────────────┘  └──────────────────┘                 │ │
│ │  ┌──────────────────┐  ┌──────────────────┐                 │ │
│ │  │  Production      │  │  Quality         │                 │ │
│ │  │    Service       │  │    Service       │                 │ │
│ │  └──────────────────┘  └──────────────────┘                 │ │
│ │  ┌──────────────────┐  ┌──────────────────┐                 │ │
│ │  │  Shipping        │  │  Traceability    │                 │ │
│ │  │    Service       │  │    Service       │                 │ │
│ │  └──────────────────┘  └──────────────────┘                 │ │
│ └─────────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │  Validators & Business Rules                                │ │
│ │  - Temperature Validation                                    │ │
│ │  - FIFO Enforcement                                          │ │
│ │  - Quantity Validation                                       │ │
│ │  - Date Validation                                           │ │
│ └─────────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │  Background Jobs                                             │ │
│ │  - Expiry Monitor (Every 24 hours)                           │ │
│ │  - Low Stock Monitor (Every 6 hours)                         │ │
│ └─────────────────────────────────────────────────────────────┘ │
└─────────────────────┬───────────────────────────────────────────┘
                      │
                      │ Repository Pattern
                      │
┌─────────────────────▼───────────────────────────────────────────┐
│            INFRASTRUCTURE LAYER (Data Access)                    │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │  Unit of Work                                                │ │
│ │  - Transaction Management                                    │ │
│ │  - SaveChanges Coordination                                  │ │
│ └─────────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │  Generic Repository<T>                                       │ │
│ │  - CRUD Operations                                           │ │
│ │  - Query Methods                                             │ │
│ └─────────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │  Specialized Repositories                                    │ │
│ │  - RawMaterialInventoryRepository (FIFO logic)               │ │
│ │  - ProductionLotRepository (Lot generation)                  │ │
│ │  - ProductionBatchRepository (Batch numbering)               │ │
│ │  - FinishedGoodsInventoryRepository                          │ │
│ └─────────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │  Entity Framework Core DbContext                             │ │
│ │  - Entity Configurations                                     │ │
│ │  - Relationship Mappings                                     │ │
│ │  - Indexes & Constraints                                     │ │
│ └─────────────────────────────────────────────────────────────┘ │
└─────────────────────┬───────────────────────────────────────────┘
                      │
                      │ ADO.NET / EF Core
                      │
┌─────────────────────▼───────────────────────────────────────────┐
│                      DOMAIN LAYER (Entities)                     │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │  Pure POCO Classes (26 Entities)                             │ │
│ │  - Supplier, RawMaterial, RawMaterialInventory               │ │
│ │  - Product, Recipe, RecipeIngredient                         │ │
│ │  - ProductionLot, ProductionBatch, BatchIngredient           │ │
│ │  - Equipment, EquipmentInspection                            │ │
│ │  - XRayCheck, ProcessingCCP, QualityTest                     │ │
│ │  - FinishedGoodsInventory                                    │ │
│ │  - Customer, Order, OrderItem                                │ │
│ │  - Shipment, ShipmentItem, InboundShipment                   │ │
│ │  - InboundInspection, OutboundInspection                     │ │
│ │  - Invoice, User, AuditLog                                   │ │
│ └─────────────────────────────────────────────────────────────┘ │
└─────────────────────┬───────────────────────────────────────────┘
                      │
                      │ SQL Queries
                      │
┌─────────────────────▼───────────────────────────────────────────┐
│                     DATABASE (SQL Server)                        │
│  ┌────────────────┐  ┌────────────────┐  ┌────────────────┐    │
│  │   Suppliers    │  │  RawMaterials  │  │   Products     │    │
│  └────────────────┘  └────────────────┘  └────────────────┘    │
│  ┌────────────────┐  ┌────────────────┐  ┌────────────────┐    │
│  │  Inventories   │  │    Batches     │  │  Shipments     │    │
│  └────────────────┘  └────────────────┘  └────────────────┘    │
│  ┌────────────────┐  ┌────────────────┐  ┌────────────────┐    │
│  │ Quality Checks │  │     Orders     │  │   AuditLogs    │    │
│  └────────────────┘  └────────────────┘  └────────────────┘    │
└─────────────────────────────────────────────────────────────────┘
```

---

## 🔄 Data Flow Example: Production Batch

```
1. User Request
   ↓
2. AuthController validates JWT
   ↓
3. ProductionController receives request
   ↓
4. ProductionService.CreateBatch()
   ├── LotGenerationService.GenerateBatchNumber()
   │   └── Queries existing batches via Repository
   ├── Validates recipe exists
   ├── Creates ProductionBatch entity
   └── UnitOfWork.SaveChanges()
       └── AuditService.LogAsync()
   ↓
5. Response to client
```

---

## 🔄 Data Flow Example: FIFO Inventory Deduction

```
1. Production batch needs ingredients
   ↓
2. ProductionService.RecordBatchUsage()
   ↓
3. InventoryService.DeductInventoryFIFO()
   ├── RawMaterialInventoryRepository.GetAvailableStockFIFO()
   │   └── Query: ORDER BY ReceivedDate, ExpiryDate
   ├── Loop through FIFO stock:
   │   ├── Calculate deduction quantity
   │   ├── Create BatchIngredient record
   │   └── Update RawMaterialInventory quantity
   └── UnitOfWork.SaveChanges()
   ↓
4. Return success/failure
```

---

## 🔄 Traceability Data Flow

### Forward Trace (Supplier → Customer)

```
Raw Material Lot Number
   ↓
Query: RawMaterialInventory WHERE LotNumber = X
   ↓
Query: BatchIngredients WHERE InventoryLotNumber = X
   ↓
Get ProductionBatch records
   ↓
Query: FinishedGoodsInventory WHERE BatchId = Y
   ↓
Query: ShipmentItems WHERE InventoryId = Z
   ↓
Get Shipment → Order → Customer
```

### Backward Trace (Customer → Supplier)

```
Finished Goods Lot Number
   ↓
Query: FinishedGoodsInventory WHERE LotNumber = X
   ↓
Get ProductionBatch
   ↓
Query: BatchIngredients WHERE BatchId = Y
   ↓
Get RawMaterialInventory records
   ↓
Get Supplier information
```

---

## 🗄️ Database Architecture

### Entity Relationships

```
Supplier ──1:N── InboundShipment ──1:N── RawMaterialInventory
                                             │
                                             │
                                          N:1│
                                             ▼
RawMaterial ──1:N── RecipeIngredient ──N:1── Recipe ──N:1── Product
     │                                                        │
     │                                                        │
  1:N│                                                     1:N│
     ▼                                                        ▼
BatchIngredient ──N:1── ProductionBatch ──N:1── ProductionLot
                             │
                          1:N│
                             ▼
                     FinishedGoodsInventory
                             │
                          1:N│
                             ▼
                        ShipmentItem ──N:1── Shipment ──N:1── Order ──N:1── Customer
```

---

## 🔐 Security Architecture

### Authentication Flow

```
1. User Login Request
   ↓
2. AuthService.Authenticate()
   ├── Validate username/password
   ├── Hash password (SHA256)
   └── Compare with stored hash
   ↓
3. Generate JWT Token
   ├── Claims: UserId, Username, Role
   ├── Expiration: 8 hours
   └── Sign with secret key
   ↓
4. Return token to client
   ↓
5. Client includes token in Authorization header
   ↓
6. JWT Middleware validates token
   ├── Verify signature
   ├── Check expiration
   └── Extract claims
   ↓
7. Authorization filters check role
   ↓
8. Allow/Deny access
```

### Authorization Matrix

```
┌──────────────────────┬───────┬──────────┬─────┬───────────┬───────┬──────────┐
│     Endpoint         │ Admin │ ProdSupv │ QA  │ Warehouse │ Sales │ ViewOnly │
├──────────────────────┼───────┼──────────┼─────┼───────────┼───────┼──────────┤
│ Receive Inventory    │   ✅  │    ❌    │ ❌  │     ✅    │  ❌   │    ❌    │
│ QC Hold/Release      │   ✅  │    ❌    │ ✅  │     ❌    │  ❌   │    ❌    │
│ Create Lot/Batch     │   ✅  │    ✅    │ ❌  │     ❌    │  ❌   │    ❌    │
│ Quality Checks       │   ✅  │    ❌    │ ✅  │     ❌    │  ❌   │    ❌    │
│ CCP Recording        │   ✅  │    ✅    │ ✅  │     ❌    │  ❌   │    ❌    │
│ Traceability Queries │   ✅  │    ✅    │ ✅  │     ✅    │  ✅   │    ✅    │
└──────────────────────┴───────┴──────────┴─────┴───────────┴───────┴──────────┘
```

---

## 📊 Performance Considerations

### Database Indexes

**Critical for Performance:**
- `LotNumber` (unique, clustered)
- `BatchNumber` (unique, clustered)
- `MaterialId + QCStatus` (composite)
- `ProductId + QualityStatus` (composite)
- `ReceivedDate` (for FIFO queries)
- `ExpiryDate` (for expiry monitoring)
- `Username` (unique, for login)
- `EntityName + EntityId` (for audit queries)

### Caching Strategy

**Recommended:**
- User roles (in-memory cache, 1 hour TTL)
- Active recipes (Redis cache, 4 hours TTL)
- Material master data (Redis cache, 24 hours TTL)

### Transaction Boundaries

**Unit of Work ensures:**
- Batch creation + ingredient deduction = 1 transaction
- Shipment creation + inventory deduction = 1 transaction
- Production close + finished goods creation = 1 transaction

---

## 🔧 Deployment Architecture

### Development Environment
```
Developer Workstation
├── .NET 8.0 SDK
├── SQL Server Express / LocalDB
├── Visual Studio 2022 / VS Code
└── Swagger UI (built-in)
```

### Production Environment (Recommended)
```
Load Balancer
   ↓
┌─────────────────────────────────┐
│   IIS / Kestrel Web Servers     │
│   (Multiple instances)          │
└─────────────────────────────────┘
   ↓
┌─────────────────────────────────┐
│   SQL Server (AlwaysOn)         │
│   - Primary + Secondary         │
└─────────────────────────────────┘
   ↓
┌─────────────────────────────────┐
│   Backup & DR                   │
│   - Daily backups               │
│   - Log shipping                │
└─────────────────────────────────┘
```

---

## 📈 Scalability Considerations

### Horizontal Scaling
- Stateless API design (JWT tokens)
- Load balancer for multiple web servers
- Database read replicas for reporting

### Vertical Scaling
- Increase web server resources
- Optimize database indexes
- Connection pooling

### Background Jobs
- Distributed using Hangfire/Quartz.NET
- Separate worker processes
- Message queue integration (RabbitMQ/Azure Service Bus)

---

## 🔍 Monitoring & Logging

### Application Logging
- Serilog / NLog integration
- Structured logging
- Log levels: Debug, Info, Warning, Error

### Health Checks
- `/health` endpoint
- Database connectivity check
- Background job status

### Metrics
- Request count
- Response time
- Error rate
- Active users

---

**Architecture designed for scalability, maintainability, and compliance with food safety regulations.**
