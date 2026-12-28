namespace MeuCaixa.Core.Entidade;

public class Usuario
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string PerfilId { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
    public Perfil? Perfil { get; set; }
}
