using Microsoft.EntityFrameworkCore.Storage;
using GreenBowlFoods.Infrastructure.Data;
using GreenBowlFoods.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace GreenBowlFoods.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GreenBowlDbContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(GreenBowlDbContext context)
        {
            _context = context;

            Suppliers = new Repository<Supplier>(_context);
            RawMaterials = new Repository<RawMaterial>(_context);
            RawMaterialInventories = new RawMaterialInventoryRepository(_context);
            Products = new Repository<Product>(_context);
            Recipes = new Repository<Recipe>(_context);
            RecipeIngredients = new Repository<RecipeIngredient>(_context);
            ProductionLots = new ProductionLotRepository(_context);
            ProductionBatches = new ProductionBatchRepository(_context);
            BatchIngredients = new Repository<BatchIngredient>(_context);
            Equipments = new Repository<Equipment>(_context);
            EquipmentInspections = new Repository<EquipmentInspection>(_context);
            XRayChecks = new Repository<XRayCheck>(_context);
            ProcessingCCPs = new Repository<ProcessingCCP>(_context);
            QualityTests = new Repository<QualityTest>(_context);
            FinishedGoodsInventories = new FinishedGoodsInventoryRepository(_context);
            Customers = new Repository<Customer>(_context);
            Orders = new Repository<Order>(_context);
            OrderItems = new Repository<OrderItem>(_context);
            Shipments = new Repository<Shipment>(_context);
            ShipmentItems = new Repository<ShipmentItem>(_context);
            InboundShipments = new Repository<InboundShipment>(_context);
            InboundInspections = new Repository<InboundInspection>(_context);
            OutboundInspections = new Repository<OutboundInspection>(_context);
            Invoices = new Repository<Invoice>(_context);
            Users = new Repository<User>(_context);
            AuditLogs = new Repository<AuditLog>(_context);
        }

        public IRepository<Supplier> Suppliers { get; private set; }
        public IRepository<RawMaterial> RawMaterials { get; private set; }
        public IRawMaterialInventoryRepository RawMaterialInventories { get; private set; }
        public IRepository<Product> Products { get; private set; }
        public IRepository<Recipe> Recipes { get; private set; }
        public IRepository<RecipeIngredient> RecipeIngredients { get; private set; }
        public IProductionLotRepository ProductionLots { get; private set; }
        public IProductionBatchRepository ProductionBatches { get; private set; }
        public IRepository<BatchIngredient> BatchIngredients { get; private set; }
        public IRepository<Equipment> Equipments { get; private set; }
        public IRepository<EquipmentInspection> EquipmentInspections { get; private set; }
        public IRepository<XRayCheck> XRayChecks { get; private set; }
        public IRepository<ProcessingCCP> ProcessingCCPs { get; private set; }
        public IRepository<QualityTest> QualityTests { get; private set; }
        public IFinishedGoodsInventoryRepository FinishedGoodsInventories { get; private set; }
        public IRepository<Customer> Customers { get; private set; }
        public IRepository<Order> Orders { get; private set; }
        public IRepository<OrderItem> OrderItems { get; private set; }
        public IRepository<Shipment> Shipments { get; private set; }
        public IRepository<ShipmentItem> ShipmentItems { get; private set; }
        public IRepository<InboundShipment> InboundShipments { get; private set; }
        public IRepository<InboundInspection> InboundInspections { get; private set; }
        public IRepository<OutboundInspection> OutboundInspections { get; private set; }
        public IRepository<Invoice> Invoices { get; private set; }
        public IRepository<User> Users { get; private set; }
        public IRepository<AuditLog> AuditLogs { get; private set; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
