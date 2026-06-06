# Payroll Run Module - Full Stack .NET Application

A complete Employee Payroll Run Module built with ASP.NET Core Web API, SQL Server, Dapper, and HTML/JS.

## Table of Contents
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Database Setup](#database-setup)
- [Running the API](#running-the-api)
- [Running the Frontend](#running-the-frontend)
- [API Endpoints](#api-endpoints)
- [Assumptions & Decisions](#assumptions--decisions)
- [What Was Completed](#what-was-completed)
- [What Could Be Added Next](#what-could-be-added-next)
- [Testing](#testing)

---

## Technology Stack

| Layer | Technology |
|-------|-----------|
| Backend | ASP.NET Core 8.0 Web API |
| ORM / DB Access | Dapper + ADO.NET |
| Database | SQL Server (LocalDB or full instance) |
| Frontend | HTML5 + CSS3 + JavaScript |
| Testing | xUnit |
| Architecture | Repository + Service Pattern |

---

## Project Structure

```
PayrollModule/
├── Payroll.API/                  # ASP.NET Core Web API
│   ├── Controllers/
│   │   ├── EmployeesController.cs
│   │   └── PayrollController.cs
│   ├── Data/
│   │   └── DbConnectionFactory.cs
│   ├── Models/
│   │   ├── Employee.cs
│   │   ├── Attendance.cs
│   │   ├── PayrollRun.cs
│   │   ├── Payslip.cs
│   │   └── Department.cs
│   ├── Models/DTOs/
│   │   ├── PayrollRunRequest.cs
│   │   ├── PayrollRunResponse.cs
│   │   ├── PayslipResponse.cs
│   │   └── ApiResponse.cs
│   ├── Repositories/
│   │   ├── IEmployeeRepository.cs
│   │   ├── EmployeeRepository.cs
│   │   ├── IPayrollRepository.cs
│   │   └── PayrollRepository.cs
│   ├── Services/
│   │   ├── IEmployeeService.cs
│   │   ├── EmployeeService.cs
│   │   ├── IPayrollService.cs
│   │   └── PayrollService.cs
│   ├── appsettings.json
│   ├── Program.cs
│   └── Payroll.API.csproj
├── Payroll.Tests/                # xUnit Tests
│   └── NetPayCalculationTests.cs
├── Payroll.Web/                  # Frontend
│   ├── index.html
│   ├── css/style.css
│   └── js/app.js
├── Database/                     # SQL Scripts
│   ├── 01_CreateSchema.sql
│   ├── 02_SeedData.sql
│   └── 03_StoredProcedures.sql
└── PayrollModule.sln
```

---

## Database Setup

### Prerequisites
- SQL Server Management Studio (SSMS) 

### Step 1: Update Connection String
Open `Payroll.API/appsettings.json` and update the connection string if needed:

For a full SQL Server instance:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=PayrollDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Step 2: Run Database Scripts
1. Open SSMS and connect to your SQL Server instance.
2. Run the script:
   Database.script

### Database Schema

| Table | Purpose |
|-------|---------|
| **Departments** | Stores department master data |
| **Employees** | Employee master with basic salary |
| **Attendance** | Monthly attendance records per employee |
| **PayrollRuns** | Payroll run header (immutable once created) |
| **PayslipDetails** | Individual payslip line items per run |

---

## Running the API

### Option 1: Visual Studio
1. Open `PayrollModule.sln` in Visual Studio
2. Set `Payroll.API` as startup project
3. Swagger UI opens at `http://localhost:5000/swagger`

---

## Running the Frontend

The frontend is a static HTML page that calls the API.

### Option 1: Direct Open
Simply open `Payroll.Web/index.html` in your browser.

> Note: If using Chrome/Edge with CORS restrictions, use Option 2 instead.

### Option 2: VS Code Live Server (Recommended)
1. Install **Live Server** extension in VS Code
2. Right-click `Payroll.Web/index.html` → **Open with Live Server**
3. Opens at `http://127.0.0.1:5500` (or similar)
4. CORS is already configured in `Program.cs` for `localhost:5000` and `localhost:3000`


## API Endpoints

| Method | Endpoint | Description | Status Codes |
|--------|----------|-------------|--------------|
| `GET` | `/api/employees` | List all active employees | 200 OK |
| `POST` | `/api/payroll/run` | Trigger payroll run | 201 Created, 400 Bad Request, 409 Conflict |
| `GET` | `/api/payroll/{month}/{year}` | View payroll run results | 200 OK, 404 Not Found |
| `GET` | `/api/payroll/{runId}/slip/{employeeId}` | View individual payslip | 200 OK, 404 Not Found |

### Example: Run Payroll
```bash
curl -X POST http://localhost:5000/api/payroll/run   -H "Content-Type: application/json"   -d '{"month": 6, "year": 2026}'
```

### Example: View Payroll
```bash
curl http://localhost:5000/api/payroll/6/2026
```

---

## Assumptions & Decisions

1. **SQL Server LocalDB**: Used for ease of local development. Can be swapped to any SQL Server instance by changing the connection string.
2. **Dapper over EF Core**: Chosen per the brief's preference. Provides lightweight, high-performance data access with full SQL control.
3. **Stored Procedure for Payroll Logic**: The calculation logic lives in `usp_RunPayroll` to keep business rules close to the data and ensure transactional integrity.
4. **Immutability**: Once a payroll run is created, it cannot be edited or deleted. The `IsFinalized` flag and unique constraint on `(Year, Month)` enforce this.
5. **CORS**: Enabled for local development to allow the frontend to call the API from a different port.
6. **No Authentication**: Not required per the brief. In production, JWT or Windows Authentication would be added.
7. **Decimal Precision**: All monetary values use `DECIMAL(18,2)` and `decimal` in C# to avoid floating-point errors.
8. **Edge Cases Handled**:
   - Zero days present → Net pay can be negative (deductions still apply)
   - Missing attendance → Stored procedure returns error
   - Duplicate payroll run → Returns 409 Conflict
   - Invalid month/year → Returns 400 Bad Request

---

## What Was Completed

### Required Deliverables
- [x] Database schema with proper relationships, foreign keys, and constraints
- [x] Seed data (5 employees, 2 departments, June 2026 attendance)
- [x] Stored procedure `usp_RunPayroll(@Month, @Year)`
- [x] ASP.NET Core Web API with all 4 required endpoints
- [x] Frontend HTML/JS page to run payroll and view results
- [x] README with setup instructions

---

## Testing

### Run Unit Tests
```bash
cd Payroll.Tests
dotnet test
```

### Test Coverage
- Net pay calculation with various inputs
- Edge cases: zero working days, negative days present, days present > working days
- Full attendance scenario
- High and low salary ranges

### Manual Testing Steps
1. Run database scripts
2. Start API (`dotnet run` in `Payroll.API`)
3. Open frontend (`Payroll.Web/index.html`)
4. Select **Month: June, Year: 2026** → Click **Run Payroll**
5. View results in the table
6. Click **View Slip** on any row to see printable payslip
7. Try running again → Should get 409 Conflict

---



