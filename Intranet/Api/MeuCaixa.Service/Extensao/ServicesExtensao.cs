using MeuCaixa.Application.Interface;
using MeuCaixa.Application.Services;
using MeuCaixa.Core.Interface;
using MeuCaixa.Infra.Data;
using MeuCaixa.Infra.Repositorio;
using MeuCaixa.Service.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;

namespace MeuCaixa.Service.Extensao;

public static class ServicesExtensao
{
    public static IServiceCollection AdicionarApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<MeuCaixaContexto>(options =>
        {
            var connectionString = configuration.GetConnectionString("MeuCaixa")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=MeuCaixa;Trusted_Connection=True;TrustServerCertificate=True";
            options.UseSqlServer(connectionString);
        });

        services.AddScoped(typeof(IRepositorioGenerico<>), typeof(RepositorioGenerico<>));
        services.AddScoped<ISenhaHasher, SenhaHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IUsuarioAutenticadoService, UsuarioAutenticadoService>();
        services.AddScoped<IAutenticacaoService, AutenticacaoService>();
        services.AddScoped<ICadastroService, CadastroService>();
        services.AddScoped<TituloStatusService>();
        services.AddScoped<ContaSaldoService>();
        services.AddScoped<CreditoService>();
        services.AddScoped<ICreditoService>(sp => sp.GetRequiredService<CreditoService>());
        services.AddScoped<ITituloService, TituloService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<FluxoCaixaService>();
        services.AddScoped<IFluxoCaixaService>(sp => sp.GetRequiredService<FluxoCaixaService>());
        services.AddScoped<IRelatorioService, RelatorioService>();
        services.AddScoped<IDemonstracaoService, DemonstracaoService>();
        services.AddHttpContextAccessor();

        services.Configure<ApiBehaviorOptions>(options =>
            options.InvalidModelStateResponseFactory = actionContext =>
            {
                var error = actionContext.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .SelectMany(e => e.Value!.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToArray();
                return new BadRequestObjectResult(error);
            });

        return services;
    }

    public static IServiceCollection AdicionarJwt(this IServiceCollection services, IConfiguration configuration)
    {
        var tokenConfigurations = new TokenConfigurations();
        configuration.GetSection("jwt").Bind(tokenConfigurations);
        services.AddSingleton(tokenConfigurations);

        services.AddAuthentication(authOptions =>
        {
            authOptions.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            authOptions.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(bearerOptions =>
        {
            var paramsValidation = bearerOptions.TokenValidationParameters;
            paramsValidation.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenConfigurations.Key));
            paramsValidation.ValidAudience = tokenConfigurations.Audience;
            paramsValidation.ValidIssuer = tokenConfigurations.Issuer;
            paramsValidation.ValidateIssuerSigningKey = true;
            paramsValidation.ValidateLifetime = true;
            paramsValidation.ValidateAudience = true;
            paramsValidation.ValidateIssuer = true;
            paramsValidation.ClockSkew = TimeSpan.FromMinutes(1);
        });

        services.AddAuthorization();
        return services;
    }

    public static void ConfigurarSwaggerBearer(this SwaggerGenOptions options)
    {
        var jwtSecurityScheme = new OpenApiSecurityScheme
        {
            BearerFormat = "JWT",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = JwtBearerDefaults.AuthenticationScheme,
            Description = "Informe o token JWT.",
            Reference = new OpenApiReference
            {
                Id = JwtBearerDefaults.AuthenticationScheme,
                Type = ReferenceType.SecurityScheme
            }
        };

        options.AddSecurityDefinition("Bearer", jwtSecurityScheme);
        options.AddSecurityRequirement(new OpenApiSecurityRequirement { { jwtSecurityScheme, Array.Empty<string>() } });
        options.SwaggerDoc("v1", new OpenApiInfo { Title = "MeuCaixa.API", Version = "v1" });
    }
}
