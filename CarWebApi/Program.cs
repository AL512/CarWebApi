using CarWebApi;
using CarWebApi.Auth;
using CarWebApi.Behaviors;
using CarWebApi.CQRS.Queries.Cars;
using CarWebApi.Infrastructure;
using CarWebApi.Mappings;
using CarWebApi.Meddleware;
using CarWebApi.Telemetry;
using System.Reflection;
using System.Runtime.InteropServices;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using NLog;
using NLog.Web;

namespace CarWebApi;

public class Program
{
    public static async Task Main(string[] args)
    {

        var logger = GetLogger();

        try
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Logging.ClearProviders();
            builder.Host.UseNLog();

            builder.Configuration.AddEnvironmentVariables();
            builder.AddCatalogOpenTelemetry();

            builder.WebHost.ConfigureKestrel(options => { });
            builder.Services.AddControllers();

            builder.Services.AddInfrastructure();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.IgnoreObsoleteActions();
                options.MapType<TimeSpan>(() => new OpenApiSchema
                {
                    Type = "string",
                    Example = new OpenApiString("00:00:00")
                });
                
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "CarWebApi API",
                    Version = "v1",
                    Description = "API для управления каталогом автомобилей",
                    Contact = new OpenApiContact { Name = "Александр Б.", Email = "AL512@mail.ru" },
                    License = new OpenApiLicense { Name = "MIT License" }
                });
                
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "JWT HS256 из GET /auth/token. Вставьте токен без слова Bearer."
                });
                options.OperationFilter<AnonymousSecurityOperationFilter>();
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
                        new List<string>()
                    }
                });
            });

            builder.Services.AddCatalogJwtBearer(builder.Configuration);

            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(GetCarListQuery).Assembly);
            });
            builder.Services.AddValidatorsFromAssembly(typeof(GetCarListQuery).Assembly);
            builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new AssemblyMappingProfile(typeof(AssemblyMappingProfile).Assembly));
            });

            var app = builder.Build();

            app.Use(async (context, next) =>
            {
                logger.Info($"Request: {context.Request.Method} {context.Request.Path}");
                await next();
                logger.Info($"Response: {context.Response.StatusCode}");
            });

            app.UseCustomExceptionHandler();

            using (var scope = app.Services.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;
                try
                {
                    serviceProvider.ApplyDatabase(app.Configuration);
                }
                catch (Exception ex)
                {
                    logger.Fatal(ex, "Database migration failed");
                    throw;
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            if (!app.Environment.IsEnvironment("Testing"))
            {
                app.UseWhen(
                    context => !context.Request.Path.StartsWithSegments("/health")
                        && !context.Request.Path.StartsWithSegments("/auth"),
                    branch => branch.UseHttpsRedirection());
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = _ => false
            });
            app.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("ready")
            });
            app.MapGet("/", () => Results.Redirect("/swagger/index.html"));
            if (app.Environment.IsDevelopment())
            {
                app.MapGet("/auth/token", (CatalogJwtOptions jwt) =>
                        Results.Text(DemoJwt.Create(jwt.SigningKey, jwt.Lifetime), "text/plain"))
                    .AllowAnonymous()
                    .WithName("DemoToken")
                    .WithTags("Auth")
                    .WithSummary("Демонстрационный JWT для Development");
            }
            app.Run();
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Stopped program because of exception");
            throw;
        }
        finally
        {
            LogManager.Shutdown();
        }
    }
    
    static Logger GetLogger()
    {
        var logger = LogManager.Setup().RegisterNLogWeb().GetCurrentClassLogger();
        if (LogManager.Configuration != null)
        {
            LogManager.Configuration.Variables["IsLinusOs"] =
                RuntimeInformation.IsOSPlatform(OSPlatform.Linux).ToString();
        }

        return logger;
    }
}