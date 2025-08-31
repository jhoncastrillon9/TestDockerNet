using Microsoft.EntityFrameworkCore;
using TestDockerNet.Data;
using TestDockerNet.Repositories;
using TestDockerNet.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Entity Framework with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories
builder.Services.AddScoped<ITestDataRepository, TestDataRepository>();

// Register services
builder.Services.AddScoped<ITestDataService, TestDataService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Test database connection (without creating database)
try
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    // Just test the connection
    var canConnect = await context.Database.CanConnectAsync();
    
    if (canConnect)
    {
        Console.WriteLine("✅ Database connection successful!");
        Console.WriteLine("✅ Application is ready to use.");
    }
    else
    {
        Console.WriteLine("⚠️  Warning: Could not connect to database.");
        Console.WriteLine("⚠️  Please ensure the database 'TestNet' exists and is accessible.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error connecting to database: {ex.Message}");
    Console.WriteLine("⚠️  The application will continue but database operations may fail.");
    Console.WriteLine("📋 Please run the create-table-only.sql script in the TestNet database.");
}

app.Run();
