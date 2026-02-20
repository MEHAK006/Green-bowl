# Green Bowl Foods Digital Management System

## Backend Architecture - ASP.NET MVC + C# + SQL Server

A comprehensive food manufacturing ERP system with complete supply chain traceability, production management, quality control, and inventory tracking.

---

## 📁 Solution Structure

```
GreenBowlFoods.sln
│
├── GreenBowlFoods.Domain           # Domain entities (POCO classes)
│   └── Entities/                   # 26 domain models
│
├── GreenBowlFoods.Infrastructure   # Data access layer
│   ├── Data/
│   │   └── GreenBowlDbContext.cs   # EF Core DbContext
│   └── Repositories/               # Repository pattern + Unit of Work
│
├── GreenBowlFoods.Application      # Business logic layer
│   ├── Services/                   # 15+ business services
│   ├── Validators/                 # Validation engine
│   └── BackgroundJobs/             # Background monitoring tasks
│
├── GreenBowlFoods.Web              # MVC/API layer
│   ├── Controllers/                # API endpoints
│   ├── Models/                     # DTOs/Request models
│   └── Program.cs                  # Application entry point
│
└── GreenBowlFoods.Common           # Shared utilities
    ├── Enums/
    ├── Helpers/
    └── Extensions/
```

---

## 🎯 Core Features

### 1. **Supply Chain Management**
- Supplier management
- Inbound shipment tracking
- Raw material receiving with QC
- Temperature monitoring
- Certificate of Analysis (COA) tracking

### 2. **Inventory Management**
- **FIFO enforcement** (First-In-First-Out)
- Real-time stock tracking
- Expiry date monitoring
- QC hold/release mechanism
- Low stock alerts
- Multi-location storage tracking

### 3. **Production Management**
- **Lot number generation** (YYYYMMDD format)
- **Batch numbering** with alphabetic suffixes (A, B, C...)
- Recipe management and versioning
- Ingredient usage tracking
- Yield calculation
- Equipment assignment and tracking

### 4. **Quality Control**
- X-Ray metal detection logging
- Critical Control Points (CCP) monitoring
- Temperature deviation tracking
- Quality test recording (Microbiological, Chemical, Physical, Sensory)
- Quality holds and releases
- Equipment inspection records

### 5. **Finished Goods & Distribution**
- Finished goods inventory
- Order management
- Shipment tracking
- Outbound inspections
- Delivery confirmation

### 6. **Traceability System**
- **Forward traceability**: Supplier → Customer
- **Backward traceability**: Customer → Supplier
- Full ingredient genealogy per batch
- Recall readiness

### 7. **Finance & Invoicing**
- Invoice generation from orders
- Payment tracking
- Customer credit management

### 8. **Audit & Compliance**
- Complete audit trail
- User activity logging
- Entity change tracking
- IP address capture

---

## 🔑 Key Domain Entities

| Entity | Description |
|--------|-------------|
| **Supplier** | Vendor information |
| **RawMaterial** | Material master data |
| **RawMaterialInventory** | Stock levels with FIFO tracking |
| **Product** | Finished goods catalog |
| **Recipe** | Formulation with versioning |
| **ProductionLot** | Daily production lots |
| **ProductionBatch** | Individual batches within a lot |
| **BatchIngredient** | Ingredients used per batch |
| **XRayCheck** | Metal detection results |
| **ProcessingCCP** | Critical control point records |
| **QualityTest** | Lab test results |
| **FinishedGoodsInventory** | Final product stock |
| **Order** | Customer orders |
| **Shipment** | Outbound deliveries |
| **Invoice** | Billing records |
| **AuditLog** | System audit trail |

---

## 🧱 Architecture Layers

### **Domain Layer**
- Pure C# POCOs
- No dependencies
- Business entities only

### **Infrastructure Layer**
- EF Core DbContext
- Generic Repository pattern
- Unit of Work pattern
- Specialized repositories:
  - `RawMaterialInventoryRepository` (FIFO logic)
  - `ProductionLotRepository` (Lot generation)
  - `ProductionBatchRepository` (Batch numbering)
  - `FinishedGoodsInventoryRepository`

### **Application Layer**
Core business services:
- `AuthService` - Authentication & user management
- `LotGenerationService` - Lot/batch number generation
- `InventoryService` - FIFO inventory management
- `ProductionService` - Production workflow orchestration
- `QualityService` - QC checks and holds
- `ShippingService` - Outbound logistics
- `TraceabilityService` - Forward/backward tracing
- `AuditService` - Audit logging

### **Web Layer**
RESTful API controllers:
- `AuthController` - Login/registration
- `InventoryController` - Inventory operations
- `ProductionController` - Lot and batch management
- `QualityController` - QC operations
- `TraceabilityController` - Trace queries

---

## 🔐 Authentication & Authorization

### JWT-based Authentication
```csharp
POST /api/auth/login
{
  "username": "admin",
  "password": "password123"
}
```

### Role-Based Access Control
| Role | Permissions |
|------|-------------|
| **Admin** | Full system access |
| **ProductionSupervisor** | Production, recipes, batches |
| **QA** | Quality checks, holds, releases |
| **Warehouse** | Inventory receiving, stock management |
| **Sales** | Orders, shipments, invoices |
| **ViewOnly** | Read-only access |

---

## 📊 API Endpoints

### Authentication
```
POST   /api/auth/login
POST   /api/auth/register
```

### Inventory
```
POST   /api/inventory/receive
GET    /api/inventory/low-stock
GET    /api/inventory/expiring?days=30
POST   /api/inventory/{id}/qc-hold
POST   /api/inventory/{id}/qc-release
GET    /api/inventory/material/{materialId}/quantity
```

### Production
```
POST   /api/production/lot
POST   /api/production/batch
POST   /api/production/batch/{batchId}/record-usage
POST   /api/production/batch/{batchId}/close
GET    /api/production/batch/{batchId}/yield
```

### Quality
```
POST   /api/quality/xray
POST   /api/quality/ccp
POST   /api/quality/test
POST   /api/quality/batch/{batchId}/hold
POST   /api/quality/batch/{batchId}/release
```

### Traceability
```
GET    /api/traceability/forward/{lotNumber}
GET    /api/traceability/backward/{lotNumber}
```

---

## 🛠️ Business Logic Highlights

### 1. Lot Number Generation
```csharp
Format: YYYYMMDD
Example: 20260213
Logic:
- Date changes → new base lot
- Same day → reuse base lot
```

### 2. Batch Number Generation
```csharp
Format: YYYYMMDDA, YYYYMMDDB, ...
Example: 20260213A, 20260213B
Logic:
- Alphabetic suffix increments per batch
- A → B → C → ... → Z → AA → AB
```

### 3. FIFO Inventory Deduction
```csharp
Priority:
1. Oldest received date
2. Nearest expiry date
3. Sequential deduction across multiple lots
```

### 4. Traceability
**Forward Trace** (Supplier → Customer):
```
Raw Material Lot → Batches Used → Finished Goods → Shipments → Customers
```

**Backward Trace** (Customer → Supplier):
```
Finished Goods Lot → Production Batch → Raw Material Lots → Suppliers
```

---

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server 2019+ (or SQL Server Express)
- Visual Studio 2022 or VS Code

### Setup Steps

1. **Clone the repository**
```bash
cd GreenBowlFoods.Backend
```

2. **Update connection string**
Edit `GreenBowlFoods.Web/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=GreenBowlFoodsDB;Trusted_Connection=True;TrustServerCertificate=True"
}
```

3. **Create database migration**
```bash
cd GreenBowlFoods.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../GreenBowlFoods.Web
dotnet ef database update --startup-project ../GreenBowlFoods.Web
```

4. **Run the application**
```bash
cd ../GreenBowlFoods.Web
dotnet run
```

5. **Access Swagger UI**
```
https://localhost:5001/swagger
```

---

## 🧪 Testing the System

### 1. Create Admin User
```bash
POST /api/auth/register
{
  "username": "admin",
  "email": "admin@greenbowl.com",
  "password": "Admin@123",
  "firstName": "System",
  "lastName": "Administrator",
  "role": "Admin"
}
```

### 2. Login
```bash
POST /api/auth/login
{
  "username": "admin",
  "password": "Admin@123"
}
```

### 3. Create Production Lot
```bash
POST /api/production/lot
Authorization: Bearer {token}
{
  "productId": 1,
  "productionDate": "2026-02-13"
}
```

### 4. Create Production Batch
```bash
POST /api/production/batch
Authorization: Bearer {token}
{
  "lotId": 1,
  "recipeId": 1,
  "plannedQuantity": 100
}
```

---

## 📈 Background Jobs

### Expiry Monitor
- Runs every 24 hours
- Checks items expiring in next 30 days
- Logs warnings for expiring stock

### Low Stock Monitor
- Runs every 6 hours
- Compares stock levels against reorder points
- Alerts for items below threshold

### Usage
Enable in `Program.cs`:
```csharp
builder.Services.AddHostedService<ExpiryMonitorJob>();
builder.Services.AddHostedService<LowStockMonitorJob>();
```

---

## 🔍 Validation Engine

Located in `GreenBowlFoods.Application/Validators/`

### InventoryValidator
- Temperature range validation
- Quantity validation
- Expiry date validation
- Lot number format validation
- FIFO compliance checks
- QC status validation

---

## 🗄️ Database Schema

### Key Indexes
- `LotNumber` (unique)
- `BatchNumber` (unique)
- `MaterialId + QCStatus`
- `ProductId + QualityStatus`
- `EntityName + EntityId` (audit logs)
- `Timestamp` (audit logs)

### Relationships
- One-to-Many: Product → Recipes
- One-to-Many: Recipe → RecipeIngredients
- One-to-Many: ProductionLot → ProductionBatches
- One-to-Many: ProductionBatch → BatchIngredients
- One-to-Many: Order → OrderItems
- One-to-Many: Shipment → ShipmentItems

---

## 📝 Future Enhancements

- [ ] Email/SMS alert notifications
- [ ] PDF report generation
- [ ] Real-time dashboard (SignalR)
- [ ] Barcode/QR code integration
- [ ] Mobile app API
- [ ] Advanced analytics and BI
- [ ] Automated recall management
- [ ] Integration with ERP systems (SAP, Oracle)

---

## 📄 License

Proprietary - Green Bowl Foods © 2026

---

## 👥 Development Team

**Backend Architecture**: ASP.NET Core 8.0
**Database**: SQL Server
**Authentication**: JWT Bearer Tokens
**ORM**: Entity Framework Core 8.0
**API Documentation**: Swagger/OpenAPI

---

## 📞 Support

For technical support, contact: support@greenbowlfoods.com

---

**Built with ❤️ for Food Manufacturing Excellence**
