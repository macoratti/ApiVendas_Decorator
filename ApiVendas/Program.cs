using ApiVendas.Services.Abstractions;
using ApiVendas.Services.Data;
using ApiVendas.Services.ImplaComDecorator;
using ApiVendas.Services.ImplaSemDecorator;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Registrando o repositorio
builder.Services.AddSingleton<ProdutoRepositorio>();
// 2. Serviço (Legado)
builder.Services.AddScoped<CalculadoraPrecoProdutoLegado>();

builder.Services.AddScoped<ICalculadoraPrecoProduto, CalculadoraPrecoProduto>();

builder.Services.Decorate<ICalculadoraPrecoProduto, DescontoDecorator>();
builder.Services.Decorate<ICalculadoraPrecoProduto, ImpostoDecorator>();
builder.Services.Decorate<ICalculadoraPrecoProduto, FreteDecorator>();

// Logging genérico por cima de tudo
builder.Services.Decorate<ICalculadoraPrecoProduto, LoggingDecorator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Vendas API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
