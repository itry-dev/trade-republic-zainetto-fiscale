using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using StockTrading.Api.Data;
using StockTrading.Api.Data.Repositories;
using StockTrading.Api.Importing;
using StockTrading.Api.Importing.TradeRepublic;
using StockTrading.Api.Infrastructure;
using StockTrading.Api.Infrastructure.Migrations;
using StockTrading.Api.Services;
using StockTrading.Api.Services.TaxBackpack;

string _myAllowSpecificOrigins = "_myAllowSpecificOrigins";

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(a =>
{
    a.AddPolicy(
    name: _myAllowSpecificOrigins,
    p =>
    {
        p.WithOrigins(
            builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? new string[] { "http://localhost" }
        )
      .WithMethods("OPTIONS", "GET", "PUT", "POST", "PATCH", "DELETE")
      .AllowAnyHeader();

    });
});

string connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseMySQL(connectionString));

// Migrations attempted at startup (see DatabaseMigrator).
builder.Services.Configure<DatabaseMigrationOptions>(builder.Configuration.GetSection(DatabaseMigrationOptions.SectionName));
builder.Services.AddScoped<IDatabaseMigrationRunner, EfDatabaseMigrationRunner>();
builder.Services.AddScoped<DatabaseMigrator>();

// Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ITradeRepository, TradeRepository>();

// Importers: register one ITransactionImporter per supported platform.
builder.Services.AddSingleton<ITransactionImporter, TradeRepublicImporter>();
builder.Services.AddSingleton<ITransactionImporterFactory, TransactionImporterFactory>();

// Services
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<TaxBackpackCalculator>();
builder.Services.AddScoped<ITaxBackpackService, TaxBackpackService>();
builder.Services.AddScoped<IImportService, ImportService>();
builder.Services.AddScoped<ITradeService, TradeService>();

builder.Services
    .AddControllers(options =>
    {
        // Keep the "Async" suffix in action names, so nameof(GetByIdAsync) works with CreatedAtAction.
        options.SuppressAsyncSuffixInActionNames = false;
    })
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddOpenApi();

WebApplication app = builder.Build();

// Apply pending migrations before serving requests; failures are logged and do not stop the API.
using (IServiceScope scope = app.Services.CreateScope())
{
    DatabaseMigrator migrator = scope.ServiceProvider.GetRequiredService<DatabaseMigrator>();
    await migrator.TryMigrateAsync(app.Lifetime.ApplicationStopping);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.UseCors(_myAllowSpecificOrigins);

// The Vue app (built by "npm run build" into wwwroot) is served by this same process.
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
// Client-side routes (/import, ...) return index.html.
// "nonfile" leaves urls with an extension to the static files; the regex keeps unknown /api/* urls as 404.
app.MapFallbackToFile("{*path:nonfile:regex(^(?!api/).*$)}", "index.html");

app.Run();
