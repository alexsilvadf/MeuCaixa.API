using Microsoft.Extensions.Configuration;
using Npgsql;

namespace MeuCaixa.Infra.Data;

public static class ConnectionStringResolver
{
    public const string LocalFallback =
        "Host=localhost;Port=5432;Database=MeuCaixa;Username=postgres;Password=postgres";

    public static string Resolver(IConfiguration? configuration = null)
    {
        var fromEnvironment = Environment.GetEnvironmentVariable("ConnectionStrings__MeuCaixa");
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
        {
            return Normalizar(fromEnvironment);
        }

        var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
        if (!string.IsNullOrWhiteSpace(databaseUrl))
        {
            return Normalizar(databaseUrl);
        }

        var fromConfiguration = configuration?.GetConnectionString("MeuCaixa");
        if (!string.IsNullOrWhiteSpace(fromConfiguration))
        {
            return Normalizar(fromConfiguration);
        }

        return LocalFallback;
    }

    public static string Normalizar(string value)
    {
        var trimmed = value.Trim();
        if (EhUrlPostgres(trimmed))
        {
            return ConverterUrlPostgres(trimmed);
        }

        return trimmed;
    }

    private static bool EhUrlPostgres(string value)
    {
        return value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            || value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase);
    }

    private static string ConverterUrlPostgres(string databaseUrl)
    {
        var uriString = databaseUrl;
        if (uriString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase))
        {
            uriString = "http://" + uriString["postgres://".Length..];
        }
        else
        {
            uriString = "http://" + uriString["postgresql://".Length..];
        }

        var uri = new Uri(uriString);
        var userInfo = uri.UserInfo.Split(':', 2);
        var username = userInfo.Length > 0 ? Uri.UnescapeDataString(userInfo[0]) : string.Empty;
        var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;
        var database = Uri.UnescapeDataString(uri.AbsolutePath.Trim('/'));
        var port = uri.IsDefaultPort ? 5432 : uri.Port;

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = port,
            Database = database,
            Username = username,
            Password = password
        };

        AplicarParametrosDaUrl(builder, uri.Query);
        return builder.ConnectionString;
    }

    private static void AplicarParametrosDaUrl(NpgsqlConnectionStringBuilder builder, string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return;
        }

        var trimmed = query.StartsWith('?') ? query[1..] : query;
        foreach (var part in trimmed.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = part.Split('=', 2);
            var key = Uri.UnescapeDataString(pair[0]);
            var value = pair.Length > 1 ? Uri.UnescapeDataString(pair[1]) : string.Empty;

            if (key.Equals("sslmode", StringComparison.OrdinalIgnoreCase))
            {
                builder.SslMode = value.ToLowerInvariant() switch
                {
                    "disable" => SslMode.Disable,
                    "allow" => SslMode.Allow,
                    "prefer" => SslMode.Prefer,
                    "require" => SslMode.Require,
                    "verify-ca" => SslMode.VerifyCA,
                    "verify-full" => SslMode.VerifyFull,
                    _ => builder.SslMode
                };
            }
        }
    }
}
