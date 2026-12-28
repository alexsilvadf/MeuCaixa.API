namespace MeuCaixa.Core.Entidade;

public class Cliente
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string CpfCnpj { get; set; } = string.Empty;
    public string TipoPessoa { get; set; } = "Juridica";
    public string Telefone { get; set; } = string.Empty;
    public string Whatsapp { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Complemento { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
    public decimal LimiteCredito { get; set; }
    public int PrazoPadraoDias { get; set; }
}
