using Microsoft.EntityFrameworkCore;
using GreenBowlFoods.Domain.Entities;

namespace GreenBowlFoods.Infrastructure.Data
{
    public class GreenBowlDbContext : DbContext
    {
        public GreenBowlDbContext(DbContextOptions<GreenBowlDbContext> options) : base(options)
        {
        }

        // System
        public DbSet<User> Users { get; set; }

        // Products & Materials
        public DbSet<Product> Products { get; set; }
        public DbSet<RawMaterial> RawMaterials { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<RawMaterialInventory> RawMaterialInventories { get; set; }

        // Inbound Shipments
        public DbSet<InboundShipment> InboundShipments { get; set; }
        public DbSet<InboundInspection> InboundInspections { get; set; }

        // Recipes
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<RecipeIngredient> RecipeIngredients { get; set; }

        // Production
        public DbSet<ProductionLot> ProductionLots { get; set; }
        public DbSet<ProductionBatch> ProductionBatches { get; set; }
        public DbSet<BatchIngredient> BatchIngredients { get; set; }

        // Equipment
        public DbSet<Equipment> Equipment { get; set; }          // renamed from Equipments → Equipment
        public DbSet<EquipmentInspection> EquipmentInspections { get; set; }

        // Quality Control
        public DbSet<XRayCheck> XRayChecks { get; set; }
        public DbSet<ProcessingCCP> ProcessingCCPs { get; set; }
        public DbSet<QualityTest> QualityTests { get; set; }

        // Finished Goods
        public DbSet<FinishedGoodsInventory> FinishedGoodsInventories { get; set; }

        // Customers & Orders
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // Shipments
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<ShipmentItem> ShipmentItems { get; set; }
        public DbSet<OutboundInspection> OutboundInspections { get; set; }

        // Finance
        public DbSet<Invoice> Invoices { get; set; }

        // Audit
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================
            // User Configuration
            // ============================================
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.UserID);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // Product Configuration
            // ============================================
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(e => e.ProductID);
                entity.Property(e => e.ProductName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ProductCode).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasIndex(e => e.ProductCode).IsUnique();

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // RawMaterial Configuration
            // ============================================
            modelBuilder.Entity<RawMaterial>(entity =>
            {
                entity.ToTable("RawMaterials");
                entity.HasKey(e => e.MaterialID);
                entity.Property(e => e.MaterialName).IsRequired().HasMaxLength(100);
                // DDL column is "Catery" (typo in DDL) — map C# "Category" to the actual column name
                entity.Property(e => e.Category).IsRequired().HasMaxLength(50).HasColumnName("Catery");
                entity.Property(e => e.UnitOfMeasure).IsRequired().HasMaxLength(20);
                entity.Property(e => e.StorageCondition).IsRequired().HasMaxLength(20);
                entity.Property(e => e.AllergenFlag).HasDefaultValue(false);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // Supplier Configuration
            // ============================================
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("Suppliers");
                entity.HasKey(e => e.SupplierID);
                entity.Property(e => e.SupplierName).IsRequired().HasMaxLength(150);
                entity.Property(e => e.ContactNumber).HasMaxLength(20);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Address).HasMaxLength(300);
                entity.Property(e => e.Country).HasMaxLength(100);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // RawMaterialInventory Configuration
            // ============================================
            modelBuilder.Entity<RawMaterialInventory>(entity =>
            {
                entity.ToTable("RawMaterialInventory");
                entity.HasKey(e => e.InventoryID);
                entity.Property(e => e.LotNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Quantity).HasColumnType("decimal(10,2)").IsRequired();
                entity.Property(e => e.WeightPerUnit).HasColumnType("decimal(10,2)");
                entity.Property(e => e.TotalWeight).HasColumnType("decimal(10,2)");
                entity.Property(e => e.QuantityUsed).HasColumnType("decimal(10,2)").HasDefaultValue(0m);
                entity.Property(e => e.Location).HasMaxLength(100);
                entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
                entity.Property(e => e.Status).HasDefaultValue(true);

                // QuantityRemaining is [NotMapped] — no column config needed

                entity.HasIndex(e => e.LotNumber);
                entity.HasIndex(e => e.MaterialID);
                entity.HasIndex(e => e.ExpiryDate);

                entity.HasOne(e => e.Material)
                    .WithMany(m => m.Inventories)
                    .HasForeignKey(e => e.MaterialID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Supplier)
                    .WithMany(s => s.RawMaterialInventories)
                    .HasForeignKey(e => e.SupplierID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // InboundShipment Configuration
            // ============================================
            modelBuilder.Entity<InboundShipment>(entity =>
            {
                entity.ToTable("InboundShipments");
                entity.HasKey(e => e.InboundShipmentID);
                entity.Property(e => e.Carrier).HasMaxLength(100);
                entity.Property(e => e.TrailerNumber).HasMaxLength(50);
                entity.Property(e => e.BOLNumber).HasMaxLength(50);
                entity.Property(e => e.SealNumber).HasMaxLength(50);
                entity.Property(e => e.SealCondition).HasMaxLength(20);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.Supplier)
                    .WithMany(s => s.InboundShipments)
                    .HasForeignKey(e => e.SupplierID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // InboundInspection Configuration
            // ============================================
            modelBuilder.Entity<InboundInspection>(entity =>
            {
                entity.ToTable("InboundInspections");
                entity.HasKey(e => e.InboundInspectionID);
                entity.Property(e => e.OdorCheck).HasMaxLength(20);
                entity.Property(e => e.TrailerDamage).HasMaxLength(20);
                entity.Property(e => e.ContainerCondition).HasMaxLength(20);
                entity.Property(e => e.TemperatureType).HasMaxLength(20);
                entity.Property(e => e.TemperatureRecorded).HasColumnType("decimal(5,2)");
                entity.Property(e => e.QCHold).HasDefaultValue(false);
                entity.Property(e => e.InspectorInitials).HasMaxLength(10);
                entity.Property(e => e.Comments).HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.InboundShipment)
                    .WithMany(s => s.InboundInspections)
                    .HasForeignKey(e => e.InboundShipmentID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // Recipe Configuration
            // ============================================
            modelBuilder.Entity<Recipe>(entity =>
            {
                entity.ToTable("Recipes");
                entity.HasKey(e => e.RecipeID);
                entity.Property(e => e.RecipeName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TotalYieldKg).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.Recipes)
                    .HasForeignKey(e => e.ProductID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // RecipeIngredient Configuration
            // ============================================
            modelBuilder.Entity<RecipeIngredient>(entity =>
            {
                entity.ToTable("RecipeIngredients");
                entity.HasKey(e => e.RecipeIngredientID);
                entity.Property(e => e.QuantityRequired).HasColumnType("decimal(10,2)").IsRequired();
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.Recipe)
                    .WithMany(r => r.RecipeIngredients)
                    .HasForeignKey(e => e.RecipeID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Material)
                    .WithMany(m => m.RecipeIngredients)
                    .HasForeignKey(e => e.MaterialID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // ProductionLot Configuration
            // ============================================
            modelBuilder.Entity<ProductionLot>(entity =>
            {
                entity.ToTable("ProductionLots");
                entity.HasKey(e => e.LotID);
                entity.Property(e => e.LotNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.BatchSuffix).HasMaxLength(1);
                entity.Property(e => e.LotStatus).HasMaxLength(20).HasDefaultValue("In Progress");
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasIndex(e => e.LotNumber).IsUnique();
                entity.HasIndex(e => e.ProductionDate);
                entity.HasIndex(e => e.BaseLotNumber);

                entity.HasOne(e => e.Product)
                    .WithMany()
                    .HasForeignKey(e => e.ProductID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Supervisor)
                    .WithMany()
                    .HasForeignKey(e => e.SupervisorID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // ProductionBatch Configuration
            // ============================================
            modelBuilder.Entity<ProductionBatch>(entity =>
            {
                entity.ToTable("ProductionBatches");
                entity.HasKey(e => e.BatchID);
                entity.Property(e => e.BatchWeight).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.Lot)
                    .WithMany()
                    .HasForeignKey(e => e.LotID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Recipe)
                    .WithMany(r => r.ProductionBatches)
                    .HasForeignKey(e => e.RecipeID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // BatchIngredient Configuration (Table: BatchIngredientsUsed)
            // ============================================
            modelBuilder.Entity<BatchIngredient>(entity =>
            {
                entity.ToTable("BatchIngredientsUsed");
                entity.HasKey(e => e.BatchIngredientID);
                entity.Property(e => e.QuantityUsed).HasColumnType("decimal(10,2)").IsRequired();
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.ProductionBatch)
                    .WithMany(b => b.BatchIngredients)
                    .HasForeignKey(e => e.BatchID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Inventory)
                    .WithMany(i => i.BatchIngredients)
                    .HasForeignKey(e => e.InventoryID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // Equipment Configuration
            // ============================================
            modelBuilder.Entity<Equipment>(entity =>
            {
                entity.ToTable("Equipment");
                entity.HasKey(e => e.EquipmentID);
                entity.Property(e => e.EquipmentName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.EquipmentType).HasMaxLength(50);
                entity.Property(e => e.EquipmentStatus).HasMaxLength(20).HasDefaultValue("Operational");
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // EquipmentInspection Configuration
            // ============================================
            modelBuilder.Entity<EquipmentInspection>(entity =>
            {
                entity.ToTable("EquipmentInspections");
                entity.HasKey(e => e.InspectionID);
                entity.Property(e => e.CIPCOPStatus).HasMaxLength(20);
                entity.Property(e => e.FunctionCondition).HasMaxLength(20);
                entity.Property(e => e.HygieneCondition).HasMaxLength(20);
                entity.Property(e => e.InspectorInitials).HasMaxLength(10);
                entity.Property(e => e.Comments).HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.ProductionBatch)
                    .WithMany(b => b.EquipmentInspections)
                    .HasForeignKey(e => e.BatchID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Equipment)
                    .WithMany(eq => eq.EquipmentInspections)
                    .HasForeignKey(e => e.EquipmentID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // XRayCheck Configuration
            // ============================================
            modelBuilder.Entity<XRayCheck>(entity =>
            {
                entity.ToTable("XRayChecks");
                entity.HasKey(e => e.XRayCheckID);
                entity.Property(e => e.Indicator_1_2mm).HasMaxLength(1);
                entity.Property(e => e.Indicator_1_5mm).HasMaxLength(1);
                entity.Property(e => e.Indicator_2_0mm).HasMaxLength(1);
                entity.Property(e => e.RejectedPouches).HasDefaultValue(0);
                entity.Property(e => e.QAInitials).HasMaxLength(10);
                entity.Property(e => e.DeviationNotes).HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasIndex(e => e.BatchID);
                entity.HasIndex(e => e.CheckTime);

                // XRayCheck.ProductionBatch is the nav property (from entity definition)
                entity.HasOne(e => e.ProductionBatch)
                    .WithMany(b => b.XRayChecks)
                    .HasForeignKey(e => e.BatchID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // ProcessingCCP Configuration
            // ============================================
            modelBuilder.Entity<ProcessingCCP>(entity =>
            {
                entity.ToTable("ProcessingCCP");
                entity.HasKey(e => e.CCPID);
                entity.Property(e => e.AutoclaveAlarm).HasDefaultValue(false);
                entity.Property(e => e.AlarmReason).HasMaxLength(300);
                entity.Property(e => e.CorrectionAction).HasMaxLength(500);
                entity.Property(e => e.TotalRejectedPouches).HasDefaultValue(0);
                entity.Property(e => e.Comments).HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.ProductionBatch)
                    .WithMany(b => b.ProcessingCCPs)
                    .HasForeignKey(e => e.BatchID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // QualityTest Configuration
            // ============================================
            modelBuilder.Entity<QualityTest>(entity =>
            {
                entity.ToTable("QualityTests");
                entity.HasKey(e => e.TestID);
                entity.Property(e => e.TestType).HasMaxLength(50);
                entity.Property(e => e.TestResult).HasMaxLength(20);
                entity.Property(e => e.TesterInitials).HasMaxLength(10);
                entity.Property(e => e.Comments).HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasIndex(e => new { e.BatchID, e.TestDate });

                entity.HasOne(e => e.ProductionBatch)
                    .WithMany(b => b.QualityTests)
                    .HasForeignKey(e => e.BatchID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // FinishedGoodsInventory Configuration
            // ============================================
            modelBuilder.Entity<FinishedGoodsInventory>(entity =>
            {
                // DDL table name is "FinishedodsInventory" (typo in DDL preserved);
                // entity already has [Table("FinishedodsInventory")] so this overrides cleanly
                entity.ToTable("FinishedodsInventory");
                entity.HasKey(e => e.FGInventoryID);
                entity.Property(e => e.QuantityCases).IsRequired();
                entity.Property(e => e.QuantityPouches).IsRequired();
                entity.Property(e => e.Location).HasMaxLength(100);
                entity.Property(e => e.InventoryStatus).HasMaxLength(20).HasDefaultValue("Available");
                entity.Property(e => e.Status).HasDefaultValue(true);

                // Ignore all [NotMapped] computed properties explicitly
                entity.Ignore(e => e.Product);
                entity.Ignore(e => e.ProductId);
                entity.Ignore(e => e.QualityStatus);
                entity.Ignore(e => e.IsActive);
                entity.Ignore(e => e.QuantityAvailable);
                entity.Ignore(e => e.ModifiedDate);
                entity.Ignore(e => e.ProductionLot);

                entity.HasIndex(e => e.LotID);

                entity.HasOne(e => e.Lot)
                    .WithMany()
                    .HasForeignKey(e => e.LotID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // Customer Configuration
            // ============================================
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(e => e.CustomerID);
                entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(150);
                entity.Property(e => e.BillingAddress).HasMaxLength(300);
                entity.Property(e => e.ShippingAddress).HasMaxLength(300);
                entity.Property(e => e.ContactNumber).HasMaxLength(20);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.PaymentTerms).HasMaxLength(50);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // Order Configuration
            // ============================================
            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");
                entity.HasKey(e => e.OrderID);
                entity.Property(e => e.OrderStatus).HasMaxLength(20).HasDefaultValue("Pending");
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasIndex(e => e.OrderDate);
                entity.HasIndex(e => e.CustomerID);

                entity.HasOne(e => e.Customer)
                    .WithMany(c => c.Orders)
                    .HasForeignKey(e => e.CustomerID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // OrderItem Configuration
            // ============================================
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.ToTable("OrderItems");
                entity.HasKey(e => e.OrderItemID);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Status).HasDefaultValue(true);

                // TotalPrice is a DB-computed column — tell EF not to send it on insert/update
                entity.Property<decimal>("TotalPrice")
                    .HasColumnType("decimal(10,2)")
                    .ValueGeneratedOnAddOrUpdate()
                    .HasComputedColumnSql(
                        "COALESCE(QuantityCases * UnitPrice * 6, 0) + COALESCE(QuantityPouches * UnitPrice, 0)",
                        stored: true);

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(e => e.OrderID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.OrderItems)
                    .HasForeignKey(e => e.ProductID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // Shipment Configuration
            // ============================================
            modelBuilder.Entity<Shipment>(entity =>
            {
                entity.ToTable("Shipments");
                entity.HasKey(e => e.ShipmentID);
                entity.Property(e => e.Carrier).HasMaxLength(100);
                entity.Property(e => e.DriverName).HasMaxLength(100);
                entity.Property(e => e.TrailerNumber).HasMaxLength(50);
                entity.Property(e => e.PlateNumber).HasMaxLength(20);
                entity.Property(e => e.BOLNumber).HasMaxLength(50);
                entity.Property(e => e.SealNumber).HasMaxLength(50);
                entity.Property(e => e.ShipmentStatus).HasMaxLength(20).HasDefaultValue("Pending");
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasIndex(e => e.ShipmentDate);
                entity.HasIndex(e => e.CustomerID);

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.Shipments)
                    .HasForeignKey(e => e.OrderID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Customer)
                    .WithMany(c => c.Shipments)
                    .HasForeignKey(e => e.CustomerID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // ShipmentItem Configuration
            // ============================================
            modelBuilder.Entity<ShipmentItem>(entity =>
            {
                entity.ToTable("ShipmentItems");
                entity.HasKey(e => e.ShipmentItemID);
                entity.Property(e => e.LotNumber).HasMaxLength(20);
                entity.Property(e => e.QuantityReturned).HasDefaultValue(0);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.Shipment)
                    .WithMany(s => s.ShipmentItems)
                    .HasForeignKey(e => e.ShipmentID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.FinishedGoodsInventory)
                    .WithMany()
                    .HasForeignKey(e => e.FGInventoryID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // OutboundInspection Configuration
            // ============================================
            modelBuilder.Entity<OutboundInspection>(entity =>
            {
                entity.ToTable("OutboundInspections");
                entity.HasKey(e => e.OutboundInspectionID);
                entity.Property(e => e.TrailerOdorCheck).HasMaxLength(20);
                entity.Property(e => e.TrailerDamageCheck).HasMaxLength(20);
                entity.Property(e => e.ProductCondition).HasMaxLength(20);
                entity.Property(e => e.PalletizationCheck).HasMaxLength(20);
                entity.Property(e => e.InspectorInitials).HasMaxLength(10);
                entity.Property(e => e.Comments).HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue(true);

                entity.HasOne(e => e.Shipment)
                    .WithMany(s => s.OutboundInspections)
                    .HasForeignKey(e => e.ShipmentID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // Invoice Configuration
            // ============================================
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoices");
                entity.HasKey(e => e.InvoiceID);
                entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Subtotal).HasColumnType("decimal(10,2)");
                entity.Property(e => e.TaxAmount).HasColumnType("decimal(10,2)");
                entity.Property(e => e.DiscountAmount).HasColumnType("decimal(10,2)").HasDefaultValue(0m);
                entity.Property(e => e.ShippingCost).HasColumnType("decimal(10,2)").HasDefaultValue(0m);
                entity.Property(e => e.PaymentStatus).HasMaxLength(20).HasDefaultValue("Unpaid");
                entity.Property(e => e.Status).HasDefaultValue(true);

                // TotalAmount is DB-computed — declare it so EF knows not to write it
                entity.Property<decimal>("TotalAmount")
                    .HasColumnType("decimal(10,2)")
                    .ValueGeneratedOnAddOrUpdate()
                    .HasComputedColumnSql(
                        "COALESCE(Subtotal, 0) + COALESCE(TaxAmount, 0) - COALESCE(DiscountAmount, 0) + COALESCE(ShippingCost, 0)",
                        stored: true);

                entity.HasIndex(e => e.InvoiceNumber).IsUnique();
                entity.HasIndex(e => e.InvoiceDate);
                entity.HasIndex(e => e.CustomerID);

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.Invoices)
                    .HasForeignKey(e => e.OrderID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Customer)
                    .WithMany(c => c.Invoices)
                    .HasForeignKey(e => e.CustomerID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Updater)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================================
            // AuditLog Configuration
            // ============================================
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("AuditLogs");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).HasMaxLength(50);
                entity.Property(e => e.UserName).HasMaxLength(100);
                entity.Property(e => e.Action).HasMaxLength(50);
                entity.Property(e => e.EntityType).HasMaxLength(100);
                entity.Property(e => e.EntityId).HasMaxLength(100);
                entity.Property(e => e.OldValues).HasMaxLength(4000);
                entity.Property(e => e.NewValues).HasMaxLength(4000);
                entity.Property(e => e.IpAddress).HasMaxLength(50);
                entity.Property(e => e.Notes).HasMaxLength(500);
            });
        }
    }
}