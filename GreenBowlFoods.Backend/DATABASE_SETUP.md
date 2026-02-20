# Database Setup Guide

## Green Bowl Foods Digital Management System

---

## 📋 Prerequisites

- SQL Server 2019+ or SQL Server Express
- .NET 8.0 SDK
- Entity Framework Core CLI tools

---

## 🔧 Install EF Core Tools

```bash
dotnet tool install --global dotnet-ef
```

---

## 🗄️ Database Configuration

### 1. Update Connection String

Edit `GreenBowlFoods.Web/appsettings.json`:

**For Windows Authentication:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=GreenBowlFoodsDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

**For SQL Authentication:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=GreenBowlFoodsDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

---

## 📦 Create Database Migration

Navigate to the solution directory:

```bash
cd GreenBowlFoods.Backend/GreenBowlFoods.Infrastructure
```

Create initial migration:

```bash
dotnet ef migrations add InitialCreate --startup-project ../GreenBowlFoods.Web
```

Apply migration to database:

```bash
dotnet ef database update --startup-project ../GreenBowlFoods.Web
```

---

## 🏗️ Database Schema Overview

### Tables Created (26 total)

#### Supply Chain
- `Suppliers`
- `InboundShipments`
- `InboundInspections`

#### Materials & Inventory
- `RawMaterials`
- `RawMaterialInventories`

#### Products & Recipes
- `Products`
- `Recipes`
- `RecipeIngredients`

#### Production
- `ProductionLots`
- `ProductionBatches`
- `BatchIngredients`

#### Equipment
- `Equipments`
- `EquipmentInspections`

#### Quality Control
- `XRayChecks`
- `ProcessingCCPs`
- `QualityTests`

#### Finished Goods
- `FinishedGoodsInventories`

#### Sales & Distribution
- `Customers`
- `Orders`
- `OrderItems`
- `Shipments`
- `ShipmentItems`
- `OutboundInspections`

#### Finance
- `Invoices`

#### System
- `Users`
- `AuditLogs`

---

## 🌱 Seed Data (Optional)

Create a seed data file: `GreenBowlFoods.Infrastructure/Data/SeedData.cs`

```csharp
using GreenBowlFoods.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GreenBowlFoods.Infrastructure.Data
{
    public static class SeedData
    {
        public static void Initialize(GreenBowlDbContext context)
        {
            context.Database.EnsureCreated();

            // Seed Admin User
            if (!context.Users.Any())
            {
                context.Users.Add(new User
                {
                    Username = "admin",
                    Email = "admin@greenbowl.com",
                    PasswordHash = "jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=", // "Admin@123"
                    FirstName = "System",
                    LastName = "Administrator",
                    Role = "Admin",
                    IsActive = true
                });
            }

            // Seed Sample Supplier
            if (!context.Suppliers.Any())
            {
                context.Suppliers.Add(new Supplier
                {
                    SupplierName = "ABC Ingredients Co.",
                    ContactPerson = "John Doe",
                    Email = "john@abcingredients.com",
                    Phone = "555-1234",
                    Address = "123 Supply St",
                    City = "Los Angeles",
                    State = "CA",
                    Country = "USA",
                    PostalCode = "90001",
                    IsActive = true
                });
            }

            // Seed Sample Raw Material
            if (!context.RawMaterials.Any())
            {
                context.RawMaterials.Add(new RawMaterial
                {
                    MaterialCode = "RM001",
                    Name = "Organic Wheat Flour",
                    Category = "Grains",
                    AllergenFlag = true,
                    AllergenType = "Gluten",
                    UnitOfMeasure = "KG",
                    StorageCondition = "Dry, Cool",
                    MinTemperature = 15,
                    MaxTemperature = 25,
                    ShelfLifeDays = 180,
                    ReorderLevel = 500,
                    IsActive = true
                });
            }

            // Seed Sample Product
            if (!context.Products.Any())
            {
                context.Products.Add(new Product
                {
                    ProductCode = "FG001",
                    Name = "Whole Wheat Bread",
                    Category = "Bakery",
                    PackagingType = "Plastic Bag",
                    PackSize = 500,
                    UnitOfMeasure = "GM",
                    ShelfLifeDays = 7,
                    StorageCondition = "Room Temperature",
                    ContainsAllergens = true,
                    AllergenInfo = "Wheat (Gluten)",
                    IsActive = true
                });
            }

            context.SaveChanges();
        }
    }
}
```

Run seed data in `Program.cs`:

```csharp
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GreenBowlDbContext>();
    SeedData.Initialize(context);
}
```

---

## 🔍 Verify Database

### Using SQL Server Management Studio (SSMS)

1. Connect to your SQL Server instance
2. Expand Databases → `GreenBowlFoodsDB`
3. Verify tables are created under Tables folder

### Using Command Line

```bash
dotnet ef database update --startup-project ../GreenBowlFoods.Web --verbose
```

---

## 🔄 Database Migrations

### Create New Migration
```bash
dotnet ef migrations add MigrationName --startup-project ../GreenBowlFoods.Web
```

### Apply Migration
```bash
dotnet ef database update --startup-project ../GreenBowlFoods.Web
```

### Rollback Migration
```bash
dotnet ef database update PreviousMigrationName --startup-project ../GreenBowlFoods.Web
```

### Remove Last Migration
```bash
dotnet ef migrations remove --startup-project ../GreenBowlFoods.Web
```

---

## 🧹 Reset Database

```bash
dotnet ef database drop --startup-project ../GreenBowlFoods.Web
dotnet ef database update --startup-project ../GreenBowlFoods.Web
```

---

## 📊 Indexes & Performance

Key indexes automatically created by EF Core:

- **Primary Keys**: All entity IDs
- **Unique Indexes**:
  - `LotNumber`
  - `BatchNumber`
  - `Username`
  - `Email`
  - `MaterialCode`
  - `ProductCode`
  - `CustomerCode`
- **Composite Indexes**:
  - `MaterialId + QCStatus`
  - `ProductId + QualityStatus`
  - `EntityName + EntityId`

---

## 🔐 Security Considerations

1. **Never commit connection strings with credentials to source control**
2. Use User Secrets for development:
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YourConnectionString"
```
3. Use Azure Key Vault or similar for production

---

## 🐛 Troubleshooting

### Error: "Cannot open database"
- Verify SQL Server is running
- Check connection string credentials
- Ensure database server is accessible

### Error: "Login failed for user"
- Verify SQL authentication is enabled
- Check username/password
- Ensure user has appropriate permissions

### Error: "A network-related error"
- Check SQL Server TCP/IP is enabled
- Verify firewall settings
- Ensure SQL Server Browser service is running

---

## 📝 Backup & Restore

### Backup
```sql
BACKUP DATABASE GreenBowlFoodsDB
TO DISK = 'C:\Backups\GreenBowlFoodsDB.bak'
WITH FORMAT;
```

### Restore
```sql
RESTORE DATABASE GreenBowlFoodsDB
FROM DISK = 'C:\Backups\GreenBowlFoodsDB.bak'
WITH REPLACE;
```

---

**Database setup complete! 🎉**
