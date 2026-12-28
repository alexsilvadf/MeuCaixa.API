namespace MeuCaixa.Core.Interface;

public interface IUsuarioAutenticadoService
{
    string UsuarioId { get; }
    string Nome { get; }
    string Login { get; }
    string PerfilNome { get; }
    bool IsAdministrador { get; }
    IReadOnlyList<string> Permissoes { get; }
    bool TemPermissao(string permissao);
}
