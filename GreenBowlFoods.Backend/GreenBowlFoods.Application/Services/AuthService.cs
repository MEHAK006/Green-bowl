using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Repositories;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using BCryptNet = BCrypt.Net.BCrypt;

namespace GreenBowlFoods.Application.Services
{
    public class AuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuditService _auditService;

        public AuthService(IUnitOfWork unitOfWork, AuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
        }

        // ============================
        // AUTHENTICATE
        // ============================
        public async Task<User?> AuthenticateAsync(string username, string password, string? ipAddress = null)
        {
            var user = await _unitOfWork.Users.FirstOrDefaultAsync(
                u => u.Username == username && u.Status == true
            );

            if (user == null)
                return null;

            bool passwordMatches = false;

            if (!string.IsNullOrEmpty(user.PasswordHash) &&
                (user.PasswordHash.StartsWith("$2a$") || user.PasswordHash.StartsWith("$2b$") || user.PasswordHash.StartsWith("$2y$") || user.PasswordHash.StartsWith("$2$")))
            {
                // Verify BCrypt hash
                passwordMatches = BCryptNet.Verify(password, user.PasswordHash);
            }
            else
            {
                // Legacy: compare SHA256 hash
                var passwordHash = HashPassword(password);
                passwordMatches = user.PasswordHash == passwordHash;
            }

            if (!passwordMatches)
                return null;

            // Optional audit log for login
            await _auditService.LogAsync(
                entityType: "User",
                entityId: user.UserID.ToString(),
                action: "Login",
                userId: user.UserID,
                userName: user.Username,
                oldValues: null,
                newValues: null,
                ipAddress: ipAddress,
                notes: "User login successful"
            );

            return user;
        }

        // ============================
        // REGISTER
        // ============================
        public async Task<User> RegisterAsync(
            string username,
            string password,
            string fullName,
            string role,
            string? email,
            int createdByUserId,
            string createdByUserName,
            string? ipAddress = null
        )
        {
            var existingUser = await _unitOfWork.Users.FirstOrDefaultAsync(
                u => u.Username == username || (email != null && u.Email == email)
            );

            if (existingUser != null)
                throw new Exception("User already exists");

            var user = new User
            {
                Username = username,
                // store BCrypt hash for new users
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                FullName = fullName,
                Role = string.IsNullOrEmpty(email) ? "User" : "Customer",
                Email = email,
                Status = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                // Use null for self-registration (no user 0 exists); SQLite FK fails on invalid reference
                CreatedBy = createdByUserId == 0 ? null : createdByUserId,
                UpdatedBy = createdByUserId == 0 ? null : createdByUserId
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            // Audit log
            await _auditService.LogAsync(
                entityType: "User",
                entityId: user.UserID.ToString(),
                action: "Create",
                userId: createdByUserId,
                userName: createdByUserName,
                oldValues: null,
                newValues: user,
                ipAddress: ipAddress,
                notes: "User registered"
            );

            return user;
        }

        // ============================
        // CHANGE PASSWORD
        // ============================
        public async Task<bool> ChangePasswordAsync(
            int userId,
            string currentPassword,
            string newPassword,
            int updatedByUserId,
            string updatedByUserName,
            string? ipAddress = null
        )
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null || user.Status == false)
                return false;

            // Verify current password (support BCrypt and legacy SHA256)
            bool currentMatches = false;
            if (!string.IsNullOrEmpty(user.PasswordHash) &&
                (user.PasswordHash.StartsWith("$2a$") || user.PasswordHash.StartsWith("$2b$") || user.PasswordHash.StartsWith("$2y$") || user.PasswordHash.StartsWith("$2$")))
            {
                currentMatches = BCryptNet.Verify(currentPassword, user.PasswordHash);
            }
            else
            {
                var currentPasswordHash = HashPassword(currentPassword);
                currentMatches = user.PasswordHash == currentPasswordHash;
            }

            if (!currentMatches)
                return false;

            var oldState = new { user.PasswordHash };

            // Store new password using BCrypt
            user.PasswordHash = BCryptNet.HashPassword(newPassword);
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = updatedByUserId;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();

            // Audit log
            await _auditService.LogAsync(
                entityType: "User",
                entityId: user.UserID.ToString(),
                action: "ChangePassword",
                userId: updatedByUserId,
                userName: updatedByUserName,
                oldValues: oldState,
                newValues: new { user.PasswordHash },
                ipAddress: ipAddress,
                notes: "Password changed"
            );

            return true;
        }

        // ============================
        // HASHING
        // ============================
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
