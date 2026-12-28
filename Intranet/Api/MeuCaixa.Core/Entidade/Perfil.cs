namespace MeuCaixa.Core.Entidade;

public class Perfil
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string PermissoesJson { get; set; } = "[]";
    public string Situacao { get; set; } = "Ativo";
}
