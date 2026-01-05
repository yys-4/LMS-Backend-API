using System.Text;
using LmsBackend.Data;
using LmsBackend.Middleware;
using LmsBackend.Models;
using LmsBackend.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// SERVICE REGISTRATION
// ============================================================

// Database: SQL Server with EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity: Configure password policies and lockout for security compliance
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    // Password policy: Enforce strong passwords
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;

    // Lockout: Protect against brute-force attacks
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // Unique email constraint
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// JWT: Configure Bearer authentication for API security
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key missing in configuration.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer missing in configuration.");
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience missing in configuration.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false; // TODO: Enable in production
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero // Strict expiration - no grace period
    };
});

// Repository Pattern: Decouple data access from business logic
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<IModuleRepository, ModuleRepository>();
builder.Services.AddScoped<ILessonRepository, LessonRepository>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();

// Application Services
builder.Services.AddScoped<LmsBackend.Services.ITokenService, LmsBackend.Services.TokenService>();

builder.Services.AddControllers();

// Swagger: API documentation with JWT auth support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "LMS Backend API",
        Version = "v1.0.0",
        Description = @"
## Learning Management System RESTful API

A comprehensive backend API for managing online courses, modules, lessons, and student enrollments.

### Features
- 🔐 **JWT Authentication** - Secure token-based authentication
- 👥 **Role-Based Authorization** - Admin, Instructor, and Student roles
- 📚 **Course Management** - Full CRUD operations for courses
- 📖 **Module & Lesson Management** - Hierarchical content structure
- 🎓 **Student Enrollments** - Enroll in courses and track progress

### Authentication
Use the **Authorize** button to add your JWT token. Format: `Bearer <your-token>`
",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "LMS Support",
            Email = "support@lms.com"
        },
        License = new Microsoft.OpenApi.Models.OpenApiLicense
        {
            Name = "MIT License"
        }
    });

    // XML comments: Enrich Swagger with code documentation
    var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    // JWT auth button in Swagger UI
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token obtained from the /api/auth/login endpoint.\n\nExample: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ============================================================
// DATABASE SEEDING
// ============================================================

// Seed roles and default admin on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await LmsBackend.Data.DbSeeder.SeedRolesAsync(services);
    await LmsBackend.Data.DbSeeder.SeedDefaultAdminAsync(services); // TODO: Remove in production
}

// ============================================================
// MIDDLEWARE PIPELINE
// ============================================================

// Exception handler: Catch-all for unhandled errors (must be first)
app.UseGlobalExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Auth pipeline: Authentication → Authorization (order matters!)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
