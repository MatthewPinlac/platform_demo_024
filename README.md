# Platform Demo 024

## Task Description

**Share a link to a new GitHub repository with recruiting@logicimtech.com.**

- **GitHub repository name**: platform_demo_024
- **The GitHub repository will contain**: a single .NET solution and a readme.md file

### .NET Solution Requirements

**Solution Name**: PlatformDemo

The solution contains 2 projects:
1. .NET 8 Class Library
2. ASP.NET Core 8 Web App

#### .NET 8 Class Library

- One Entity Framework DbContext using a localdb, including:
  - A set of ServicePlans
  - A set of Timesheets

**ServicePlan class**:
- ServicePlan Id
- Date of purchase

**Timesheet class**:
- Timesheet Id
- Related service plan
- Date and time of start
- Date and time of end
- Description

**Relationship**: A service plan can have 0 or more timesheets associated with it.

#### ASP.NET Core 8 Web App

- Reference the class library
- Build a page that shows the list of service plans along with:
  - Date of purchase
  - Number of timesheets
- Each service plan must show on a single line, even if it does not have related timesheets
- Seed sample data (10-15 service plans, 0-5 timesheets per service plan)

---

## Setup Instructions

### Prerequisites

- .NET 8 SDK ([Download here](https://dotnet.microsoft.com/download/dotnet/8.0))
- Visual Studio 2022 or VS Code
- SQL Server LocalDB (included with Visual Studio)

### Running the Application

1. **Clone the repository**:
   ```bash
   git clone https://github.com/YOUR_USERNAME/platform_demo_024.git
   cd platform_demo_024
   ```

2. **Restore dependencies**:
   ```bash
   dotnet restore
   ```

3. **Apply database migrations**:
   ```bash
   cd PlatformDemo.Web
   dotnet ef database update
   ```

4. **Run the application**:
   ```bash
   dotnet run
   ```

5. **Access the application**:
   - Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000`

### Database Management

The application uses SQL Server LocalDB. To view/manage the database:

- **Connection String**: `Server=(localdb)\\mssqllocaldb;Database=PlatformDemoDB;Trusted_Connection=True;`
- **View in Visual Studio**: SQL Server Object Explorer
- **View in VS Code**: Use the SQL Server extension

### Project Structure

```
platform_demo_024/
├── PlatformDemo.sln
├── PlatformDemo.Data/              # Class Library
│   ├── Data/
│   │   └── ApplicationDbContext.cs
│   ├── Models/
│   │   ├── ServicePlan.cs
│   │   └── Timesheet.cs
│   └── PlatformDemo.Data.csproj
├── PlatformDemo.Web/               # ASP.NET Core Web App
│   ├── Controllers/
│   ├── Views/
│   ├── wwwroot/
│   ├── Program.cs
│   └── PlatformDemo.Web.csproj
└── README.md
```

---

## Features & Enhancements

Beyond the basic requirements, this solution includes:

### Enhanced Features:
1. **Responsive Design**: Mobile-friendly interface using Bootstrap 5
2. **Search & Filter**: Real-time search for service plans
3. **Sorting**: Click column headers to sort the data
4. **Visual Analytics**: 
   - Chart showing timesheet distribution
   - Statistics dashboard
5. **Export Functionality**: Export data to CSV
6. **Enhanced UI/UX**:
   - Progress bars showing timesheet activity
   - Color-coded status indicators
   - Tooltips and hover effects

### Technical Enhancements:
1. **Repository Pattern**: Clean architecture with repository abstraction
2. **Async Operations**: All database operations are asynchronous
3. **Comprehensive Error Handling**: Try-catch blocks with user-friendly messages
4. **Seed Data**: Realistic sample data with varied scenarios
5. **Validation**: Data annotations and custom validation
6. **Logging**: Structured logging using ILogger

---

## Development Notes

### Design Decisions

1. **LocalDB Choice**: Using LocalDB for simplicity in development/evaluation. Production would use SQL Server or Azure SQL.

2. **EF Core Navigation**: Configured bi-directional navigation between ServicePlan and Timesheet for flexibility.

3. **Data Seeding**: Implemented in `OnModelCreating` to ensure consistent sample data across environments.

4. **Single vs Multiple Timesheets Display**: Chose to show aggregated count on main page with drill-down capability for better UX.

### Known Limitations

- LocalDB requires Windows (for cross-platform development, switch to SQLite or containerized SQL Server)
- Sample data is regenerated on each migration reset

---

## Key Features Implemented

### Required Features 
1. .NET 8 Class Library with Entity Framework DbContext
2. ServicePlan entity (Id, DateOfPurchase)
3. Timesheet entity (Id, ServicePlanId, Start, End, Description)
4. One-to-many relationship (ServicePlan → Timesheets)
5. ASP.NET Core 8 Web App
6. Page showing all service plans with purchase date and timesheet count
7. Each plan shows on single line (even with 0 timesheets)
8. Seeded data: 12 service plans with 0-5 timesheets each
9. Comprehensive code comments

### Enhanced Features

#### Visual Enhancements:
- **Modern UI Design**: Bootstrap 5 with custom styling
- **Responsive Layout**: Mobile-friendly interface
- **Color-Coded Badges**: Status indicators for activity levels
- **Progress Bars**: Visual representation of hours worked
- **Charts**: Interactive visualizations using Chart.js
- **Statistics Dashboard**: Key metrics at a glance
- **Timeline View**: Visual timeline of timesheet activities
- **Icons**: Bootstrap Icons throughout

#### Functional Enhancements:
- **Search**: Real-time filtering by plan name or type
- **Sorting**: Click column headers to sort data
- **Drill-Down Details**: Detailed view with all timesheets
- **CSV Export**: Download data for external analysis
- **JSON API**: Statistics endpoint for dynamic data
- **Error Handling**: Comprehensive try-catch with logging
- **Activity Tracking**: Auto-calculated activity status
- **Relative Time Display**: "2 days ago" instead of raw dates

#### Technical Enhancements:
- **Async/Await**: All database operations are asynchronous
- **Repository Pattern**: Clean architecture preparation
- **View Models**: Separation of concerns (domain vs presentation)
- **Computed Properties**: Total hours, activity status
- **Performance**: AsNoTracking for read-only queries
- **Logging**: ILogger integration
- **Resilience**: Retry on failure for SQL connections
- **Validation**: Data annotations on models

## Troubleshooting

### Issue: LocalDB not found
**Solution**:
```bash
# Install SQL Server Express LocalDB
# Download from: https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb
```

### Issue: Migration errors
**Solution**:
```bash
# Delete existing database and recreate
cd PlatformDemo.Web
dotnet ef database drop
dotnet ef database update
```

### Issue: Build errors
**Solution**:
```bash
# Clean and rebuild
dotnet clean
dotnet build
```

## Design Decisions Explained

### 1. Why LocalDB?
LocalDB is perfect for development and evaluation - it's lightweight, requires no separate installation, and works seamlessly with Entity Framework. For production, this would be migrated to SQL Server or Azure SQL.

### 2. Why additional properties (PlanName, PlanType, IsActive)?
While the requirements only specified Id and DateOfPurchase, adding these makes the application more realistic and demonstrates understanding of real-world scenarios. All added properties are clearly documented as enhancements.

### 3. Why View Models?
Separating domain models (entities) from presentation models (view models) follows best practices and makes the code more maintainable. The view models include computed properties that don't belong in the database.

### 4. Why seed in OnModelCreating vs separate seeder?
For a demo project, seeding in OnModelCreating ensures data is always consistent and available. Production apps would use migrations or separate seeding logic.

### 5. Why async/await everywhere?
Modern .NET best practice - all I/O operations (database, file, network) should be asynchronous to improve scalability and responsiveness.

## Contact

For questions or clarification about this implementation
**Email**: mpinlac8@gmail.com

---

**Note**: This is a demonstration project created for evaluation purposes.
All code is original and follows .NET best practices and SOLID principles.
