using Microsoft.EntityFrameworkCore;
using ProductInventory.DAL;
using ProductInventory.DAL.Interfaces;
using ProductInventory.DAL.Repositories;
using ProductInventory.Services.Interface;
using ProductInventory.Services.Services;
using ProductInventory.WebAPI.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Razor Pages + API
builder.Services.AddRazorPages();
builder.Services.AddControllers();

// DB Context
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// DI
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<SimpleLogFilter>();
builder.Services.AddScoped<ProductValidationFilter>();



var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.MapRazorPages();
app.MapControllers();

app.Run();