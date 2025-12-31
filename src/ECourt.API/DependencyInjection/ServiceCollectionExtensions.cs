using ECourt.Infrastructure.DependencyInjection;
using FluentValidation;

using Microsoft.OpenApi;


namespace ECourt.API.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddPresentation(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Controllers
            services.AddControllers();

            // API Explorer
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "ECourt API",
                    Version = "v1"
                });

                // 🔐 Define JWT Bearer
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter JWT token like: Bearer {your-token}"
                });

                // 🔑 SECURITY REQUIREMENT — MUST USE *Reference*
                c.AddSecurityRequirement(document =>
                   new OpenApiSecurityRequirement
                   {
                        {
                            new OpenApiSecuritySchemeReference(
                                referenceId: "Bearer",
                                hostDocument: document,
                                externalResource: null
                            ),
                            new List<string>()
                        }
                   });
            });




            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
            });

            // MediatR (scan Application assembly)
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(
                    typeof(ECourt.Application.AssemblyReference).Assembly));

            // FluentValidation (scan Application assembly)
            services.AddValidatorsFromAssembly(
                typeof(ECourt.Application.AssemblyReference).Assembly);

            // Infrastructure
            services.AddInfrastructure(configuration);

            // Health checks
            services.AddHealthChecks()
                .AddDbContextCheck<ApplicationDbContext>();

            return services;
        }
    }
}
