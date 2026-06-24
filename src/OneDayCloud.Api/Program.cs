var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        application = "OneDayCloud.Api",
        message = "OneDayCloud API is running",
        endpoints = new[]
        {
            "/health",
            "/version",
            "/orders"
        }
    });
});

app.MapGet("/health", (IHostEnvironment environment) =>
{
    return Results.Ok(new
    {
        status = "Healthy",
        application = "OneDayCloud.Api",
        environment = environment.EnvironmentName,
        timestamp = DateTime.UtcNow
    });
});

app.MapGet("/version", () =>
{
    return Results.Ok(new
    {
        version = "1.0.1",
        build = "ci-cd",
        framework = ".NET 10",
        project = "OneDayCloud",
        message = "Deploy automatizado via GitHub Actions + Kubernetes"
    });
});

app.MapGet("/orders", () =>
{
    var orders = new[]
    {
        new
        {
            id = 1,
            customer = "Renan",
            total = 199.90m,
            status = "Paid"
        },
        new
        {
            id = 2,
            customer = "Wendy",
            total = 349.50m,
            status = "Pending"
        },
        new
        {
            id = 3,
            customer = "OneDayCloud Client",
            total = 89.90m,
            status = "Canceled"
        }
    };

    return Results.Ok(orders);
});

app.Run();