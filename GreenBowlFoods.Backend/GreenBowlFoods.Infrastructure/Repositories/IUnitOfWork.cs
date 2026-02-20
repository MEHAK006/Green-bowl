using System;
using System.Threading.Tasks;
using GreenBowlFoods.Domain.Entities;

namespace GreenBowlFoods.Infrastructure.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Supplier> Suppliers { get; }
        IRepository<RawMaterial> RawMaterials { get; }
        IRawMaterialInventoryRepository RawMaterialInventories { get; }
        IRepository<Product> Products { get; }
        IRepository<Recipe> Recipes { get; }
        IRepository<RecipeIngredient> RecipeIngredients { get; }
        IProductionLotRepository ProductionLots { get; }
        IProductionBatchRepository ProductionBatches { get; }
        IRepository<BatchIngredient> BatchIngredients { get; }
        IRepository<Equipment> Equipments { get; }
        IRepository<EquipmentInspection> EquipmentInspections { get; }
        IRepository<XRayCheck> XRayChecks { get; }
        IRepository<ProcessingCCP> ProcessingCCPs { get; }
        IRepository<QualityTest> QualityTests { get; }
        IFinishedGoodsInventoryRepository FinishedGoodsInventories { get; }
        IRepository<Customer> Customers { get; }
        IRepository<Order> Orders { get; }
        IRepository<OrderItem> OrderItems { get; }
        IRepository<Shipment> Shipments { get; }
        IRepository<ShipmentItem> ShipmentItems { get; }
        IRepository<InboundShipment> InboundShipments { get; }
        IRepository<InboundInspection> InboundInspections { get; }
        IRepository<OutboundInspection> OutboundInspections { get; }
        IRepository<Invoice> Invoices { get; }
        IRepository<User> Users { get; }
        IRepository<AuditLog> AuditLogs { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
