using EmsApiSystem.BLL.Interfaces;
using EmsApiSystem.BLL.Models;
using EmsApiSystem.BLL.Model;
using EmsApiSystem.BLL.Services;
using EmsApiSystem.PL.Middleware;
using EmsApiSystem.PL.Services;
using EMSBLL.Helpers;
using EMSBLL.Interfaces;
using EMSBLL.Services;
using EMSBLL.Validators;
using EMSDAL.Context;
using EMSDAL.Interfaces;
using EMSDAL.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//=========================================
// Controllers and Standard Validation Response
//=========================================

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(x => x.Value != null &&
                            x.Value.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors
                        .Select(e =>
                            string.IsNullOrWhiteSpace(e.ErrorMessage)
                                ? "Invalid value."
                                : e.ErrorMessage)
                        .ToArray());

            var response = new ApiResponse<object>
            {
                Success = false,
                Message = "Validation failed.",
                Data = errors
            };

            return new BadRequestObjectResult(response);
        };
    });

//=========================================
// Current User Service
//=========================================

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICurrentUserService,
    CurrentUserService>();

//=========================================
// JWT Configuration
//=========================================

var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT key must be at least 32 bytes.");
}

if (string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "JWT issuer or audience is not configured.");
}

//=========================================
// JWT Authentication
//=========================================

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                RequireExpirationTime = true,
                RequireSignedTokens = true,

                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },

                ClockSkew = TimeSpan.Zero,

                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };

        // Standard JWT Error Responses
        options.Events = new JwtBearerEvents
        {
            // 401 Unauthorized
            OnChallenge = async context =>
            {
                context.HandleResponse();

                if (context.Response.HasStarted)
                {
                    return;
                }

                context.Response.StatusCode =
                    StatusCodes.Status401Unauthorized;

                context.Response.Headers["WWW-Authenticate"] =
                    "Bearer";

                var response = new ApiResponse<object>
                {
                    Success = false,
                    Message = "Authentication required. Invalid or expired token.",
                    Data = null
                };

                await context.Response.WriteAsJsonAsync(response);
            },

            // 403 Forbidden
            OnForbidden = async context =>
            {
                if (context.Response.HasStarted)
                {
                    return;
                }

                context.Response.StatusCode =
                    StatusCodes.Status403Forbidden;

                var response = new ApiResponse<object>
                {
                    Success = false,
                    Message = "You do not have permission to access this resource.",
                    Data = null
                };

                await context.Response.WriteAsJsonAsync(response);
            }
        };
    });

//=========================================
// Authorization
//=========================================

builder.Services.AddAuthorization();

//=========================================
// Database Connection
//=========================================

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"));
});

//=========================================
// OpenAPI
//=========================================

builder.Services.AddOpenApi();

//=========================================
// Email Services
//=========================================

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddScoped<IEmailService, EmailService>();

//=========================================
// Authentication
//=========================================

builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<PasswordHasher>();
builder.Services.AddScoped<IJwtService, JwtService>();

//=========================================
// Employee
//=========================================

builder.Services.AddScoped<IEmployeeRepository,
    EmployeeRepository>();

builder.Services.AddScoped<IEmployeeService,
    EmployeeService>();

//=========================================
// Department
//=========================================

builder.Services.AddScoped<IDepartmentRepository,
    DepartmentRepository>();

builder.Services.AddScoped<IDepartmentService,
    DepartmentService>();

//=========================================
// Designation
//=========================================

builder.Services.AddScoped<IDesignationRepository,
    DesignationRepository>();

builder.Services.AddScoped<IDesignationService,
    DesignationService>();

//=========================================
// Leave
//=========================================

builder.Services.AddScoped<ILeaveRepository, LeaveRepository>();
builder.Services.AddScoped<ILeaveService, LeaveService>();

//=========================================
// Attendance
//=========================================

builder.Services.AddScoped<IAttendanceRepository,
    AttendanceRepository>();

builder.Services.AddScoped<IAttendanceService,
    AttendanceService>();

//=========================================
// Payroll
//=========================================

builder.Services.AddScoped<IPayrollRepository,
    PayrollRepository>();

builder.Services.AddScoped<IPayrollService,
    PayrollService>();

//=========================================
// Dashboard
//=========================================

builder.Services.AddScoped<IDashboardRepository,
    DashboardRepository>();

builder.Services.AddScoped<IDashboardService,
    DashboardService>();

//=========================================
// Employee Documents
//=========================================

builder.Services.AddScoped<IEmployeeDocumentService,
    EmployeeDocumentService>();

builder.Services.AddScoped<IEmployeeDocumentRepository,
    EmployeeDocumentRepository>();

//=========================================
// Audit
//=========================================

builder.Services.AddScoped<IAuditRepository, AuditRepository>();
builder.Services.AddScoped<IAuditService, AuditService>();

//=========================================
// FluentValidation
//=========================================

builder.Services.AddFluentValidationAutoValidation();

builder.Services
    .AddValidatorsFromAssemblyContaining<AddEmployeeValidator>();

var app = builder.Build();

//=========================================
// HTTP Request Pipeline
//=========================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseGlobalExceptionMiddleware();

app.UseStaticFiles();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();