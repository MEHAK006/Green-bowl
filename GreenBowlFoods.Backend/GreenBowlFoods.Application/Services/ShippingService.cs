using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GreenBowlFoods.Application.Services
{
    public class ShippingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuditService _auditService;

        public ShippingService(IUnitOfWork unitOfWork, AuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
        }

        // ========================= SHIPMENT CREATION =========================

        public async Task<Shipment> CreateShipmentAsync(
            int orderId,
            int customerId,
            string carrier,
            string? driverName,
            string? trailerNumber,
            string? plateNumber,
            string? bolNumber,
            int createdBy)
        {
            if (string.IsNullOrWhiteSpace(carrier))
                throw new ArgumentException("Carrier is required");

            var order = await _unitOfWork.Orders.GetByIdAsync(orderId)
                        ?? throw new InvalidOperationException("Order not found");

            var shipment = new Shipment
            {
                OrderID = orderId,
                CustomerID = customerId,
                ShipmentDate = DateTime.UtcNow,
                Carrier = carrier.Trim(),
                DriverName = driverName,
                TrailerNumber = trailerNumber,
                PlateNumber = plateNumber,
                BOLNumber = bolNumber,
                ShipmentStatus = "PENDING",
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                Status = true
            };

            await _unitOfWork.Shipments.AddAsync(shipment);
            await _unitOfWork.SaveChangesAsync();

            await _audit_service_log_create_shipment(shipment, createdBy);

            return shipment;
        }

        private async Task _audit_service_log_create_shipment(Shipment shipment, int userId)
        {
            await _auditService.LogAsync(
                entityType: "Shipment",
                entityId: shipment.ShipmentID.ToString(),
                action: "CREATE",
                userId: userId,
                userName: string.Empty,
                oldValues: null,
                newValues: shipment,
                ipAddress: null,
                notes: "Shipment record created");
        }

        // ========================= OUTBOUND INSPECTION =========================

        public async Task<OutboundInspection> AddOutboundInspectionAsync(
            int shipmentId,
            string trailerOdorCheck,
            string trailerDamageCheck,
            string productCondition,
            string palletizationCheck,
            bool documentVerified,
            string inspectorInitials,
            string? comments,
            int userId)
        {
            var shipment = await _unitOfWork.Shipments.GetByIdAsync(shipmentId)
                          ?? throw new InvalidOperationException("Shipment not found");

            var inspection = new OutboundInspection
            {
                ShipmentID = shipmentId,
                InspectionDateTime = DateTime.UtcNow,
                TrailerOdorCheck = trailerOdorCheck,
                TrailerDamageCheck = trailerDamageCheck,
                ProductCondition = productCondition,
                PalletizationCheck = palletizationCheck,
                DocumentVerified = documentVerified,
                InspectorInitials = inspectorInitials,
                Comments = comments,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                Status = true
            };

            await _unitOfWork.OutboundInspections.AddAsync(inspection);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "OutboundInspection",
                entityId: inspection.OutboundInspectionID.ToString(),
                action: "CREATE",
                userId: userId,
                userName: string.Empty,
                oldValues: null,
                newValues: inspection,
                ipAddress: null,
                notes: "Outbound inspection completed");

            return inspection;
        }

        // ========================= CONFIRM SHIPMENT =========================

        public async Task ConfirmShipmentAsync(
            int shipmentId,
            List<ShipmentItem> items,
            int palletsLoaded,
            string sealNumber,
            int userId)
        {
            var shipment = await _unitOfWork.Shipments.GetByIdAsync(shipmentId)
                          ?? throw new InvalidOperationException("Shipment not found");

            if (!string.Equals(shipment.ShipmentStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Shipment is not in PENDING state");

            foreach (var item in items)
            {
                item.ShipmentID = shipmentId;
                item.CreatedAt = DateTime.UtcNow;
                item.CreatedBy = userId;
                item.Status = true;

                await _unitOfWork.ShipmentItems.AddAsync(item);

                // Deduct from Finished Goods Inventory (repository handles integer casting)
                await _unitOfWork.FinishedGoodsInventories.DeductQuantityAsync(
                    item.FGInventoryID,
                    (item.QuantityCases ?? 0) + (item.QuantityPouches ?? 0)
                );
            }

            shipment.PalletsLoaded = palletsLoaded;
            shipment.SealNumber = sealNumber;
            shipment.ShipmentStatus = "IN_TRANSIT";
            shipment.UpdatedAt = DateTime.UtcNow;
            shipment.UpdatedBy = userId;

            _unitOfWork.Shipments.Update(shipment);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "Shipment",
                entityId: shipmentId.ToString(),
                action: "DISPATCH",
                userId: userId,
                userName: string.Empty,
                oldValues: new { ShipmentStatus = "PENDING" },
                newValues: new { ShipmentStatus = "IN_TRANSIT" },
                ipAddress: null,
                notes: "Shipment dispatched");
        }

        // ========================= DELIVERY CONFIRM =========================

        public async Task ConfirmDeliveryAsync(int shipmentId, int userId)
        {
            var shipment = await _unitOfWork.Shipments.GetByIdAsync(shipmentId)
                          ?? throw new InvalidOperationException("Shipment not found");

            if (!string.Equals(shipment.ShipmentStatus, "IN_TRANSIT", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Shipment is not in transit");

            shipment.ShipmentStatus = "DELIVERED";
            shipment.UpdatedAt = DateTime.UtcNow;
            shipment.UpdatedBy = userId;

            _unitOfWork.Shipments.Update(shipment);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "Shipment",
                entityId: shipmentId.ToString(),
                action: "DELIVERED",
                userId: userId,
                userName: string.Empty,
                oldValues: new { ShipmentStatus = "IN_TRANSIT" },
                newValues: new { ShipmentStatus = "DELIVERED" },
                ipAddress: null,
                notes: "Shipment delivered");
        }
    }
}
