using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System;
using System.Linq;
using GreenBowlFoods.Infrastructure.Data;
using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Repositories;
using GreenBowlFoods.Application.Services;
using BCrypt.Net;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<GreenBowlDbContext>(options =>
    options.UseSqlite(builder.Configuration["ConnectionStrings:DefaultConnection"]));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<LotGenerationService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<ProductionService>();
builder.Services.AddScoped<QualityService>();
builder.Services.AddScoped<ShippingService>();
builder.Services.AddScoped<TraceabilityService>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "GreenBowlFoodsSecretKey123456789";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "GreenBowlFoods";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "GreenBowlFoods";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GreenBowlDbContext>();
    db.Database.EnsureCreated();

    try
    {
        db.Database.ExecuteSqlRaw(
            "CREATE TABLE IF NOT EXISTS AuditLogs (Id INTEGER PRIMARY KEY AUTOINCREMENT, UserId TEXT, UserName TEXT, Action TEXT, EntityType TEXT, EntityId TEXT, Timestamp TEXT NOT NULL, OldValues TEXT, NewValues TEXT, IpAddress TEXT, Notes TEXT)");
    }
    catch { }

    // ============================================================
    // SEED USERS
    // ============================================================
    try
    {
        if (!db.Users.Any())
        {
            var users = new[]
            {
                new User
                {
                    UserID       = 1,
                    Username     = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    FullName     = "System Administrator",
                    Role         = "Admin",
                    Email        = "admin@greenbowlfoods.com",
                    CreatedAt    = DateTime.UtcNow,
                    UpdatedAt    = DateTime.UtcNow,
                    Status       = true
                },
                new User
                {
                    UserID       = 2,
                    Username     = "supervisor1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Super@123"),
                    FullName     = "John Martinez",
                    Role         = "Production Supervisor",
                    Email        = "j.martinez@greenbowlfoods.com",
                    CreatedAt    = DateTime.UtcNow,
                    UpdatedAt    = DateTime.UtcNow,
                    Status       = true
                },
                new User
                {
                    UserID       = 3,
                    Username     = "qastaff1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("QA@12345"),
                    FullName     = "Sarah Lee",
                    Role         = "QA Staff",
                    Email        = "s.lee@greenbowlfoods.com",
                    CreatedAt    = DateTime.UtcNow,
                    UpdatedAt    = DateTime.UtcNow,
                    Status       = true
                },
                new User
                {
                    UserID       = 4,
                    Username     = "warehouse1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("WH@12345"),
                    FullName     = "Mike Johnson",
                    Role         = "Warehouse Staff",
                    Email        = "m.johnson@greenbowlfoods.com",
                    CreatedAt    = DateTime.UtcNow,
                    UpdatedAt    = DateTime.UtcNow,
                    Status       = true
                },
                new User
                {
                    UserID       = 5,
                    Username     = "viewer1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("View@123"),
                    FullName     = "Emma Davis",
                    Role         = "View-Only",
                    Email        = "e.davis@greenbowlfoods.com",
                    CreatedAt    = DateTime.UtcNow,
                    UpdatedAt    = DateTime.UtcNow,
                    Status       = true
                }
            };
            db.Users.AddRange(users);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: user seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED SUPPLIERS
    // ============================================================
    try
    {
        if (!db.Suppliers.Any())
        {
            var suppliers = new[]
            {
                new Supplier
                {
                    SupplierID    = 1,
                    SupplierName  = "Local Farms Co.",
                    ContactNumber = "555-0100",
                    Email         = "contact@localfarms.com",
                    Address       = "123 Farm Lane, Fresno, CA 93650",
                    Country       = "USA",
                    CreatedBy     = 1,
                    UpdatedBy     = 1,
                    CreatedAt     = DateTime.UtcNow,
                    UpdatedAt     = DateTime.UtcNow,
                    Status        = true
                },
                new Supplier
                {
                    SupplierID    = 2,
                    SupplierName  = "Global Spices Ltd.",
                    ContactNumber = "555-0200",
                    Email         = "sales@globalspices.com",
                    Address       = "9 Spice Street, Houston, TX 77001",
                    Country       = "USA",
                    CreatedBy     = 1,
                    UpdatedBy     = 1,
                    CreatedAt     = DateTime.UtcNow,
                    UpdatedAt     = DateTime.UtcNow,
                    Status        = true
                },
                new Supplier
                {
                    SupplierID    = 3,
                    SupplierName  = "Pacific Grain Traders",
                    ContactNumber = "555-0300",
                    Email         = "info@pacificgrain.com",
                    Address       = "45 Harbor Blvd, Portland, OR 97201",
                    Country       = "USA",
                    CreatedBy     = 1,
                    UpdatedBy     = 1,
                    CreatedAt     = DateTime.UtcNow,
                    UpdatedAt     = DateTime.UtcNow,
                    Status        = true
                },
                new Supplier
                {
                    SupplierID    = 4,
                    SupplierName  = "EcoPack Solutions",
                    ContactNumber = "555-0400",
                    Email         = "orders@ecopack.com",
                    Address       = "88 Industrial Park, Chicago, IL 60601",
                    Country       = "USA",
                    CreatedBy     = 1,
                    UpdatedBy     = 1,
                    CreatedAt     = DateTime.UtcNow,
                    UpdatedAt     = DateTime.UtcNow,
                    Status        = true
                }
            };
            db.Suppliers.AddRange(suppliers);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: supplier seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED RAW MATERIALS
    // ============================================================
    try
    {
        if (!db.RawMaterials.Any())
        {
            var materials = new[]
            {
                new RawMaterial { MaterialID = 1, MaterialName = "Roma Tomatoes",       Category = "Vegetable",  UnitOfMeasure = "kg",  StorageCondition = "Refrigerated", AllergenFlag = false, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterial { MaterialID = 2, MaterialName = "Basmati Rice",        Category = "Grain",      UnitOfMeasure = "kg",  StorageCondition = "Ambient",      AllergenFlag = false, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterial { MaterialID = 3, MaterialName = "Red Chili Powder",    Category = "Spice",      UnitOfMeasure = "kg",  StorageCondition = "Ambient",      AllergenFlag = false, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterial { MaterialID = 4, MaterialName = "Olive Oil",           Category = "Oil",        UnitOfMeasure = "L",   StorageCondition = "Ambient",      AllergenFlag = false, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterial { MaterialID = 5, MaterialName = "Black Beans",         Category = "Legume",     UnitOfMeasure = "kg",  StorageCondition = "Ambient",      AllergenFlag = false, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterial { MaterialID = 6, MaterialName = "Garlic Powder",       Category = "Spice",      UnitOfMeasure = "kg",  StorageCondition = "Ambient",      AllergenFlag = false, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterial { MaterialID = 7, MaterialName = "Retort Pouch 200g",   Category = "Packaging",  UnitOfMeasure = "pcs", StorageCondition = "Ambient",      AllergenFlag = false, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterial { MaterialID = 8, MaterialName = "Corrugated Case Box", Category = "Packaging",  UnitOfMeasure = "pcs", StorageCondition = "Ambient",      AllergenFlag = false, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.RawMaterials.AddRange(materials);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: raw material seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED PRODUCTS
    // ============================================================
    try
    {
        if (!db.Products.Any())
        {
            var products = new[]
            {
                new Product { ProductID = 1, ProductName = "Garden Fresh Salsa",        ProductCode = "SALSA-001", Description = "Classic tomato salsa in retort pouch",      CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Product { ProductID = 2, ProductName = "Spiced Basmati Rice",       ProductCode = "RICE-001",  Description = "Seasoned basmati rice ready meal",           CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Product { ProductID = 3, ProductName = "Black Bean Stew",           ProductCode = "BEAN-001",  Description = "Hearty black bean stew with spices",         CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.Products.AddRange(products);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: product seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED INBOUND SHIPMENTS & INSPECTIONS
    // ============================================================
    try
    {
        if (!db.InboundShipments.Any())
        {
            var shipments = new[]
            {
                new InboundShipment { InboundShipmentID = 1, SupplierID = 1, ReceivingDate = DateTime.UtcNow.AddDays(-15), Carrier = "FreightLine Inc.", TrailerNumber = "TRL-4401", BOLNumber = "BOL-1001", PalletsUnloaded = 5, SealNumber = "SL-9901", SealCondition = "OK", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new InboundShipment { InboundShipmentID = 2, SupplierID = 2, ReceivingDate = DateTime.UtcNow.AddDays(-12), Carrier = "QuickHaul LLC",   TrailerNumber = "TRL-5502", BOLNumber = "BOL-1002", PalletsUnloaded = 3, SealNumber = "SL-9902", SealCondition = "OK", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new InboundShipment { InboundShipmentID = 3, SupplierID = 3, ReceivingDate = DateTime.UtcNow.AddDays(-10), Carrier = "NorthStar Trans", TrailerNumber = "TRL-6603", BOLNumber = "BOL-1003", PalletsUnloaded = 8, SealNumber = "SL-9903", SealCondition = "OK", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new InboundShipment { InboundShipmentID = 4, SupplierID = 4, ReceivingDate = DateTime.UtcNow.AddDays(-7),  Carrier = "PackCo Delivery", TrailerNumber = "TRL-7704", BOLNumber = "BOL-1004", PalletsUnloaded = 4, SealNumber = "SL-9904", SealCondition = "OK", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.InboundShipments.AddRange(shipments);
            db.SaveChanges();

            var inspections = new[]
            {
                new InboundInspection { InboundShipmentID = 1, InspectionDateTime = DateTime.UtcNow.AddDays(-15), OdorCheck = "OK", TrailerDamage = "OK", ContainerCondition = "OK", TemperatureType = "Refrigerated", TemperatureRecorded = 4.5m,  TemperatureInRange = true,  DocumentVerified = true,  QCHold = false, InspectorInitials = "SL", Comments = "All clear",          CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new InboundInspection { InboundShipmentID = 2, InspectionDateTime = DateTime.UtcNow.AddDays(-12), OdorCheck = "OK", TrailerDamage = "OK", ContainerCondition = "OK", TemperatureType = "Ambient",      TemperatureRecorded = 22.0m, TemperatureInRange = true,  DocumentVerified = true,  QCHold = false, InspectorInitials = "SL", Comments = "No issues",          CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new InboundInspection { InboundShipmentID = 3, InspectionDateTime = DateTime.UtcNow.AddDays(-10), OdorCheck = "OK", TrailerDamage = "OK", ContainerCondition = "OK", TemperatureType = "Ambient",      TemperatureRecorded = 21.0m, TemperatureInRange = true,  DocumentVerified = true,  QCHold = false, InspectorInitials = "SL", Comments = "Satisfactory",       CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new InboundInspection { InboundShipmentID = 4, InspectionDateTime = DateTime.UtcNow.AddDays(-7),  OdorCheck = "OK", TrailerDamage = "OK", ContainerCondition = "OK", TemperatureType = "Ambient",      TemperatureRecorded = 20.5m, TemperatureInRange = true,  DocumentVerified = true,  QCHold = false, InspectorInitials = "SL", Comments = "Packaging intact",   CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.InboundInspections.AddRange(inspections);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: inbound shipment seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED RAW MATERIAL INVENTORY
    // ============================================================
    try
    {
        if (!db.RawMaterialInventories.Any())
        {
            var inventories = new[]
            {
                new RawMaterialInventory { InventoryID = 1, MaterialID = 1, SupplierID = 1, LotNumber = "LOT-TOM-1001", Quantity = 300m,  QuantityUsed = 80m,  ReceivingDate = DateTime.UtcNow.AddDays(-15), ExpiryDate = DateTime.UtcNow.AddMonths(2),  Location = "Warehouse A - Rack 1", InvoiceNumber = "INV-1001", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterialInventory { InventoryID = 2, MaterialID = 2, SupplierID = 3, LotNumber = "LOT-RICE-2001",Quantity = 500m,  QuantityUsed = 120m, ReceivingDate = DateTime.UtcNow.AddDays(-10), ExpiryDate = DateTime.UtcNow.AddYears(2),   Location = "Warehouse B - Rack 3", InvoiceNumber = "INV-2001", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterialInventory { InventoryID = 3, MaterialID = 3, SupplierID = 2, LotNumber = "LOT-CHL-3001", Quantity = 100m,  QuantityUsed = 20m,  ReceivingDate = DateTime.UtcNow.AddDays(-12), ExpiryDate = DateTime.UtcNow.AddMonths(18), Location = "Warehouse A - Rack 2", InvoiceNumber = "INV-3001", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterialInventory { InventoryID = 4, MaterialID = 4, SupplierID = 1, LotNumber = "LOT-OIL-4001", Quantity = 200m,  QuantityUsed = 15m,  ReceivingDate = DateTime.UtcNow.AddDays(-15), ExpiryDate = DateTime.UtcNow.AddYears(1),   Location = "Warehouse A - Rack 4", InvoiceNumber = "INV-4001", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterialInventory { InventoryID = 5, MaterialID = 5, SupplierID = 1, LotNumber = "LOT-BLK-5001", Quantity = 250m,  QuantityUsed = 60m,  ReceivingDate = DateTime.UtcNow.AddDays(-8),  ExpiryDate = DateTime.UtcNow.AddYears(3),   Location = "Warehouse B - Rack 1", InvoiceNumber = "INV-5001", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterialInventory { InventoryID = 6, MaterialID = 6, SupplierID = 2, LotNumber = "LOT-GRL-6001", Quantity = 50m,   QuantityUsed = 8m,   ReceivingDate = DateTime.UtcNow.AddDays(-12), ExpiryDate = DateTime.UtcNow.AddMonths(24), Location = "Warehouse A - Rack 2", InvoiceNumber = "INV-6001", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterialInventory { InventoryID = 7, MaterialID = 7, SupplierID = 4, LotNumber = "LOT-PCH-7001", Quantity = 5000m, QuantityUsed = 950m, ReceivingDate = DateTime.UtcNow.AddDays(-7),  ExpiryDate = DateTime.UtcNow.AddYears(5),   Location = "Warehouse C - Rack 1", InvoiceNumber = "INV-7001", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RawMaterialInventory { InventoryID = 8, MaterialID = 8, SupplierID = 4, LotNumber = "LOT-BOX-8001", Quantity = 1000m, QuantityUsed = 160m, ReceivingDate = DateTime.UtcNow.AddDays(-7),  ExpiryDate = DateTime.UtcNow.AddYears(5),   Location = "Warehouse C - Rack 2", InvoiceNumber = "INV-8001", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.RawMaterialInventories.AddRange(inventories);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: inventory seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED RECIPES & RECIPE INGREDIENTS
    // ============================================================
    try
    {
        if (!db.Recipes.Any())
        {
            var recipes = new[]
            {
                new Recipe { RecipeID = 1, ProductID = 1, RecipeName = "Garden Fresh Salsa Recipe",  TotalYieldKg = 100m, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Recipe { RecipeID = 2, ProductID = 2, RecipeName = "Spiced Basmati Rice Recipe", TotalYieldKg = 120m, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Recipe { RecipeID = 3, ProductID = 3, RecipeName = "Black Bean Stew Recipe",     TotalYieldKg = 110m, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.Recipes.AddRange(recipes);
            db.SaveChanges();

            var recipeIngredients = new[]
            {
                // Salsa recipe
                new RecipeIngredient { RecipeIngredientID = 1,  RecipeID = 1, MaterialID = 1, QuantityRequired = 70m,  SequenceNumber = 1, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RecipeIngredient { RecipeIngredientID = 2,  RecipeID = 1, MaterialID = 3, QuantityRequired = 5m,   SequenceNumber = 2, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RecipeIngredient { RecipeIngredientID = 3,  RecipeID = 1, MaterialID = 4, QuantityRequired = 10m,  SequenceNumber = 3, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RecipeIngredient { RecipeIngredientID = 4,  RecipeID = 1, MaterialID = 6, QuantityRequired = 3m,   SequenceNumber = 4, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                // Basmati rice recipe
                new RecipeIngredient { RecipeIngredientID = 5,  RecipeID = 2, MaterialID = 2, QuantityRequired = 100m, SequenceNumber = 1, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RecipeIngredient { RecipeIngredientID = 6,  RecipeID = 2, MaterialID = 3, QuantityRequired = 8m,   SequenceNumber = 2, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RecipeIngredient { RecipeIngredientID = 7,  RecipeID = 2, MaterialID = 4, QuantityRequired = 5m,   SequenceNumber = 3, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                // Black bean stew recipe
                new RecipeIngredient { RecipeIngredientID = 8,  RecipeID = 3, MaterialID = 5, QuantityRequired = 80m,  SequenceNumber = 1, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RecipeIngredient { RecipeIngredientID = 9,  RecipeID = 3, MaterialID = 1, QuantityRequired = 20m,  SequenceNumber = 2, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RecipeIngredient { RecipeIngredientID = 10, RecipeID = 3, MaterialID = 6, QuantityRequired = 5m,   SequenceNumber = 3, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new RecipeIngredient { RecipeIngredientID = 11, RecipeID = 3, MaterialID = 4, QuantityRequired = 8m,   SequenceNumber = 4, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.RecipeIngredients.AddRange(recipeIngredients);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: recipe seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED EQUIPMENT
    // ============================================================
    try
    {
        if (!db.Equipment.Any())
        {
            var equipment = new[]
            {
                new Equipment { EquipmentID = 1, EquipmentName = "Digital Scale A",        EquipmentType = "Scale",        EquipmentStatus = "Operational", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Equipment { EquipmentID = 2, EquipmentName = "Mixing Kettle K1",       EquipmentType = "Kettle",       EquipmentStatus = "Operational", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Equipment { EquipmentID = 3, EquipmentName = "Conveyor Belt CB-1",     EquipmentType = "Conveyer",     EquipmentStatus = "Operational", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Equipment { EquipmentID = 4, EquipmentName = "Pouch Filler PF-1",      EquipmentType = "Filler",       EquipmentStatus = "Operational", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Equipment { EquipmentID = 5, EquipmentName = "Autoclave AC-1",         EquipmentType = "Autoclave",    EquipmentStatus = "Operational", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Equipment { EquipmentID = 6, EquipmentName = "X-Ray Machine XR-1",     EquipmentType = "X-Ray Machine",EquipmentStatus = "Operational", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Equipment { EquipmentID = 7, EquipmentName = "Ingredient Hopper H-1",  EquipmentType = "Hopper",       EquipmentStatus = "Operational", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Equipment { EquipmentID = 8, EquipmentName = "Stainless Tray TR-1",    EquipmentType = "Tray",         EquipmentStatus = "Operational", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.Equipment.AddRange(equipment);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: equipment seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED PRODUCTION LOTS, BATCHES, AND RELATED QUALITY DATA
    // ============================================================
    try
    {
        if (!db.ProductionLots.Any())
        {
            // --- Production Lot 1: Salsa (Completed) ---
            var lot1 = new ProductionLot { LotID = 1, LotNumber = "LOT-148A", ProductID = 1, ProductionDate = DateTime.UtcNow.AddDays(-5).Date, SupervisorID = 2, BaseLotNumber = 148, BatchSuffix = "A", LotStatus = "Completed", CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true };
            // --- Production Lot 2: Basmati Rice (Completed) ---
            var lot2 = new ProductionLot { LotID = 2, LotNumber = "LOT-149A", ProductID = 2, ProductionDate = DateTime.UtcNow.AddDays(-3).Date, SupervisorID = 2, BaseLotNumber = 149, BatchSuffix = "A", LotStatus = "Completed", CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true };
            // --- Production Lot 3: Black Bean Stew (In Progress) ---
            var lot3 = new ProductionLot { LotID = 3, LotNumber = "LOT-150A", ProductID = 3, ProductionDate = DateTime.UtcNow.Date,             SupervisorID = 2, BaseLotNumber = 150, BatchSuffix = "A", LotStatus = "In Progress", CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true };
            db.ProductionLots.AddRange(lot1, lot2, lot3);
            db.SaveChanges();

            // --- Batches ---
            var batch1 = new ProductionBatch { BatchID = 1, LotID = 1, RecipeID = 1, StartTimeBatching = DateTime.UtcNow.AddDays(-5).AddHours(6), EndTimeBatching = DateTime.UtcNow.AddDays(-5).AddHours(8), StartTimeProcessing = DateTime.UtcNow.AddDays(-5).AddHours(8), EndTimeProcessing = DateTime.UtcNow.AddDays(-5).AddHours(12), BatchWeight = 95m,  PouchesProduced = 950, CasesProduced = 158, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true };
            var batch2 = new ProductionBatch { BatchID = 2, LotID = 2, RecipeID = 2, StartTimeBatching = DateTime.UtcNow.AddDays(-3).AddHours(6), EndTimeBatching = DateTime.UtcNow.AddDays(-3).AddHours(8), StartTimeProcessing = DateTime.UtcNow.AddDays(-3).AddHours(8), EndTimeProcessing = DateTime.UtcNow.AddDays(-3).AddHours(13), BatchWeight = 115m, PouchesProduced = 800, CasesProduced = 133, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true };
            var batch3 = new ProductionBatch { BatchID = 3, LotID = 3, RecipeID = 3, StartTimeBatching = DateTime.UtcNow.AddHours(6),             EndTimeBatching = DateTime.UtcNow.AddHours(8),             StartTimeProcessing = DateTime.UtcNow.AddHours(8),             EndTimeProcessing = DateTime.UtcNow.AddHours(12),             BatchWeight = 105m, PouchesProduced = 700, CasesProduced = 116, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true };
            db.ProductionBatches.AddRange(batch1, batch2, batch3);
            db.SaveChanges();

            // --- Batch Ingredients Used (lot traceability) ---
            var batchIngredients = new[]
            {
                // Batch 1 (Salsa): tomato, chili, olive oil, garlic
                new BatchIngredient { BatchIngredientID = 1, BatchID = 1, InventoryID = 1, QuantityUsed = 70m, HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new BatchIngredient { BatchIngredientID = 2, BatchID = 1, InventoryID = 3, QuantityUsed = 5m,  HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new BatchIngredient { BatchIngredientID = 3, BatchID = 1, InventoryID = 4, QuantityUsed = 10m, HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new BatchIngredient { BatchIngredientID = 4, BatchID = 1, InventoryID = 6, QuantityUsed = 3m,  HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                // Batch 2 (Rice): rice, chili, olive oil
                new BatchIngredient { BatchIngredientID = 5, BatchID = 2, InventoryID = 2, QuantityUsed = 100m,HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new BatchIngredient { BatchIngredientID = 6, BatchID = 2, InventoryID = 3, QuantityUsed = 8m,  HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new BatchIngredient { BatchIngredientID = 7, BatchID = 2, InventoryID = 4, QuantityUsed = 5m,  HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                // Batch 3 (Black Bean): black beans, tomato, garlic, olive oil
                new BatchIngredient { BatchIngredientID = 8,  BatchID = 3, InventoryID = 5, QuantityUsed = 60m, HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new BatchIngredient { BatchIngredientID = 9,  BatchID = 3, InventoryID = 1, QuantityUsed = 10m, HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new BatchIngredient { BatchIngredientID = 10, BatchID = 3, InventoryID = 6, QuantityUsed = 5m,  HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new BatchIngredient { BatchIngredientID = 11, BatchID = 3, InventoryID = 4, QuantityUsed = 8m,  HygieneCheck = true, CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.BatchIngredients.AddRange(batchIngredients);
            db.SaveChanges();

            // --- Equipment Inspections ---
            var equipInspections = new[]
            {
                new EquipmentInspection { InspectionID = 1, BatchID = 1, EquipmentID = 1, CIPCOPStatus = "OK", FunctionCondition = "OK", HygieneCondition = "OK", InspectorInitials = "JM", Comments = "Scale calibrated",     InspectionDateTime = DateTime.UtcNow.AddDays(-5).AddHours(5), CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new EquipmentInspection { InspectionID = 2, BatchID = 1, EquipmentID = 2, CIPCOPStatus = "OK", FunctionCondition = "OK", HygieneCondition = "OK", InspectorInitials = "JM", Comments = "Kettle CIP passed",    InspectionDateTime = DateTime.UtcNow.AddDays(-5).AddHours(5), CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new EquipmentInspection { InspectionID = 3, BatchID = 1, EquipmentID = 5, CIPCOPStatus = "OK", FunctionCondition = "OK", HygieneCondition = "OK", InspectorInitials = "JM", Comments = "Autoclave verified",   InspectionDateTime = DateTime.UtcNow.AddDays(-5).AddHours(5), CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new EquipmentInspection { InspectionID = 4, BatchID = 1, EquipmentID = 6, CIPCOPStatus = "OK", FunctionCondition = "OK", HygieneCondition = "OK", InspectorInitials = "SL", Comments = "X-Ray calibration OK", InspectionDateTime = DateTime.UtcNow.AddDays(-5).AddHours(5), CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new EquipmentInspection { InspectionID = 5, BatchID = 2, EquipmentID = 1, CIPCOPStatus = "OK", FunctionCondition = "OK", HygieneCondition = "OK", InspectorInitials = "JM", Comments = "Scale checked",        InspectionDateTime = DateTime.UtcNow.AddDays(-3).AddHours(5), CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new EquipmentInspection { InspectionID = 6, BatchID = 2, EquipmentID = 2, CIPCOPStatus = "OK", FunctionCondition = "OK", HygieneCondition = "OK", InspectorInitials = "JM", Comments = "Kettle OK",            InspectionDateTime = DateTime.UtcNow.AddDays(-3).AddHours(5), CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new EquipmentInspection { InspectionID = 7, BatchID = 3, EquipmentID = 2, CIPCOPStatus = "OK", FunctionCondition = "OK", HygieneCondition = "OK", InspectorInitials = "JM", Comments = "Pre-production check", InspectionDateTime = DateTime.UtcNow.AddHours(5),             CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new EquipmentInspection { InspectionID = 8, BatchID = 3, EquipmentID = 5, CIPCOPStatus = "OK", FunctionCondition = "OK", HygieneCondition = "OK", InspectorInitials = "JM", Comments = "Autoclave ready",      InspectionDateTime = DateTime.UtcNow.AddHours(5),             CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.EquipmentInspections.AddRange(equipInspections);
            db.SaveChanges();

            // --- X-Ray Checks (CCP) ---
            var xrayChecks = new[]
            {
                new XRayCheck { XRayCheckID = 1, BatchID = 1, CheckTime = DateTime.UtcNow.AddDays(-5).AddHours(9),  Indicator_1_2mm = 'Y', Indicator_1_5mm = 'Y', Indicator_2_0mm = 'Y', RejectedPouches = 0,  QAInitials = "SL", DeviationNotes = "All indicators passed", CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new XRayCheck { XRayCheckID = 2, BatchID = 1, CheckTime = DateTime.UtcNow.AddDays(-5).AddHours(10), Indicator_1_2mm = 'Y', Indicator_1_5mm = 'Y', Indicator_2_0mm = 'Y', RejectedPouches = 0,  QAInitials = "SL", DeviationNotes = "Hourly check OK",       CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new XRayCheck { XRayCheckID = 3, BatchID = 1, CheckTime = DateTime.UtcNow.AddDays(-5).AddHours(11), Indicator_1_2mm = 'Y', Indicator_1_5mm = 'Y', Indicator_2_0mm = 'N', RejectedPouches = 2,  QAInitials = "SL", DeviationNotes = "2.0mm indicator failed - 2 pouches rejected, machine recalibrated", CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new XRayCheck { XRayCheckID = 4, BatchID = 2, CheckTime = DateTime.UtcNow.AddDays(-3).AddHours(9),  Indicator_1_2mm = 'Y', Indicator_1_5mm = 'Y', Indicator_2_0mm = 'Y', RejectedPouches = 0,  QAInitials = "SL", DeviationNotes = "All clear",              CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new XRayCheck { XRayCheckID = 5, BatchID = 2, CheckTime = DateTime.UtcNow.AddDays(-3).AddHours(10), Indicator_1_2mm = 'Y', Indicator_1_5mm = 'Y', Indicator_2_0mm = 'Y', RejectedPouches = 0,  QAInitials = "SL", DeviationNotes = "Normal",                 CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new XRayCheck { XRayCheckID = 6, BatchID = 3, CheckTime = DateTime.UtcNow.AddHours(9),             Indicator_1_2mm = 'Y', Indicator_1_5mm = 'Y', Indicator_2_0mm = 'Y', RejectedPouches = 0,  QAInitials = "SL", DeviationNotes = "Initial CCP check OK",   CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.XRayChecks.AddRange(xrayChecks);
            db.SaveChanges();

            // --- Processing CCPs ---
            var ccps = new[]
            {
                new ProcessingCCP { CCPID = 1, BatchID = 1, AutoclaveAlarm = false, AlarmReason = null,                         CorrectionAction = null,                       TotalRejectedPouches = 2,  Comments = "2 pouches rejected during X-Ray; autoclave cycle normal", CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new ProcessingCCP { CCPID = 2, BatchID = 2, AutoclaveAlarm = false, AlarmReason = null,                         CorrectionAction = null,                       TotalRejectedPouches = 0,  Comments = "CCP all normal",                                         CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new ProcessingCCP { CCPID = 3, BatchID = 3, AutoclaveAlarm = true,  AlarmReason = "Pressure drop at cycle 3",   CorrectionAction = "Cycle restarted; verified", TotalRejectedPouches = 5,  Comments = "Minor alarm; corrected and re-processed",                CreatedBy = 2, UpdatedBy = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.ProcessingCCPs.AddRange(ccps);
            db.SaveChanges();

            // --- Quality Tests ---
            var qualityTests = new[]
            {
                new QualityTest { TestID = 1, BatchID = 1, TestType = "Visual Inspection", TestResult = "Pass",    TestDate = DateTime.UtcNow.AddDays(-4).Date, TesterInitials = "SL", Comments = "No defects observed",           CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new QualityTest { TestID = 2, BatchID = 1, TestType = "Bulging Test",      TestResult = "Pass",    TestDate = DateTime.UtcNow.AddDays(-4).Date, TesterInitials = "SL", Comments = "All pouches intact",             CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new QualityTest { TestID = 3, BatchID = 1, TestType = "Allergen Test",     TestResult = "Pass",    TestDate = DateTime.UtcNow.AddDays(-4).Date, TesterInitials = "SL", Comments = "No allergen cross-contamination",CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new QualityTest { TestID = 4, BatchID = 2, TestType = "Visual Inspection", TestResult = "Pass",    TestDate = DateTime.UtcNow.AddDays(-2).Date, TesterInitials = "SL", Comments = "Clear appearance",               CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new QualityTest { TestID = 5, BatchID = 2, TestType = "Microbiological",   TestResult = "Pending", TestDate = DateTime.UtcNow.AddDays(-2).Date, TesterInitials = "SL", Comments = "Sample sent to lab",             CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new QualityTest { TestID = 6, BatchID = 3, TestType = "Visual Inspection", TestResult = "Pending", TestDate = DateTime.UtcNow.Date,             TesterInitials = "SL", Comments = "In-process check",               CreatedBy = 3, UpdatedBy = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.QualityTests.AddRange(qualityTests);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: production seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED FINISHED GOODS INVENTORY
    // ============================================================
    try
    {
        if (!db.FinishedGoodsInventories.Any())
        {
            var fgInventory = new[]
            {
                new FinishedGoodsInventory { FGInventoryID = 1, LotID = 1, QuantityCases = 150, QuantityPouches = 50,  Location = "FG Warehouse - Bay 1", ProductionDate = DateTime.UtcNow.AddDays(-5).Date, InventoryStatus = "Available", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new FinishedGoodsInventory { FGInventoryID = 2, LotID = 2, QuantityCases = 130, QuantityPouches = 100, Location = "FG Warehouse - Bay 2", ProductionDate = DateTime.UtcNow.AddDays(-3).Date, InventoryStatus = "Available", CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new FinishedGoodsInventory { FGInventoryID = 3, LotID = 3, QuantityCases = 50,  QuantityPouches = 200, Location = "FG Warehouse - Bay 3", ProductionDate = DateTime.UtcNow.Date,             InventoryStatus = "On Hold",   CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.FinishedGoodsInventories.AddRange(fgInventory);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: FG inventory seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED CUSTOMERS
    // ============================================================
    try
    {
        if (!db.Customers.Any())
        {
            var customers = new[]
            {
                new Customer { CustomerID = 1, CustomerName = "FreshMart Supermarkets",   BillingAddress = "100 Retail Blvd, Los Angeles, CA 90001",   ShippingAddress = "100 Retail Blvd, Los Angeles, CA 90001",   ContactNumber = "213-555-1001", Email = "orders@freshmart.com",   PaymentTerms = "Net 30", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Customer { CustomerID = 2, CustomerName = "HealthyBite Distributors", BillingAddress = "250 Wellness Ave, San Francisco, CA 94102", ShippingAddress = "250 Wellness Ave, San Francisco, CA 94102", ContactNumber = "415-555-2002", Email = "purchasing@healthybite.com", PaymentTerms = "Net 45", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Customer { CustomerID = 3, CustomerName = "GreenLeaf Organics",       BillingAddress = "78 Organic Way, Seattle, WA 98101",         ShippingAddress = "78 Organic Way, Seattle, WA 98101",         ContactNumber = "206-555-3003", Email = "supply@greenleaf.com",    PaymentTerms = "Net 30", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.Customers.AddRange(customers);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: customer seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED ORDERS & ORDER ITEMS
    // ============================================================
    try
    {
        if (!db.Orders.Any())
        {
            var orders = new[]
            {
                new Order { OrderID = 1, CustomerID = 1, OrderDate = DateTime.UtcNow.AddDays(-4).Date, RequiredDate = DateTime.UtcNow.AddDays(3).Date,  OrderStatus = "Shipped",     CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Order { OrderID = 2, CustomerID = 2, OrderDate = DateTime.UtcNow.AddDays(-2).Date, RequiredDate = DateTime.UtcNow.AddDays(5).Date,  OrderStatus = "In Progress", CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new Order { OrderID = 3, CustomerID = 3, OrderDate = DateTime.UtcNow.Date,             RequiredDate = DateTime.UtcNow.AddDays(7).Date,  OrderStatus = "Pending",     CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.Orders.AddRange(orders);
            db.SaveChanges();

            var orderItems = new[]
            {
                new OrderItem { OrderItemID = 1, OrderID = 1, ProductID = 1, QuantityCases = 50, QuantityPouches = null, UnitPrice = 12.50m, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new OrderItem { OrderItemID = 2, OrderID = 1, ProductID = 2, QuantityCases = 30, QuantityPouches = null, UnitPrice = 11.00m, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new OrderItem { OrderItemID = 3, OrderID = 2, ProductID = 1, QuantityCases = 20, QuantityPouches = 50,   UnitPrice = 12.50m, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new OrderItem { OrderItemID = 4, OrderID = 3, ProductID = 2, QuantityCases = 40, QuantityPouches = null, UnitPrice = 11.00m, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new OrderItem { OrderItemID = 5, OrderID = 3, ProductID = 3, QuantityCases = 25, QuantityPouches = null, UnitPrice = 13.00m, CreatedBy = 1, UpdatedBy = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.OrderItems.AddRange(orderItems);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: order seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED SHIPMENTS, SHIPMENT ITEMS, OUTBOUND INSPECTIONS
    // ============================================================
    try
    {
        if (!db.Shipments.Any())
        {
            var shipment = new Shipment
            {
                ShipmentID     = 1,
                OrderID        = 1,
                CustomerID     = 1,
                ShipmentDate   = DateTime.UtcNow.AddDays(-1).Date,
                Carrier        = "FastShip Logistics",
                DriverName     = "Carlos Rivera",
                TrailerNumber  = "OTB-8801",
                PlateNumber    = "CA-4492X",
                BOLNumber      = "BOL-OUT-5001",
                PalletsLoaded  = 6,
                SealNumber     = "SLO-2201",
                ShipmentStatus = "In Transit",
                CreatedBy      = 4,
                UpdatedBy      = 4,
                CreatedAt      = DateTime.UtcNow,
                UpdatedAt      = DateTime.UtcNow,
                Status         = true
            };
            db.Shipments.Add(shipment);
            db.SaveChanges();

            var shipmentItems = new[]
            {
                new ShipmentItem { ShipmentItemID = 1, ShipmentID = 1, FGInventoryID = 1, LotNumber = "LOT-148A", QuantityCases = 50, QuantityPouches = null, QuantityReturned = 0, CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true },
                new ShipmentItem { ShipmentItemID = 2, ShipmentID = 1, FGInventoryID = 2, LotNumber = "LOT-149A", QuantityCases = 30, QuantityPouches = null, QuantityReturned = 0, CreatedBy = 4, UpdatedBy = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = true }
            };
            db.ShipmentItems.AddRange(shipmentItems);
            db.SaveChanges();

            var outboundInspection = new OutboundInspection
            {
                OutboundInspectionID = 1,
                ShipmentID           = 1,
                InspectionDateTime   = DateTime.UtcNow.AddDays(-1).AddHours(7),
                TrailerOdorCheck     = "OK",
                TrailerDamageCheck   = "OK",
                ProductCondition     = "OK",
                PalletizationCheck   = "OK",
                DocumentVerified     = true,
                InspectorInitials    = "MJ",
                Comments             = "All checks passed; trailer sealed",
                CreatedBy            = 4,
                UpdatedBy            = 4,
                CreatedAt            = DateTime.UtcNow,
                UpdatedAt            = DateTime.UtcNow,
                Status               = true
            };
            db.OutboundInspections.Add(outboundInspection);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: shipment seeding failed: {ex.Message}"); }

    // ============================================================
    // SEED INVOICES
    // ============================================================
    try
    {
        if (!db.Invoices.Any())
        {
            var invoices = new[]
            {
                new Invoice
                {
                    InvoiceID      = 1,
                    OrderID        = 1,
                    CustomerID     = 1,
                    InvoiceNumber  = "INV-GB-2024-001",
                    InvoiceDate    = DateTime.UtcNow.AddDays(-1).Date,
                    DueDate        = DateTime.UtcNow.AddDays(29).Date,
                    Subtotal       = 5870.00m,  // 50 cases * 12.50 * 6 = 3750 + 30 cases * 11.00 * 6 = 1980 + shipping
                    TaxAmount      = 293.50m,
                    DiscountAmount = 100.00m,
                    ShippingCost   = 150.00m,
                    PaymentStatus  = "Unpaid",
                    CreatedBy      = 1,
                    UpdatedBy      = 1,
                    CreatedAt      = DateTime.UtcNow,
                    UpdatedAt      = DateTime.UtcNow,
                    Status         = true
                },
                new Invoice
                {
                    InvoiceID      = 2,
                    OrderID        = 2,
                    CustomerID     = 2,
                    InvoiceNumber  = "INV-GB-2024-002",
                    InvoiceDate    = DateTime.UtcNow.Date,
                    DueDate        = DateTime.UtcNow.AddDays(45).Date,
                    Subtotal       = 2125.00m,
                    TaxAmount      = 106.25m,
                    DiscountAmount = 0m,
                    ShippingCost   = 120.00m,
                    PaymentStatus  = "Unpaid",
                    CreatedBy      = 1,
                    UpdatedBy      = 1,
                    CreatedAt      = DateTime.UtcNow,
                    UpdatedAt      = DateTime.UtcNow,
                    Status         = true
                }
            };
            db.Invoices.AddRange(invoices);
            db.SaveChanges();
        }
    }
    catch (Exception ex) { Console.WriteLine($"Warning: invoice seeding failed: {ex.Message}"); }
}

app.Run();