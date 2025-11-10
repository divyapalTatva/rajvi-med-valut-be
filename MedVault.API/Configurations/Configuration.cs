using System.Text;
using MedVault.API.Middlewares;
using MedVault.Application.Interfaces;
using MedVault.Application.Services;
using MedVault.Domain.Models;
using MedVault.Infrastructure.Interfaces;
using MedVault.Infrastructure.Repositories;
using MedVault.Shared.Constants;
using MedVault.Shared.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace MedVault.API.Configurations
{
    public static class Configuration
    {
        public static void ConnectDatabase(this IServiceCollection services,
        IConfiguration config)
        {
            services.AddDbContext<MedVaultContext>(options =>
            {
                options.UseNpgsql(config.GetConnectionString("DefaultConnection"));
                options.EnableSensitiveDataLogging();
            });
        }

        public static void RegisterRepository(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ICommonRepository, CommonRepository>();
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IDoctorRepository,DoctorRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
        }

        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<ICommonService,CommonService>();
            services.AddScoped<IPatientService,PatientService>();
            services.AddScoped<IDoctorService,DoctorService>();
            services.AddScoped<IAuthenticationService,AuthenticationService>();
            services.AddScoped<AuthenticationHelper>();
        }

        public static void RegisterMiddleWares(this IServiceCollection services)
        {
            services.AddTransient<ExceptionMiddleware>();
        }

        public static void AddSwager(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "MedVault API",
                    Version = "v1",
                    Description = "API documentation for MedVault system"
                });

                // 🔑 Add JWT Bearer definition
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your valid JWT token.\n\nExample: **Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...**"
                });

                // 🔒 Require Bearer token for all operations
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                        new string[] { }
                    }
                });
            });
        }

        public static void AddCustomAuthentication(this WebApplicationBuilder builder)
        {
            var key = builder.Configuration[SystemConstants.JWT_AUTHKEY] ?? string.Empty;

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    ValidateAudience = false,
                    ValidateIssuer = false,
                    ClockSkew = TimeSpan.Zero
                };
            });
        }
    }
}
