using Microsoft.EntityFrameworkCore;
using ProductAgent.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

string? connectionString = builder.Configuration.GetConnectionString("EStoreDBConnection");
builder.Services.AddDbContext<ProductRepository>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();
app.Run();
