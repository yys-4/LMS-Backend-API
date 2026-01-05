# LMS Backend API

A comprehensive RESTful API for a Learning Management System built with ASP.NET Core 8, Entity Framework Core, and SQL Server.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927?logo=microsoftsqlserver)
![License](https://img.shields.io/badge/License-MIT-green)

## 🚀 Features

- **JWT Authentication** - Secure token-based authentication with configurable expiration
- **Role-Based Authorization** - Admin, Instructor, and Student roles with granular permissions
- **Course Management** - Full CRUD operations for courses, modules, and lessons
- **Student Enrollments** - Enroll in courses with double-booking prevention
- **Global Exception Handling** - Consistent error responses with environment-aware details
- **Swagger/OpenAPI Documentation** - Interactive API documentation with XML comments

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server) (or Docker)
- [Entity Framework Core Tools](https://docs.microsoft.com/ef/core/cli/dotnet)

## 🛠️ Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd LmsBackend
```

### 2. Configure the Database

Copy the example configuration file and update with your settings:

```bash
cp appsettings.Example.json appsettings.json
```

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=LmsDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyForJwtTokenGeneration2024!@#$%",
    "Issuer": "LmsBackend",
    "Audience": "LmsBackendUsers",
    "ExpirationInMinutes": 60
  }
}
```

### 3. Run SQL Server (Docker)

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

### 4. Apply Migrations

```bash
dotnet ef database update
```

### 5. Run the Application

```bash
dotnet run
```

Or with hot reload:

```bash
dotnet watch run
```

### 6. Access Swagger UI

Open your browser and navigate to: **http://localhost:5073/swagger**

## 📁 Project Structure

```
LmsBackend/
├── Controllers/          # API Controllers
│   ├── AuthController.cs        # Authentication (Register, Login)
│   ├── CoursesController.cs     # Course CRUD
│   ├── ModulesController.cs     # Module CRUD
│   ├── LessonsController.cs     # Lesson CRUD
│   ├── EnrollmentsController.cs # Student enrollments
│   └── ErrorController.cs       # Error testing endpoints
├── Data/
│   ├── AppDbContext.cs          # EF Core DbContext
│   └── DbSeeder.cs              # Role & admin seeding
├── Dtos/                 # Data Transfer Objects
│   ├── Auth/                    # Auth DTOs
│   ├── CourseDto.cs
│   ├── ModuleDto.cs
│   ├── CreateCourseDto.cs
│   └── ...
├── Middleware/
│   └── ExceptionMiddleware.cs   # Global exception handler
├── Models/               # Entity Models
│   ├── User.cs                  # Identity user
│   ├── Course.cs
│   ├── Module.cs
│   ├── Lesson.cs
│   └── Enrollment.cs
├── Repositories/         # Repository Pattern
│   ├── ICourseRepository.cs
│   ├── CourseRepository.cs
│   └── ...
├── Services/
│   ├── ITokenService.cs
│   └── TokenService.cs          # JWT generation
├── Migrations/           # EF Core Migrations
├── Program.cs            # Application entry point
└── appsettings.json      # Configuration
```

## 🔐 Authentication

### Register a New User

```bash
POST /api/auth/register
Content-Type: application/json

{
  "email": "student@example.com",
  "password": "SecureP@ss123!",
  "fullName": "John Doe",
  "role": "Student"
}
```

**Available Roles:** `Admin`, `Instructor`, `Student`

### Login

```bash
POST /api/auth/login
Content-Type: application/json

{
  "email": "student@example.com",
  "password": "SecureP@ss123!"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiration": "2026-01-05T11:00:00Z",
  "fullName": "John Doe",
  "email": "student@example.com",
  "roles": ["Student"]
}
```

### Using the Token

Add the token to the `Authorization` header:

```
Authorization: Bearer <your-jwt-token>
```

## 📚 API Endpoints

### Authentication
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/auth/register` | Register new user | ❌ |
| POST | `/api/auth/login` | Login and get JWT | ❌ |
| GET | `/api/auth/me` | Get current user info | ✅ |

### Courses
| Method | Endpoint | Description | Auth | Roles |
|--------|----------|-------------|------|-------|
| GET | `/api/courses` | Get all courses | ❌ | - |
| GET | `/api/courses/{id}` | Get course by ID | ❌ | - |
| POST | `/api/courses` | Create course | ✅ | Admin, Instructor |
| PUT | `/api/courses/{id}` | Update course | ✅ | Admin, Instructor |
| DELETE | `/api/courses/{id}` | Delete course | ✅ | Admin, Instructor |

### Modules
| Method | Endpoint | Description | Auth | Roles |
|--------|----------|-------------|------|-------|
| GET | `/api/modules` | Get all modules | ❌ | - |
| GET | `/api/modules/{id}` | Get module by ID | ❌ | - |
| GET | `/api/modules/course/{courseId}` | Get modules by course | ❌ | - |
| POST | `/api/modules` | Create module | ✅ | Admin, Instructor |
| PUT | `/api/modules/{id}` | Update module | ✅ | Admin, Instructor |
| DELETE | `/api/modules/{id}` | Delete module | ✅ | Admin, Instructor |

### Lessons
| Method | Endpoint | Description | Auth | Roles |
|--------|----------|-------------|------|-------|
| GET | `/api/lessons` | Get all lessons | ❌ | - |
| GET | `/api/lessons/{id}` | Get lesson by ID | ❌ | - |
| GET | `/api/lessons/module/{moduleId}` | Get lessons by module | ❌ | - |
| POST | `/api/lessons` | Create lesson | ✅ | Admin, Instructor |
| PUT | `/api/lessons/{id}` | Update lesson | ✅ | Admin, Instructor |
| DELETE | `/api/lessons/{id}` | Delete lesson | ✅ | Admin, Instructor |

### Enrollments
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/enrollments/{courseId}` | Enroll in course | ✅ |
| GET | `/api/enrollments/my-courses` | Get enrolled courses | ✅ |
| GET | `/api/enrollments/my-enrollments` | Get enrollments with dates | ✅ |
| DELETE | `/api/enrollments/{courseId}` | Unenroll from course | ✅ |

## 👥 Default Admin User

On startup, the application seeds a default admin user:

- **Email:** `admin@lms.com`
- **Password:** `Admin@123!`
- **Role:** Admin

> ⚠️ **Important:** Change these credentials in production!

## 🧪 Testing

### Test Error Handling

```bash
# Test 500 Internal Server Error
curl http://localhost:5073/api/error/test

# Test 400 Bad Request
curl http://localhost:5073/api/error/test/null

# Test 404 Not Found
curl http://localhost:5073/api/error/test/notfound
```

## 🔧 Configuration

### Password Requirements

Configured in `Program.cs`:
- Minimum 8 characters
- Requires uppercase letter
- Requires lowercase letter
- Requires digit
- Requires special character

### JWT Settings

| Setting | Description | Default |
|---------|-------------|---------|
| `Key` | Secret key for signing (min 32 chars) | - |
| `Issuer` | Token issuer | LmsBackend |
| `Audience` | Token audience | LmsBackendUsers |
| `ExpirationInMinutes` | Token validity | 60 |

## 📦 NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.11 | SQL Server provider |
| Microsoft.EntityFrameworkCore.Tools | 8.0.11 | EF Core CLI tools |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.11 | Identity with EF Core |
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.11 | JWT authentication |
| Swashbuckle.AspNetCore | 6.5.0 | Swagger/OpenAPI |

## 🚀 Deployment

### Environment Variables

For production, use environment variables instead of `appsettings.json`:

```bash
export ConnectionStrings__DefaultConnection="your-connection-string"
export Jwt__Key="your-secret-key"
```

### Production Checklist

- [ ] Change default admin credentials
- [ ] Use strong JWT secret key (32+ characters)
- [ ] Set `RequireHttpsMetadata = true` for JWT
- [ ] Remove/disable `ErrorController` test endpoints
- [ ] Use environment variables for secrets
- [ ] Enable HTTPS

## 📄 License

This project is licensed under the MIT License.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

Built with ❤️ using ASP.NET Core 8
