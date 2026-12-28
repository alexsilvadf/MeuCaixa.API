namespace MeuCaixa.Core.Entidade;

public class Titulo
{
    public string Id { get; set; } = string.Empty;
    public string Tipo { get; set; } = "receber";
    public string PessoaId { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string TipoDocumentoId { get; set; } = string.Empty;
    public DateOnly DataEmissao { get; set; }
    public DateOnly DataVencimento { get; set; }
    public decimal ValorOriginal { get; set; }
    public decimal Desconto { get; set; }
    public decimal Juros { get; set; }
    public decimal Multa { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal SaldoAberto { get; set; }
    public string FormaId { get; set; } = string.Empty;
    public string CategoriaId { get; set; } = string.Empty;
    public string CentroCustoId { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
    public bool Cancelado { get; set; }
    public int ParcelaNumero { get; set; } = 1;
    public int ParcelaTotal { get; set; } = 1;
    public string GrupoParcelasId { get; set; } = string.Empty;
    public bool AutorizacaoCredito { get; set; }
    public ICollection<Liquidacao> Liquidacoes { get; set; } = new List<Liquidacao>();
    public ICollection<HistoricoItem> Historico { get; set; } = new List<HistoricoItem>();
}

public class Liquidacao
{
    public string Id { get; set; } = string.Empty;
    public string TituloId { get; set; } = string.Empty;
    public DateOnly Data { get; set; }
    public decimal Valor { get; set; }
    public decimal Desconto { get; set; }
    public decimal Juros { get; set; }
    public decimal Multa { get; set; }
    public string ContaFinanceiraId { get; set; } = string.Empty;
    public string FormaId { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public Titulo? Titulo { get; set; }
}

public class HistoricoItem
{
    public string Id { get; set; } = string.Empty;
    public string? TituloId { get; set; }
    public string? MovimentacaoId { get; set; }
    public DateTime DataHora { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public decimal? Valor { get; set; }
    public Titulo? Titulo { get; set; }
    public Movimentacao? Movimentacao { get; set; }
}

public class Movimentacao
{
    public string Id { get; set; } = string.Empty;
    public DateOnly Data { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Natureza { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Origem { get; set; } = string.Empty;
    public string TituloId { get; set; } = string.Empty;
    public string ContaFinanceiraId { get; set; } = string.Empty;
    public string CategoriaId { get; set; } = string.Empty;
    public ICollection<HistoricoItem> Historico { get; set; } = new List<HistoricoItem>();
}
