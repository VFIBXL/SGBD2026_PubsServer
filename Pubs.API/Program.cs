using Pubs.API;
using Pubs.Application;
using Pubs.Application.publishers;
using Pubs.Application.Publishers;
using Pubs.Infrastructure;
using Pubs.Infrastructure.Authors;
using Pubs.Infrastructure.Publishers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// A chaque appel http, on crée une nouvelle instance de GetPublisherByIdUseCase et CreatePublisherUseCase
builder.Services.AddApplication();

// Une seule instance de DapperAuthorRepository est créée et partagée pour toute la durée de vie de l'application
builder.Services.AddInfrastructure();   

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
