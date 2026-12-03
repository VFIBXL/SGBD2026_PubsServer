using Pubs.Application.publishers;
using Pubs.Infrastructure.Publishers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<GetPublisherByIdUseCase>();
builder.Services.AddScoped<CreatePublisherUseCase>();
builder.Services.AddScoped<IPublisherRepository, DapperPublisherRepository>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
