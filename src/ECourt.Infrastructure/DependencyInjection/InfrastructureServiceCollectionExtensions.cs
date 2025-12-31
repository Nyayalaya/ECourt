using ECourt.Application.Common;
using ECourt.Domain.Repositories;
using ECourt.Domain.Services;
using ECourt.Infrastructure.Identity;
using ECourt.Infrastructure.Persistence;
using ECourt.Infrastructure.Persistence.Repositories;
using ECourt.Infrastructure.Persistence.Seeders;
using ECourt.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ECourt.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddHttpContextAccessor();
            // 🔹 Database
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

            // 🔐 IDENTITY (REQUIRED)
            services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // 🔑 Seeder registrations
            services.AddScoped<IDatabaseSeeder, RoleSeeder>();
            services.AddScoped<IDatabaseSeeder, PermissionSeeder>();
            services.AddScoped<IDatabaseSeeder, SystemUserSeeder>();
            services.AddScoped<DatabaseSeeder>();

            // JWT Authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["Jwt:Key"])
                    ),
                    ClockSkew = TimeSpan.Zero
                };
            });

            // Authentication Services
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<IUserProfileRepository, UserProfileRepository>();
            services.AddScoped<IJwtTokenGenerator, JwtTokenGeneratorService>();

            // 🔹 Application Repositories
            services.AddScoped<IMasterTypeRepository, MasterTypeRepository>();
            services.AddScoped<IMasterAttributeDefinitionRepository, MasterAttributeDefinitionRepository>();
            services.AddScoped<IMasterValueRepository, MasterValueRepository>();
            services.AddScoped<IMasterTypeValidationService, MasterTypeValidationService>();

            // 🔹 Domain / Application Services
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IDateTime, DateTimeService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

           

            // MediatR Pipeline Behaviors
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnitOfWorkBehavior<,>));
            // 🔥 ONE-TIME pipeline registration
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            return services;
        }
    }
}
