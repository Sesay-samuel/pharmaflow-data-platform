using Npgsql;
using PharmaFlow.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Register API controllers.
builder.Services.AddControllers();

// Register OpenAPI documentation.
builder.Services.AddOpenApi();

// Configure PostgreSQL.
var connectionString = builder.Configuration
    .GetConnectionString("PharmaFlow")
    ?? throw new InvalidOperationException(
        "PharmaFlow database connection is not configured."
    );

// Register PostgreSQL data source.
builder.Services.AddSingleton<NpgsqlDataSource>(
    _ => NpgsqlDataSource.Create(connectionString)
);

// Register reporting service.
builder.Services.AddScoped<ReportsService>();

var app = builder.Build();

// Enable OpenAPI documentation in development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();