using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Warehouse.Api.Data;
using Warehouse.Api.Domain;
using Warehouse.Api.Services;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Warehouse")
    ?? throw new InvalidOperationException("Set ConnectionStrings__Warehouse");
builder.Services.AddDbContext<WarehouseDb>(options => options.UseNpgsql(connection));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IMovementStrategyFactory, MovementStrategyFactory>();
builder.Services.AddScoped<IMovementObserver, LoggingMovementObserver>();
builder.Services.AddScoped<MovementNotifier>();
builder.Services.AddScoped<WarehouseService>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.Use(async (context, next) =>
{
    try { await next(context); }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or
        OverflowException or DbUpdateConcurrencyException ||
        ex is DbUpdateException { InnerException: PostgresException { SqlState: "23505" } })
    {
        if (context.Response.HasStarted) throw;
        var conflict = ex is InvalidOperationException or DbUpdateConcurrencyException or DbUpdateException;
        context.Response.StatusCode = conflict ? 409 : 400;
        var message = ex is DbUpdateConcurrencyException ? "Данные изменились. Повторите операцию."
            : ex is DbUpdateException ? "Артикул уже существует"
            : ex is OverflowException ? "Превышено допустимое количество" : ex.Message;
        await context.Response.WriteAsJsonAsync(new { error = message });
    }
});
app.UseSwagger();
app.UseSwaggerUI();
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<WarehouseDb>().Database.EnsureCreatedAsync();
}

app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/products", (IProductRepository repo, CancellationToken ct) => repo.List(ct));
app.MapGet("/api/products/{id:guid}", async (Guid id, IProductRepository repo, CancellationToken ct) =>
    await repo.Find(id, ct) is { } product ? Results.Ok(product) : Results.NotFound());
app.MapPost("/api/products", async (CreateProduct request, WarehouseService service, CancellationToken ct) =>
{
    var product = await service.Create(request, ct);
    return Results.Created($"/api/products/{product.Id}", product);
});
app.MapPost("/api/products/{id:guid}/movements", async (Guid id, MoveRequest request,
    WarehouseService service, CancellationToken ct) =>
{
    var movement = await service.Move(id, request, ct);
    return movement is null ? Results.NotFound() : Results.Ok(movement);
});
app.MapGet("/api/products/{id:guid}/movements", async (Guid id, IProductRepository repo, CancellationToken ct) =>
{
    if (await repo.Find(id, ct) is null) return Results.NotFound();
    return Results.Ok(await repo.History(id, ct));
});
app.Run();
