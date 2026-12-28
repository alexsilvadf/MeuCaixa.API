namespace MeuCaixa.Core.Entidade;

public class Categoria
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = "Ambos";
    public string Situacao { get; set; } = "Ativo";
}

public class CentroCusto
{
    public string Id { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
}

public class FormaPagamento
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
}

public class FormaRecebimento
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
}

public class TipoDocumento
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
}

public class CondicaoPagamento
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public int Parcelas { get; set; }
    public int IntervaloDias { get; set; }
    public string Situacao { get; set; } = "Ativo";
}
