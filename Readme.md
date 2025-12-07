# 📦 What's Included:

1. **Models** - All your entities with proper relationships and data annotations
2. **DbContext** - Complete EF Core configuration with proper table mappings
3. **Program.cs** - Application startup with CORS, Swagger, and database configuration
4. **Controllers** - Full CRUD API endpoints for all entities
5. **Configuration** - Connection string setup for MSSQL

## 🚀 Setup Instructions:

### 1. **Create a new ASP.NET Core Web API project:**
```bash
dotnet new webapi -n EventManagement
cd EventManagement
```

### 2. **Install required NuGet packages:**
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package AutoMapper
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add package FluentValidation.AspNetCore 
dotnet add package Swashbuckle.AspNetCore 
dotnet add package NSwag.AspNetCore
```

### 3. **Update your connection string** in `appsettings.json` with your actual MSSQL credentials

### 4. **Create and run migrations:**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. **Run the application:**
```bash
dotnet run
```

## 🎯 API Endpoints:

- **Users**: `/api/users`
- **Events**: `/api/events`
- **Registrations**: `/api/registrations`
- **Payments**: `/api/payments`
- **Feedbacks**: `/api/feedbacks`

All controllers support standard CRUD operations (GET, POST, PUT, DELETE).

## 📝 Notes:

- The database uses snake_case naming to match your diagram
- All timestamps are automatically managed
- Relationships are properly configured with foreign keys
- Swagger UI is available at `/swagger` when running in development mode


# EventManagement Project Structure

```
EventManagement/
│
├── Controllers/
│   ├── EventsController.cs
│   ├── UsersController.cs
│   ├── RegistrationsController.cs
│   ├── PaymentsController.cs
│   └── FeedbacksController.cs
│
├── Models/
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── Event.cs
│   │   ├── Registration.cs
│   │   ├── Payment.cs
│   │   └── Feedback.cs
│   │
│   └── DTOs/
│       ├── User/
│       │   ├── CreateUserDto.cs
│       │   ├── UpdateUserDto.cs
│       │   ├── UserDto.cs
│       │   └── LoginDto.cs
│       │
│       ├── Event/
│       │   ├── CreateEventDto.cs
│       │   ├── UpdateEventDto.cs
│       │   └── EventDto.cs
│       │
│       ├── Registration/
│       │   ├── CreateRegistrationDto.cs
│       │   ├── UpdateRegistrationDto.cs
│       │   └── RegistrationDto.cs
│       │
│       ├── Payment/
│       │   ├── CreatePaymentDto.cs
│       │   └── PaymentDto.cs
│       │
│       └── Feedback/
│           ├── CreateFeedbackDto.cs
│           └── FeedbackDto.cs
│
├── Data/
│   ├── ApplicationDbContext.cs
│   └── Migrations/
│       └── (auto-generated migration files)
│
├── Services/
│   ├── Interfaces/
│   │   ├── IUserService.cs
│   │   ├── IEventService.cs
│   │   ├── IRegistrationService.cs
│   │   ├── IPaymentService.cs
│   │   └── IFeedbackService.cs
│   │
│   └── Implementations/
│       ├── UserService.cs
│       ├── EventService.cs
│       ├── RegistrationService.cs
│       ├── PaymentService.cs
│       └── FeedbackService.cs
│
├── Repositories/
│   ├── Interfaces/
│   │   ├── IRepository.cs
│   │   ├── IUserRepository.cs
│   │   ├── IEventRepository.cs
│   │   ├── IRegistrationRepository.cs
│   │   ├── IPaymentRepository.cs
│   │   └── IFeedbackRepository.cs
│   │
│   └── Implementations/
│       ├── Repository.cs (Generic Repository)
│       ├── UserRepository.cs
│       ├── EventRepository.cs
│       ├── RegistrationRepository.cs
│       ├── PaymentRepository.cs
│       └── FeedbackRepository.cs
│
├── Middleware/
│   ├── ExceptionHandlingMiddleware.cs
│   └── ValidationMiddleware.cs
│
├── Helpers/
│   ├── AutoMapperProfile.cs
│   ├── PasswordHelper.cs
│   └── JwtHelper.cs
│
├── Validators/
│   ├── CreateUserValidator.cs
│   ├── CreateEventValidator.cs
│   └── (other FluentValidation validators)
│
├── Extensions/
│   ├── ServiceCollectionExtensions.cs
│   └── ApplicationBuilderExtensions.cs
│
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── EventManagement.csproj
```

## 📁 Folder Purposes:

### **Controllers/**
- Handle HTTP requests and responses
- Thin layer that delegates to services
- No business logic here

### **Models/Entities/**
- Database entities (tables)
- These are your domain models
- Map directly to database tables

### **Models/DTOs/**
- Data Transfer Objects
- Used for API requests/responses
- Separate from entities to avoid over-posting
- Organized by entity type

### **Data/**
- DbContext and database configuration
- Migrations folder (auto-generated)

### **Services/**
- Business logic layer
- Orchestrates operations
- Uses repositories for data access

### **Repositories/**
- Data access layer
- Direct interaction with DbContext
- CRUD operations and queries

### **Middleware/**
- Custom middleware (error handling, logging, etc.)

### **Helpers/**
- Utility classes
- AutoMapper profiles
- JWT/authentication helpers

### **Validators/**
- FluentValidation validators for DTOs

### **Extensions/**
- Extension methods for IServiceCollection
- Keeps Program.cs clean

## 🎯 Why This Structure?

- **Separation of Concerns**: Each layer has a specific responsibility
- **Testability**: Easy to unit test each layer independently
- **Maintainability**: Easy to find and modify code
- **Scalability**: Can grow without becoming messy
- **Best Practices**: Follows SOLID principles and clean architecture