using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Repositories;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace GreenBowlFoods.Application.Services
{
    public class AuditService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuditService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task LogAsync(
            string entityType,          // e.g. "Customer", "Order", "ProductionBatch"
            string entityId,            // always string for flexibility
            string action,              // Create, Update, Delete, StatusChange, etc.
            int userId,
            string userName,
            object? oldValues = null,
            object? newValues = null,
            string? ipAddress = null,
            string? notes = null
        )
        {
            var auditLog = new AuditLog
            {
                UserId = userId.ToString(),
                UserName = userName,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Timestamp = DateTime.UtcNow,
                OldValues = oldValues == null 
                    ? string.Empty 
                    : JsonSerializer.Serialize(oldValues),
                NewValues = newValues == null 
                    ? string.Empty 
                    : JsonSerializer.Serialize(newValues),
                IpAddress = ipAddress ?? string.Empty,
                Notes = notes ?? string.Empty
            };

            await _unitOfWork.AuditLogs.AddAsync(auditLog);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
