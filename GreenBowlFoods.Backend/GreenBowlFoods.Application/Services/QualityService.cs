using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Repositories;
using System;
using System.Threading.Tasks;

namespace GreenBowlFoods.Application.Services
{
    public class QualityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuditService _auditService;

        public QualityService(IUnitOfWork unitOfWork, AuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
        }

        // ========================= XRAY =========================

        public async Task<XRayCheck> AddXRayCheckAsync(
            int batchId,
            string result,
            string? rejectionReason,
            int? rejectedUnits,
            string? detectedContaminant,
            int checkedBy)
        {
            if (string.IsNullOrWhiteSpace(result))
                throw new ArgumentException("X-Ray result is required");

            var batch = await _unitOfWork.ProductionBatches.GetByIdAsync(batchId)
                        ?? throw new InvalidOperationException("Batch not found");

            var normalizedResult = result.Trim().ToUpperInvariant();

            var xrayCheck = new XRayCheck
            {
                BatchID = batchId,
                CheckTime = DateTime.UtcNow,
                // map provided inputs into entity fields available
                RejectedPouches = rejectedUnits ?? 0,
                QAInitials = checkedBy.ToString(),
                DeviationNotes = normalizedResult
                    + (string.IsNullOrWhiteSpace(rejectionReason) ? string.Empty : $": {rejectionReason}")
                    + (string.IsNullOrWhiteSpace(detectedContaminant) ? string.Empty : $" (contaminant: {detectedContaminant})"),
                CreatedBy = checkedBy,
                CreatedAt = DateTime.UtcNow,
                Status = true
            };

            await _unitOfWork.XRayChecks.AddAsync(xrayCheck);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "XRayCheck",
                entityId: xrayCheck.XRayCheckID.ToString(),
                action: "CREATE",
                userId: checkedBy,
                userName: string.Empty,
                oldValues: null,
                newValues: xrayCheck,
                ipAddress: null,
                notes: $"X-RAY → {normalizedResult}");

            return xrayCheck;
        }

        // ========================= CCP =========================

        public async Task<ProcessingCCP> AddCCPRecordAsync(
            int batchId,
            string ccpPoint,
            decimal? temperature,
            decimal? criticalLimit,
            string status,
            string? correctiveAction,
            int checkedBy)
        {
            if (string.IsNullOrWhiteSpace(ccpPoint))
                throw new ArgumentException("CCP point is required");

            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("CCP status is required");

            var batch = await _unitOfWork.ProductionBatches.GetByIdAsync(batchId)
                        ?? throw new InvalidOperationException("Batch not found");

            var normalizedStatus = status.Trim().ToUpperInvariant();

            var ccp = new ProcessingCCP
            {
                BatchID = batchId,
                AutoclaveAlarm = normalizedStatus == "FAIL",
                AlarmReason = ccpPoint.Trim(),
                CorrectionAction = normalizedStatus == "FAIL" ? correctiveAction : null,
                TotalRejectedPouches = 0,
                Comments = $"Temp:{temperature?.ToString() ?? "N/A"} CL:{criticalLimit?.ToString() ?? "N/A"} Status:{normalizedStatus}",
                CreatedBy = checkedBy,
                CreatedAt = DateTime.UtcNow,
                Status = true
            };

            await _unitOfWork.ProcessingCCPs.AddAsync(ccp);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "ProcessingCCP",
                entityId: ccp.CCPID.ToString(),
                action: "CREATE",
                userId: checkedBy,
                userName: string.Empty,
                oldValues: null,
                newValues: ccp,
                ipAddress: null,
                notes: $"CCP {ccpPoint} → {normalizedStatus}");

            return ccp;
        }

        // ========================= QUALITY TEST =========================

        public async Task<QualityTest> AddQualityTestAsync(
            int? batchId,
            int? inventoryId,
            string testType,
            string testName,
            string result,
            string? testValue,
            string? acceptanceCriteria,
            int testedBy)
        {
            if (batchId == null && inventoryId == null)
                throw new ArgumentException("Either batchId or inventoryId must be provided");

            if (string.IsNullOrWhiteSpace(testType))
                throw new ArgumentException("Test type is required");

            if (string.IsNullOrWhiteSpace(testName))
                throw new ArgumentException("Test name is required");

            if (string.IsNullOrWhiteSpace(result))
                throw new ArgumentException("Test result is required");

            var normalizedResult = result.Trim().ToUpperInvariant();

            // Domain model requires BatchID; if inventoryId was supplied use it as a fallback id.
            var resolvedBatchId = batchId ?? inventoryId!.Value;

            var test = new QualityTest
            {
                BatchID = resolvedBatchId,
                TestType = testType.Trim(),
                TestResult = normalizedResult,
                TestDate = DateTime.UtcNow,
                TesterInitials = testedBy.ToString(),
                Comments = $"{testName}{(string.IsNullOrWhiteSpace(testValue) ? string.Empty : $" value:{testValue}")}{(string.IsNullOrWhiteSpace(acceptanceCriteria) ? string.Empty : $" criteria:{acceptanceCriteria}")}",
                CreatedBy = testedBy,
                CreatedAt = DateTime.UtcNow,
                Status = true
            };

            await _unitOfWork.QualityTests.AddAsync(test);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "QualityTest",
                entityId: test.TestID.ToString(),
                action: "CREATE",
                userId: testedBy,
                userName: string.Empty,
                oldValues: null,
                newValues: test,
                ipAddress: null,
                notes: $"TEST {testName} → {normalizedResult}");

            return test;
        }

        // ========================= QUALITY HOLD =========================

        public async Task TriggerQualityHoldAsync(int batchId, string reason, int userId)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Hold reason is required");

            var batch = await _unitOfWork.ProductionBatches.GetByIdAsync(batchId)
                        ?? throw new InvalidOperationException("Batch not found");

            if (batch.Status == false)
                return; // already not active (idempotent)

            batch.Status = false; // pause production / mark not active
            batch.UpdatedBy = userId;
            batch.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.ProductionBatches.Update(batch);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "ProductionBatch",
                entityId: batch.BatchID.ToString(),
                action: "QUALITY_HOLD",
                userId: userId,
                userName: string.Empty,
                oldValues: null,
                newValues: new { batch.BatchID, HoldReason = reason },
                ipAddress: null,
                notes: reason);
        }

        public async Task ReleaseQualityHoldAsync(int batchId, bool approved, int userId)
        {
            var batch = await _unitOfWork.ProductionBatches.GetByIdAsync(batchId)
                        ?? throw new InvalidOperationException("Batch not found");

            if (batch.Status == true && approved)
                return; // already active and approved

            var oldStatus = batch.Status;

            batch.Status = approved; // true = resume, false = remain/invalidate
            batch.UpdatedBy = userId;
            batch.UpdatedAt = DateTime.UtcNow;

            // If not approved, keep not active (business: cancellation handled elsewhere)
            _unitOfWork.ProductionBatches.Update(batch);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "ProductionBatch",
                entityId: batch.BatchID.ToString(),
                action: "QUALITY_DECISION",
                userId: userId,
                userName: string.Empty,
                oldValues: new { OldActive = oldStatus },
                newValues: new { Approved = approved },
                ipAddress: null,
                notes: approved ? "Released from quality hold" : "Rejected at quality");
        }
    }
}
