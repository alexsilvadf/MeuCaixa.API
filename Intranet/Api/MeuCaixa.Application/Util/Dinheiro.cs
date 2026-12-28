using System.Globalization;

namespace MeuCaixa.Application.Util;

public static class Dinheiro
{
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    public static string FormatBr(decimal value) =>
        value.ToString("C", CultureInfo.GetCultureInfo("pt-BR"));

    public static DateOnly Hoje() => DateOnly.FromDateTime(DateTime.Today);

    public static string Iso(DateOnly data) => data.ToString("yyyy-MM-dd");

    public static DateOnly ParseIso(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return default;
        }

        if (DateOnly.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var iso))
        {
            return iso;
        }

        if (DateOnly.TryParseExact(valor, "dd/MM/yyyy", CultureInfo.GetCultureInfo("pt-BR"), DateTimeStyles.None, out var br))
        {
            return br;
        }

        if (DateTime.TryParse(valor, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dt))
        {
            return DateOnly.FromDateTime(dt);
        }

        return default;
    }

    public static string NovoId() => Guid.NewGuid().ToString();
}
