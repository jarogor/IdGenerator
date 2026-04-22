using IdGenerator.IdGenerator;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;
var services = builder.Services;

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();
services.Configure<IdGeneratorOptions>(configuration.GetSection("IdGenerator"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/info", (IOptionsMonitor<IdGeneratorOptions> options) => new { options.CurrentValue.IdLimit });

app.MapGet("/generate/id", (IOptionsMonitor<IdGeneratorOptions> options) =>
{
    var result = IdGeneratorService.GenerateId(options.CurrentValue.IdLimit);

    return result.Error
        ? Results.Problem($"Limit {options.CurrentValue.IdLimit} exceeded", statusCode: 429)
        : Results.Ok(result);
});

app.Run();
