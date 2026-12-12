using Microsoft.OpenApi;
using System.Reflection;
using Shop.Bll.Entities;
using Shop.Bll.Services;
using Shop.Bll.Repositories;
using Shop.Dal.Entities;
using Shop.Dal.Repositories;
using Shop.Mapping.Repositories;
using Shop.Mapping.Mappers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new()
        {
            Title = "Shop Management API",
            Version = "v1",
            Description = "REST API for managing shops, goods and clients (lab)",
        };
        return Task.CompletedTask;
    });
});

builder.Services.AddScoped<ShopEntityContext, ShopEntityContext>(_ => new ShopEntityContext("./tmp/shop.db")); // nah use windows // ShopEntityContext("/tmp/shop.db")); // Nah use ssd?
builder.Services.AddScoped<IService<ClientBlo>, Service<ClientBlo>>();
builder.Services.AddScoped<IService<GoodBlo>, Service<GoodBlo>>();
builder.Services.AddScoped<IService<ShopBlo>, Service<ShopBlo>>();
builder.Services.AddScoped<IRepository<ClientBlo>, RepositoryAdapter<ClientBlo, ClientDao>>();
builder.Services.AddScoped<IRepository<GoodBlo>, RepositoryAdapter<GoodBlo, GoodDao>>();
builder.Services.AddScoped<IRepository<ShopBlo>, RepositoryAdapter<ShopBlo, ShopDao>>();
builder.Services.AddScoped<IDaoRepository<ClientDao>, DaoDataBaseRepository<ClientDao>>();
builder.Services.AddScoped<IDaoRepository<GoodDao>, DaoDataBaseRepository<GoodDao>>();
builder.Services.AddScoped<IDaoRepository<ShopDao>, DaoDataBaseRepository<ShopDao>>();
builder.Services.AddScoped<IMapper<ClientBlo, ClientDao>, ClientMapper>();
builder.Services.AddScoped<IMapper<GoodBlo, GoodDao>, GoodMapper>();
builder.Services.AddScoped<IMapper<ShopBlo, ShopDao>, ShopMapper>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Shop API v1 (OpenAPI 3.1)");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseCors(builder => builder.WithOrigins("http://localhost:3000").AllowAnyMethod().AllowAnyHeader());

app.Run();

