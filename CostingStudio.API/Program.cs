using CostingStudio.Application.Services;
using CostingStudio.Infrastructure;
using CostingStudio.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);

// Application services
builder.Services.AddScoped<ICostingCalculator, CostingCalculator>();
builder.Services.AddScoped<ICostingService, CostingService>();
builder.Services.AddScoped<CostCategoryService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

// Apply database migrations
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ProjectCostingDbContext>();

    await dbContext.Database.MigrateAsync();
}

app.Run();