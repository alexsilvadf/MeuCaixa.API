namespace MeuCaixa.Service.Jwt;

public class TokenConfigurations
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int Seconds { get; set; } = 86400;
    public int RememberSeconds { get; set; } = 604800;
}
