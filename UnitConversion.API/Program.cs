using UnitConversion.Application.Interfaces;
using UnitConversion.Application.Services;
using UnitConversion.Infrastructure.Strategies;
using UnitConversion.API.Middleware;
using UnitConversion.Application.Configuration;
using UnitConversion.Application.Validators;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuration
builder.Services.Configure<ConversionSettings>(
    builder.Configuration.GetSection("ConversionSettings"));

// Services
builder.Services.AddScoped<IConversionService, ConversionService>();

// Strategies
builder.Services.AddTransient<IConversionStrategy, LengthConversionStrategy>();
builder.Services.AddTransient<IConversionStrategy, WeightConversionStrategy>();
builder.Services.AddTransient<IConversionStrategy, TemperatureConversionStrategy>();

// Validators
builder.Services.AddValidatorsFromAssemblyContaining<ConvertRequestValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();