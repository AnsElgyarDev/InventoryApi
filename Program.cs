using InventoryApi.Data;
using InventoryApi.Models;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var apiKey = builder.Configuration["ApiKey"];

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

var buildConfig = "Release";
#if DEBUG
buildConfig = "Debug";
#endif

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapScalarApiReference();
    app.MapOpenApi();
}
else
    app.UseExceptionHandler();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/config-check", () => Results.Ok(new
{
    environment = app.Environment.EnvironmentName,
    buildConfiguration = buildConfig,
    apiKeyLoaded = !string.IsNullOrEmpty(apiKey),
    apiKeyLength = apiKey?.Length ?? 0
}));

app.MapGet("/api/boom", () =>
{
    throw new InvalidOperationException("test failure");
});

app.MapGet("/api/products", async (AppDbContext db) =>
    await db.Products.AsNoTracking().ToListAsync());

app.MapPost("/api/products", async (Product product, AppDbContext db) =>
{
    product.Id = 0;
    db.Products.Add(product);
    await db.SaveChangesAsync();
    return Results.Created($"/api/products/{product.Id}", product);
});

app.MapDelete("/api/products/{id:int}", async (int id, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    if (product is null)
    {
        return Results.NotFound();
    }

    db.Products.Remove(product);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();