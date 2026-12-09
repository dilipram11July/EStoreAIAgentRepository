
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using ProductAgent.Application;
using ProductAgent.Application.Handlers;
using ProductAgent.Application.Interfaces;
using ProductAgent.Infrastructure;
using ProductAgent.Infrastructure.Data;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // 1. Register Controllers
        builder.Services.AddControllers();

        // 2. Register Application Services
        builder.Services.RegisterServices();

        // 3. Register Swagger
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ProductAgent API",
                Version = "v1",
                Description = "Product Agent API Documentation"
            });
        });

        // 4. Register Database Context
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString(
                    "DefaultConnection"
                )
            ));

        // 5. Register Repository
        builder.Services.AddScoped<IProductRepository, ProductRepository>();

        // 6. Register MediatR
        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(
                typeof(ListAllProductQueryHandler).Assembly);
        });

        // 7. Configure CORS - BEFORE builder.Build()
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAngular", policy =>
            {
                policy
                    .WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        var app = builder.Build();

        // 8. Swagger Configuration
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint(
                    "/swagger/v1/swagger.json",
                    "ProductAgent API v1");

                c.RoutePrefix = "swagger";
            });
        }

        // 9. HTTPS Redirection
        app.UseHttpsRedirection();

        app.UseStaticFiles();

        // 10. Configure CORS BEFORE Authorization
        app.UseCors("AllowAngular");

        app.UseAuthorization();

        // 11. Map Controllers
        app.MapControllers();

        app.Run();
    }
}
