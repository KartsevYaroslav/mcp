# Cassini Mission Data MCP Server - Project Plan

## 🎯 **Project Overview**

Create a Model Context Protocol (MCP) server that provides AI assistants with specialized tools and resources for analyzing Cassini mission data, specifically the master_plan.csv observation scheduling data.

## 📋 **Requirements Analysis**

### **Core Capabilities Needed:**

1. **Data Access & Querying**
   - Query observations by team/instrument (CAPS, ISS, MIMI, etc.)
   - Filter by date ranges, targets (Saturn, rings, Earth)
   - Search by observation type (Prime, Non-SPASS, SPASS Rider)
   - Find overlapping or sequential observations

2. **Data Analysis Tools**
   - Team workload analysis (observation counts, time distribution)
   - Target coverage analysis (what was observed when)
   - Mission timeline insights (observation patterns over time)
   - Data quality validation (CSV format checking)

3. **Mission Domain Knowledge**
   - Instrument capabilities and purposes
   - Target categorization (planets, rings, calibration)
   - Observation type meanings and priorities
   - Time format parsing (mission day formats)

## 🏗️ **MCP Server Architecture**

### **MCP API Endpoints** (RESTful Web API):
```
├── GET /api/observations          # Query observations with filters
├── GET /api/observations/{id}     # Get specific observation
├── GET /api/teams                 # List teams/instruments
├── GET /api/teams/{team}/stats    # Team workload analysis
├── GET /api/targets               # Available targets
├── GET /api/targets/{target}/obs  # Observations for target
├── POST /api/analysis/timeline    # Mission timeline analysis
├── POST /api/analysis/coverage    # Coverage gap analysis
├── POST /api/validation/csv       # Validate CSV data
└── GET /api/health                # Health check endpoint
```

### **MCP Resources** (AI-accessible data):
```
├── mission_data/observations  # Full observation dataset
├── mission_data/teams         # Instrument/team info
├── mission_data/targets       # Target catalog
├── mission_data/timeline      # Mission chronology
└── mission_data/statistics    # Pre-computed metrics
```

### **MCP Prompts** (Domain templates):
```
├── observation_analysis       # Analyze observation patterns
├── mission_planning          # Planning assistance
├── data_quality_review       # Data validation prompts
├── team_coordination         # Multi-instrument analysis
└── target_prioritization     # Scientific priority analysis
```

## 🛠️ **Technical Stack**

- **Language**: C# with .NET 9 for robust type safety and performance
- **Framework**: ASP.NET Core Web API for RESTful MCP endpoints
- **Database**: SQLite with Entity Framework Core for data access
- **Data Processing**: CsvHelper for robust CSV parsing and validation
- **Validation**: FluentValidation for comprehensive input validation
- **Testing**: xUnit with comprehensive test coverage
- **Documentation**: Swagger/OpenAPI for API documentation
- **Logging**: Serilog for structured logging

## 📁 **Project Structure**
```
cassini/                    # Existing C# Web API project
├── Controllers/            # API Controllers (to be created)
│   ├── ObservationsController.cs
│   ├── TeamsController.cs
│   ├── TargetsController.cs
│   └── AnalysisController.cs
├── Models/                 # Entity Framework models (to be created)
│   ├── Observation.cs
│   ├── Team.cs
│   └── Target.cs
├── Data/                   # Data layer (to be created)
│   ├── CassiniDbContext.cs
│   ├── Repositories/
│   └── Services/
├── DTOs/                   # Data Transfer Objects (to be created)
├── Validators/             # FluentValidation validators (to be created)
├── Services/               # Business logic services (to be created)
├── Middleware/             # Custom middleware (to be created)
├── Configuration/          # App configuration (to be created)
├── Properties/             # Existing - launch settings
│   └── launchSettings.json
├── bin/                    # Existing - build output
├── obj/                    # Existing - build artifacts
├── Program.cs              # Existing - application entry point
├── appsettings.json        # Existing - app configuration
├── appsettings.Development.json  # Existing - dev configuration
├── cassini.csproj          # Existing - project file
└── cassini.http            # Existing - HTTP test file
```

## 🚀 **Development Phases**

### **Phase 0: Planning** (Completed ✅)
- Step 1: Analyze project requirements and define core capabilities
- Step 2: Design MCP server architecture and technical approach

### **Phase 1: Foundation** (Days 1-2)

#### **Setup & Dependencies** (Steps 3-6)
- Step 3: Add Entity Framework Core packages (Sqlite, Design, Tools)
- Step 4: Add data processing packages (CsvHelper, FluentValidation)
- Step 5: Add logging packages (Serilog.AspNetCore, Sinks)
- Step 6: Create project folder structure (Controllers, Models, Data, DTOs, Services, Validators)

#### **Data Layer Implementation** (Steps 7-11)
- Step 7: Create Entity Framework models (Observation, Team, Target, SpassType)
- Step 8: Create CassiniDbContext with DbSet properties and configure relationships
- Step 9: Create and run EF migration to generate SQLite database schema
- Step 10: Implement CSV import service using CsvHelper to populate database
- Step 11: Add CSV validation and error handling for import process

#### **Infrastructure** (Step 12)
- Step 12: Configure Serilog logging in Program.cs and appsettings.json

### **Phase 2: Core APIs** (Days 3-4)
- Implement primary API controllers for querying observations
- Add team/instrument analysis endpoints
- Create target and timeline analysis APIs
- Comprehensive input validation with FluentValidation

### **Phase 3: Advanced Features** (Days 5-6)
- Implement advanced analysis endpoints and services
- Add Swagger/OpenAPI documentation
- Create background services for data processing
- Performance optimization and caching

### **Phase 4: Polish & Deploy** (Days 7-8)
- Comprehensive testing and documentation
- Error handling and edge case coverage
- Deployment configuration
- Usage examples and tutorials

## 🎯 **Success Criteria**

✅ **Functional Requirements:**
- AI can query any aspect of the mission data efficiently
- Handles CSV parsing issues gracefully
- Provides meaningful mission domain insights
- Supports complex multi-dimensional analysis

✅ **Technical Requirements:**
- Fast response times (< 100ms for simple queries)
- Robust error handling and validation
- Comprehensive test coverage (>90%)
- Clear documentation and examples

✅ **User Experience:**
- Intuitive tool names and parameters
- Helpful error messages and suggestions
- Rich domain context in responses
- Seamless integration with AI assistants

## 📝 **Next Steps**

1. **Immediate**: Add required NuGet packages to existing cassini project
2. **Priority**: Create folder structure and implement data layer with Entity Framework
3. **Core**: Build essential API controllers for observation querying
4. **Enhancement**: Add advanced analysis and domain-specific features

---

*This plan creates a specialized MCP server that transforms your Cassini mission data into a powerful AI-accessible resource for space mission analysis and planning.*