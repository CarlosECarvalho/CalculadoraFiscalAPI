using Swashbuckle.AspNetCore;
using CalculadoraFiscalAPI.Application.Services;
using CalculadoraFiscalAPI.Domain.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<CalculadoraFiscalService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();


app.MapGet("/status", () => new
{
    mensagem = "Calculadora Fiscal",
    plataforma = ".NET 10 LTS",
    ambiente = "Docker"
});

app.MapPost("/calcular", (CalculoTributoRequest request, CalculadoraFiscalService fiscalService) =>
{
    //var resultado = fiscalService.Calcular(request);
    return Results.Ok(request);
})
    .WithName("CalcularTributos");
    //.WithOpenApi();

app.Run();