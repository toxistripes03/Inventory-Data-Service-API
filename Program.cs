
using InventoryDataService.Repositories;
using InventoryDataService.Services;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure memory caching
builder.Services.AddMemoryCache();

// Register repository and caching service
builder.Services.AddSingleton<ProductRepository>();
builder.Services.AddSingleton<ProductCacheService>();

var app = builder.Build();

// Enable Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();