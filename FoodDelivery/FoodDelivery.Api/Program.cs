using System.Reflection;
using FoodDelivery.Application.Services;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Seeds;
using FoodDelivery.Infrastructure.InMemory.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
builder.Services.AddSingleton<IRestaurantRepository, InMemoryRestaurantRepository>();
builder.Services.AddSingleton<IDishCategoryRepository, InMemoryDishCategoryRepository>();
builder.Services.AddSingleton<IDishRepository, InMemoryDishRepository>();
builder.Services.AddSingleton<ICourierRepository, InMemoryCourierRepository>();
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IDishCategoryService, DishCategoryService>();
builder.Services.AddScoped<IDishService, DishService>();
builder.Services.AddScoped<ICourierService, CourierService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

var app = builder.Build();

await SeedDataAsync(app.Services);

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();

static async Task SeedDataAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var provider = scope.ServiceProvider;

    var customerRepo = provider.GetRequiredService<ICustomerRepository>();
    var restaurantRepo = provider.GetRequiredService<IRestaurantRepository>();
    var categoryRepo = provider.GetRequiredService<IDishCategoryRepository>();
    var dishRepo = provider.GetRequiredService<IDishRepository>();
    var courierRepo = provider.GetRequiredService<ICourierRepository>();
    var orderRepo = provider.GetRequiredService<IOrderRepository>();

    var seed = new DataSeed();

    foreach (var item in seed.Customers) await customerRepo.AddAsync(item);
    foreach (var item in seed.Restaurants) await restaurantRepo.AddAsync(item);
    foreach (var item in seed.DishCategories) await categoryRepo.AddAsync(item);
    foreach (var item in seed.Dishes) await dishRepo.AddAsync(item);
    foreach (var item in seed.Couriers) await courierRepo.AddAsync(item);
    foreach (var item in seed.Orders) await orderRepo.AddAsync(item);
}