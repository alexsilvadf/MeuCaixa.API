using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MeuCaixa.Application.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.IdentityModel.Tokens;

namespace MeuCaixa.Service.Jwt;

public class TokenService : ITokenService
{
    private readonly TokenConfigurations _config;

    public TokenService(TokenConfigurations config)
    {
        _config = config;
    }

    public string Gerar(LoginResponse sessao, bool manterConectado)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, sessao.UsuarioId),
            new(ClaimTypes.NameIdentifier, sessao.UsuarioId),
            new(ClaimTypes.Name, sessao.Nome),
            new("login", sessao.Usuario),
            new(ClaimTypes.Email, sessao.Email),
            new("perfilId", sessao.PerfilId),
            new("perfilNome", sessao.PerfilNome)
        };

        foreach (var permissao in sessao.Permissoes)
        {
            claims.Add(new Claim("permissao", permissao));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var segundos = manterConectado ? _config.RememberSeconds : _config.Seconds;
        var token = new JwtSecurityToken(
            issuer: _config.Issuer,
            audience: _config.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddSeconds(segundos),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
