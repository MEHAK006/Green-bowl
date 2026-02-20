# API Documentation

## Green Bowl Foods Digital Management System

Base URL: `https://localhost:55916/api`

---

## 🔐 Authentication

### Register User
```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "john.doe",
  "email": "john@example.com",
  "password": "SecurePass@123",
  "firstName": "John",
  "lastName": "Doe",
  "role": "ProductionSupervisor",
  "department": "Production"
}
```

**Response:**
```json
{
  "message": "User registered successfully",
  "userId": 1
}
```

### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "john.doe",
  "password": "SecurePass@123"
}
```

**Response:**
```json
{
  "userId": 1,
  "username": "john.doe",
  "email": "john@example.com",
  "role": "ProductionSupervisor",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

## 📦 Inventory Management

### Receive Inbound Shipment
```http
POST /api/inventory/receive
Authorization: Bearer {token}
Content-Type: application/json

{
  "materialId": 1,
  "inboundShipmentId": 1,
  "lotNumber": "SUP20260213001",
  "quantity": 1000,
  "expiryDate": "2026-08-13",
  "manufactureDate": "2026-02-10",
  "receivedTemperature": 4.5,
  "storageLocation": "Warehouse-A-01"
}
```

**Response:**
```json
{
  "message": "Inventory received successfully",
  "inventoryId": 1
}
```

### Get Low Stock Items
```http
GET /api/inventory/low-stock
Authorization: Bearer {token}
```

**Response:**
```json
[
  {
    "inventoryId": 5,
    "materialId": 2,
    "material": {
      "name": "Sugar",
      "reorderLevel": 100
    },
    "quantityAvailable": 45,
    "lotNumber": "LOT20260201"
  }
]
```

### Get Expiring Items
```http
GET /api/inventory/expiring?days=30
Authorization: Bearer {token}
```

**Response:**
```json
[
  {
    "inventoryId": 3,
    "materialId": 1,
    "material": {
      "name": "Milk Powder"
    },
    "expiryDate": "2026-03-15",
    "quantityAvailable": 120,
    "lotNumber": "LOT20260115"
  }
]
```

### Put Inventory on QC Hold
```http
POST /api/inventory/5/qc-hold
Authorization: Bearer {token}
Content-Type: application/json

{
  "remarks": "Temperature deviation detected during receiving"
}
```

### Release from QC Hold
```http
POST /api/inventory/5/qc-release
Authorization: Bearer {token}
Content-Type: application/json

{
  "approved": true
}
```

### Get Available Quantity
```http
GET /api/inventory/material/1/quantity
Authorization: Bearer {token}
```

**Response:**
```json
{
  "materialId": 1,
  "availableQuantity": 1250.50
}
```

---

## 🏭 Production Management

### Create Production Lot
```http
POST /api/production/lot
Authorization: Bearer {token}
Content-Type: application/json

{
  "productId": 1,
  "productionDate": "2026-02-13"
}
```

**Response:**
```json
{
  "message": "Production lot created successfully",
  "lotId": 1,
  "lotNumber": "20260213"
}
```

### Create Production Batch
```http
POST /api/production/batch
Authorization: Bearer {token}
Content-Type: application/json

{
  "lotId": 1,
  "recipeId": 1,
  "plannedQuantity": 500,
  "equipmentId": 2
}
```

**Response:**
```json
{
  "message": "Production batch created successfully",
  "batchId": 1,
  "batchNumber": "20260213A"
}
```

### Record Batch Usage
```http
POST /api/production/batch/1/record-usage
Authorization: Bearer {token}
```

**Response:**
```json
{
  "message": "Batch usage recorded successfully"
}
```

### Close Production Batch
```http
POST /api/production/batch/1/close
Authorization: Bearer {token}
Content-Type: application/json

{
  "actualQuantity": 485.5
}
```

**Response:**
```json
{
  "message": "Batch closed successfully"
}
```

### Get Batch Yield
```http
GET /api/production/batch/1/yield
Authorization: Bearer {token}
```

**Response:**
```json
{
  "batchId": 1,
  "yieldPercentage": 97.1
}
```

---

## 🧪 Quality Control

### Add X-Ray Check
```http
POST /api/quality/xray
Authorization: Bearer {token}
Content-Type: application/json

{
  "batchId": 1,
  "result": "Pass",
  "rejectionReason": null,
  "rejectedUnits": 0,
  "detectedContaminant": null
}
```

**Response:**
```json
{
  "message": "X-Ray check recorded",
  "xrayCheckId": 1
}
```

### Add CCP Record
```http
POST /api/quality/ccp
Authorization: Bearer {token}
Content-Type: application/json

{
  "batchId": 1,
  "ccpPoint": "Cooking",
  "temperature": 75.5,
  "criticalLimit": 75.0,
  "status": "InControl",
  "correctiveAction": null
}
```

**Response:**
```json
{
  "message": "CCP record added",
  "ccpId": 1
}
```

### Add Quality Test
```http
POST /api/quality/test
Authorization: Bearer {token}
Content-Type: application/json

{
  "batchId": 1,
  "inventoryId": null,
  "testType": "Microbiological",
  "testName": "E.coli Detection",
  "result": "Pass",
  "testValue": "Negative",
  "acceptanceCriteria": "Absence in 25g"
}
```

**Response:**
```json
{
  "message": "Quality test recorded",
  "testId": 1
}
```

### Trigger Quality Hold
```http
POST /api/quality/batch/1/hold
Authorization: Bearer {token}
Content-Type: application/json

{
  "reason": "CCP deviation - temperature out of range"
}
```

### Release Quality Hold
```http
POST /api/quality/batch/1/release
Authorization: Bearer {token}
Content-Type: application/json

{
  "approved": false
}
```

---

## 🔍 Traceability

### Forward Trace (Supplier → Customer)
```http
GET /api/traceability/forward/SUP20260213001
Authorization: Bearer {token}
```

**Response:**
```json
{
  "traceType": "Forward",
  "sourceLotNumber": "SUP20260213001",
  "sourceType": "RawMaterial",
  "materialName": "Organic Wheat Flour",
  "receivedDate": "2026-02-13T08:30:00Z",
  "batches": [
    {
      "batchNumber": "20260213A",
      "startTime": "2026-02-13T10:00:00Z",
      "endTime": "2026-02-13T14:30:00Z",
      "finishedGoods": [
        {
          "lotNumber": "20260213A",
          "quantityProduced": 485.5,
          "productionDate": "2026-02-13"
        }
      ],
      "shipments": [
        {
          "shipmentNumber": "SHP20260214001",
          "shipmentDate": "2026-02-14",
          "carrier": "ABC Logistics",
          "trackingNumber": "TRK123456",
          "status": "Shipped"
        }
      ]
    }
  ]
}
```

### Backward Trace (Customer → Supplier)
```http
GET /api/traceability/backward/20260213A
Authorization: Bearer {token}
```

**Response:**
```json
{
  "traceType": "Backward",
  "sourceLotNumber": "20260213A",
  "productionBatch": {
    "batchNumber": "20260213A",
    "startTime": "2026-02-13T10:00:00Z",
    "endTime": "2026-02-13T14:30:00Z"
  },
  "rawMaterials": [
    {
      "materialName": "Organic Wheat Flour",
      "inventoryLotNumber": "SUP20260213001",
      "quantityUsed": 320.0,
      "usedDate": "2026-02-13T10:15:00Z",
      "inventoryDetails": {
        "supplierId": 1,
        "receivedDate": "2026-02-13T08:30:00Z",
        "expiryDate": "2026-08-13"
      }
    },
    {
      "materialName": "Salt",
      "inventoryLotNumber": "SUP20260210002",
      "quantityUsed": 5.5,
      "usedDate": "2026-02-13T10:15:00Z",
      "inventoryDetails": {
        "supplierId": 2,
        "receivedDate": "2026-02-10T14:00:00Z",
        "expiryDate": "2027-02-10"
      }
    }
  ]
}
```

---

## 🔑 Authorization Roles

| Endpoint | Admin | ProductionSupervisor | QA | Warehouse | Sales | ViewOnly |
|----------|-------|----------------------|----|-----------|-------|----------|
| POST /inventory/receive | ✅ | ❌ | ❌ | ✅ | ❌ | ❌ |
| POST /inventory/qc-hold | ✅ | ❌ | ✅ | ❌ | ❌ | ❌ |
| POST /production/lot | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| POST /production/batch | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| POST /quality/xray | ✅ | ❌ | ✅ | ❌ | ❌ | ❌ |
| POST /quality/ccp | ✅ | ✅ | ✅ | ❌ | ❌ | ❌ |
| GET /traceability/* | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |

---

## ⚠️ Error Responses

### 400 Bad Request
```json
{
  "message": "Insufficient stock for material Wheat Flour"
}
```

### 401 Unauthorized
```json
{
  "message": "Invalid username or password"
}
```

### 403 Forbidden
```json
{
  "message": "Access denied: Insufficient permissions"
}
```

### 404 Not Found
```json
{
  "message": "Lot number not found"
}
```

---

## 📝 Notes

- All dates are in ISO 8601 format (UTC)
- Quantities are decimal values
- JWT tokens expire after 8 hours
- Include `Authorization: Bearer {token}` header for protected endpoints

---

**For complete API testing, use Swagger UI at:** `https://localhost:5001/swagger`
