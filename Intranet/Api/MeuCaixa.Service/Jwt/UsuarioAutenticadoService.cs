using System.Security.Claims;
using MeuCaixa.Core.Interface;

namespace MeuCaixa.Service.Jwt;

public class UsuarioAutenticadoService : IUsuarioAutenticadoService
{
    private readonly IHttpContextAccessor _http;

    public UsuarioAutenticadoService(IHttpContextAccessor http)
    {
        _http = http;
    }

    private ClaimsPrincipal? User => _http.HttpContext?.User;

    public string UsuarioId => User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    public string Nome => User?.FindFirstValue(ClaimTypes.Name) ?? "Sistema";
    public string Login => User?.FindFirstValue("login") ?? string.Empty;
    public string PerfilNome => User?.FindFirstValue("perfilNome") ?? string.Empty;
    public bool IsAdministrador => string.Equals(PerfilNome, "Administrador", StringComparison.OrdinalIgnoreCase)
                                   || Permissoes.Contains("*");
    public IReadOnlyList<string> Permissoes => User?.FindAll("permissao").Select(x => x.Value).ToList() ?? [];

    public bool TemPermissao(string permissao) =>
        IsAdministrador || Permissoes.Contains(permissao);
}
