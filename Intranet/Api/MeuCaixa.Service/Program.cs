using System.Text.Json;
using MeuCaixa.Application.Interface;
using MeuCaixa.Service.Extensao;
using MeuCaixa.Service.Middleware;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

builder.Services.AdicionarApplicationServices(builder.Configuration);
builder.Services.AdicionarJwt(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.ConfigurarSwaggerBearer());

var origensFrontend = new List<string>
{
    "http://localhost:4200",
    "https://localhost:4200",
    "http://127.0.0.1:4200"
};

var frontendOrigin = Environment.GetEnvironmentVariable("FRONTEND_ORIGIN")
    ?? builder.Configuration["FRONTEND_ORIGIN"];
if (!string.IsNullOrWhiteSpace(frontendOrigin))
{
    origensFrontend.Add(frontendOrigin.Trim().TrimEnd('/'));
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(origensFrontend.Distinct(StringComparer.OrdinalIgnoreCase).ToArray())
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers(options =>
{
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter());
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var demo = scope.ServiceProvider.GetRequiredService<IDemonstracaoService>();
    await demo.InicializarAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program
{
}
