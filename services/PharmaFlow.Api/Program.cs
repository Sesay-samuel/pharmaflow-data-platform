using Npgsql;
using PharmaFlow.Api.GraphQL;
using PharmaFlow.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// REST API
builder.Services.AddControllers();

// OpenAPI documentation
builder.Services.AddOpenApi();

// PostgreSQL configuration
var connectionString = builder.Configuration
    .GetConnectionString("PharmaFlow")
    ?? throw new InvalidOperationException(
        "PharmaFlow database connection is not configured."
    );

// Database connection pool
builder.Services.AddSingleton<NpgsqlDataSource>(
    _ => NpgsqlDataSource.Create(connectionString)
);

// Shared reporting service
builder.Services.AddScoped<ReportsService>();

// GraphQL configuration
builder.AddGraphQL()
    .AddQueryType<Query>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

// REST endpoints
app.MapControllers();

// GraphQL endpoint
app.MapGraphQL("/graphql");

app.Run();