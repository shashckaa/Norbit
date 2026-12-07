using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using NorbitPractice.WorkoutTracker.Data;
using NorbitPractice.WorkoutTracker.Services;
using NorbitPractice.WorkoutTracker.Validation;

namespace NorbitPractice.WorkoutTracker;

/// <summary>
/// Настраивает и запускает веб-приложение.
/// </summary>
public static class Program
{
    /// <summary>
    /// Точка входа в приложение.
    /// </summary>
    /// <param name="args">Аргументы запуска.</param>
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder =
            WebApplication.CreateBuilder(args);
        ConfigureServices(builder);

        WebApplication app = builder.Build();
        InitializeDatabase(app);

        app.UseExceptionHandler();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseDefaultFiles();
        app.UseStaticFiles();
        app.MapControllers();
        app.Run();
    }

    /// <summary>
    /// Регистрирует контроллеры, сервисы и базу данных.
    /// </summary>
    /// <param name="builder">Конфигуратор приложения.</param>
    private static void ConfigureServices(
        WebApplicationBuilder builder)
    {
        string connectionString = builder.Configuration
            .GetConnectionString("WorkoutDatabase")
            ?? throw new InvalidOperationException(
                "Не задана строка подключения к базе данных.");

        builder.Services.AddDbContext<WorkoutContext>(
            options => options.UseSqlite(connectionString));
        builder.Services.AddScoped<ActivityService>();
        builder.Services.AddScoped<CatalogService>();
        builder.Services.AddProblemDetails();
        builder.Services.AddControllers(options =>
            options.Filters.Add<ApiExceptionFilter>());
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Workout Tracker API",
                Version = "v1",
                Description = "Учёт тренировок и активностей."
            });

            options.MapType<DateOnly>(() => new OpenApiSchema
            {
                Type = "string",
                Format = "date"
            });

            string xmlPath = Path.Combine(
                AppContext.BaseDirectory, "WorkoutTracker.xml");

            options.IncludeXmlComments(xmlPath, true);
        });
    }

    /// <summary>
    /// Создаёт локальную базу данных при первом запуске.
    /// </summary>
    /// <param name="app">Веб-приложение.</param>
    private static void InitializeDatabase(WebApplication app)
    {
        using IServiceScope scope = app.Services.CreateScope();
        WorkoutContext context = scope.ServiceProvider
            .GetRequiredService<WorkoutContext>();

        context.Database.EnsureCreated();
    }
}
