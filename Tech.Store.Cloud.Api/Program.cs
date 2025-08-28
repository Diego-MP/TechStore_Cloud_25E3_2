using Microsoft.EntityFrameworkCore;
using Tech.Store.Cloud.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Tech Store API",
        Version = "v1",
        Description = "API REST para gerenciamento de produtos da Tech Store"
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tech Store API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    app.Logger.LogInformation("Requisição {method} {path} recebida em {time}", 
        context.Request.Method, context.Request.Path, DateTime.UtcNow);

    await next();

    app.Logger.LogInformation("Resposta {statusCode} enviada para {method} {path} em {time}", 
        context.Response.StatusCode, context.Request.Method, context.Request.Path, DateTime.UtcNow);
});

app.MapControllers()
    .WithMetadata(new { Description = "Endpoints da API de Produtos" });

app.MapGet("/", () =>
{
    app.Logger.LogInformation("Hit em / às {time}", DateTime.UtcNow);
    return "API rodando!";
});

app.Run();