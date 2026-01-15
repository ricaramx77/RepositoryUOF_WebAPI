using Microsoft.EntityFrameworkCore;
using RepositoryUOF.Data;
using RepositoryUOF.Models;
using RepositoryUOF.Repositories;
using WebApiDemo.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("DemoDb"));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Products.RemoveRange(context.Products);
    context.SaveChanges();

    context.Products.AddRange(
        new Product { Name = "Laptop", Price = 1200 },
        new Product { Name = "Mouse", Price = 25 },
        new Product { Name = "Keyboard", Price = 45 },
        new Product { Name = "Monitor", Price = 300 },
        new Product { Name = "Headphones", Price = 80 }
    );
    context.SaveChanges();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
