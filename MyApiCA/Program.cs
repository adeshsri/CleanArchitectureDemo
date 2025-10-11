using MyApiCA;
using MyApiCA.Middlewares;
using MyApplicationCA.Contracts.Exceptions;
using MyApplicationCA.Models.Exception;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Add NLog for Logging
builder.Logging.ClearProviders();
builder.Host.UseNLog();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApiDI(builder.Configuration);

builder.Services.AddExceptionHandler<AddExceptionHandler>();
var app = builder.Build();

app.UseExceptionHandler(_ => { });
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
