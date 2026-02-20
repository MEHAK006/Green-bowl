using System;

namespace GreenBowlFoods.Domain.Entities
{
    /// <summary>
    /// Represents an audit log entry for tracking changes in the system
    /// </summary>
    public class AuditLog
    {
        public int Id { get; set; }
        
        /// <summary>
        /// The user who performed the action
        /// </summary>
        public string UserId { get; set; } = string.Empty;
        
        /// <summary>
        /// Username of the person who performed the action
        /// </summary>
        public string UserName { get; set; } = string.Empty;
        
        /// <summary>
        /// The type of action performed (Create, Update, Delete, etc.)
        /// </summary>
        public string Action { get; set; } = string.Empty;
        
        /// <summary>
        /// The entity type that was affected (e.g., "Product", "Order", etc.)
        /// </summary>
        public string EntityType { get; set; } = string.Empty;
        
        /// <summary>
        /// The ID of the entity that was affected
        /// </summary>
        public string EntityId { get; set; } = string.Empty;
        
        /// <summary>
        /// The timestamp when the action occurred
        /// </summary>
        public DateTime Timestamp { get; set; }
        
        /// <summary>
        /// The old values (before the change) in JSON format
        /// </summary>
        public string OldValues { get; set; } = string.Empty;
        
        /// <summary>
        /// The new values (after the change) in JSON format
        /// </summary>
        public string NewValues { get; set; } = string.Empty;
        
        /// <summary>
        /// The IP address from which the action was performed
        /// </summary>
        public string IpAddress { get; set; } = string.Empty;
        
        /// <summary>
        /// Additional notes or context about the change
        /// </summary>
        public string Notes { get; set; } = string.Empty;
    }
}