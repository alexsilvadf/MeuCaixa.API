namespace MeuCaixa.Core.ViewModels;

public class LoginRequest
{
    public string? Usuario { get; set; }
    public string? Email { get; set; }
    public string? Identificador { get; set; }
    public string Senha { get; set; } = string.Empty;
    public bool ManterConectado { get; set; }
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string UsuarioId { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PerfilId { get; set; } = string.Empty;
    public string PerfilNome { get; set; } = string.Empty;
    public List<string> Permissoes { get; set; } = [];
    public bool ManterConectado { get; set; }
}

public class PerfilViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public List<string> Permissoes { get; set; } = [];
    public string Situacao { get; set; } = "Ativo";
}

public class UsuarioViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Senha { get; set; }
    public string PerfilId { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
}

public class ClienteViewModel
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

public class FornecedorViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string CpfCnpj { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
}

public class ContaFinanceiraViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Banco { get; set; } = string.Empty;
    public string Agencia { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal SaldoInicial { get; set; }
    public string Situacao { get; set; } = "Ativo";
    public decimal? SaldoAtual { get; set; }
}

public class CategoriaViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = "Ambos";
    public string Situacao { get; set; } = "Ativo";
}

public class CentroCustoViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
}

public class FormaFinanceiraViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
}

public class TipoDocumentoViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Situacao { get; set; } = "Ativo";
}

public class CondicaoPagamentoViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public int Parcelas { get; set; }
    public int IntervaloDias { get; set; }
    public string Situacao { get; set; } = "Ativo";
}

public class HistoricoItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string DataHora { get; set; } = string.Empty;
    public string Acao { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public decimal? Valor { get; set; }
}

public class LiquidacaoViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal Desconto { get; set; }
    public decimal Juros { get; set; }
    public decimal Multa { get; set; }
    public string ContaFinanceiraId { get; set; } = string.Empty;
    public string FormaId { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
}

public class TituloViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string PessoaId { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string TipoDocumentoId { get; set; } = string.Empty;
    public string DataEmissao { get; set; } = string.Empty;
    public string DataVencimento { get; set; } = string.Empty;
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
    public int ParcelaNumero { get; set; }
    public int ParcelaTotal { get; set; }
    public string GrupoParcelasId { get; set; } = string.Empty;
    public List<LiquidacaoViewModel> Liquidacoes { get; set; } = [];
    public List<HistoricoItemViewModel> Historico { get; set; } = [];
    public bool AutorizacaoCredito { get; set; }
    public string? Status { get; set; }
}

public class TituloFormViewModel
{
    public string PessoaId { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string TipoDocumentoId { get; set; } = string.Empty;
    public string DataEmissao { get; set; } = string.Empty;
    public string DataVencimento { get; set; } = string.Empty;
    public decimal ValorOriginal { get; set; }
    public decimal Desconto { get; set; }
    public decimal Juros { get; set; }
    public decimal Multa { get; set; }
    public string FormaId { get; set; } = string.Empty;
    public string CategoriaId { get; set; } = string.Empty;
    public string CentroCustoId { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
    public string? CondicaoPagamentoId { get; set; }
    public bool AutorizacaoCredito { get; set; }
    public string? AutorizacaoUsuario { get; set; }
    public string? AutorizacaoSenha { get; set; }
}

public class LiquidacaoFormViewModel
{
    public string Data { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal Desconto { get; set; }
    public decimal Juros { get; set; }
    public decimal Multa { get; set; }
    public string ContaFinanceiraId { get; set; } = string.Empty;
    public string FormaId { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
}

public class ParcelarFormViewModel
{
    public int Quantidade { get; set; }
    public int IntervaloDias { get; set; }
}

public class MovimentacaoViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Natureza { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Origem { get; set; } = string.Empty;
    public string TituloId { get; set; } = string.Empty;
    public string ContaFinanceiraId { get; set; } = string.Empty;
    public string CategoriaId { get; set; } = string.Empty;
    public List<HistoricoItemViewModel> Historico { get; set; } = [];
}

public class CreditoClienteViewModel
{
    public decimal Limite { get; set; }
    public decimal Utilizado { get; set; }
    public decimal Disponivel { get; set; }
    public int PrazoPadraoDias { get; set; }
    public string Situacao { get; set; } = string.Empty;
}

public class PeriodoFiltroViewModel
{
    public string Inicio { get; set; } = string.Empty;
    public string Fim { get; set; } = string.Empty;
}

public class RelatorioFiltroViewModel
{
    public string Inicio { get; set; } = string.Empty;
    public string Fim { get; set; } = string.Empty;
    public string ClienteId { get; set; } = string.Empty;
    public string FornecedorId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CategoriaId { get; set; } = string.Empty;
    public string CentroCustoId { get; set; } = string.Empty;
    public string ContaFinanceiraId { get; set; } = string.Empty;
    public string FormaId { get; set; } = string.Empty;
}

public class RelatorioColunaViewModel
{
    public string Field { get; set; } = string.Empty;
    public string Header { get; set; } = string.Empty;
    public string? Tipo { get; set; }
}

public class RelatorioSubtotalViewModel
{
    public string Grupo { get; set; } = string.Empty;
    public Dictionary<string, decimal> Totais { get; set; } = [];
}

public class RelatorioResultadoViewModel
{
    public string Titulo { get; set; } = string.Empty;
    public List<RelatorioColunaViewModel> Colunas { get; set; } = [];
    public List<Dictionary<string, object?>> Linhas { get; set; } = [];
    public Dictionary<string, decimal> Totais { get; set; } = [];
    public List<RelatorioSubtotalViewModel>? Subtotais { get; set; }
}

public class DashboardIndicadoresViewModel
{
    public decimal SaldoDisponivel { get; set; }
    public decimal ReceberHoje { get; set; }
    public decimal PagarHoje { get; set; }
    public decimal VencidasReceber { get; set; }
    public decimal VencidasPagar { get; set; }
    public decimal RecebimentosMes { get; set; }
    public decimal PagamentosMes { get; set; }
    public decimal SaldoProjetado { get; set; }
}

public class DashboardViewModel
{
    public DashboardIndicadoresViewModel Indicadores { get; set; } = new();
    public GraficoSeriesViewModel ReceitasDespesas { get; set; } = new();
    public GraficoFluxoViewModel EvolucaoFluxo { get; set; } = new();
    public GraficoDistribuicaoViewModel DistribuicaoReceber { get; set; } = new();
    public GraficoDistribuicaoViewModel DistribuicaoPagar { get; set; } = new();
    public List<TituloViewModel> ReceberHoje { get; set; } = [];
    public List<TituloViewModel> PagarHoje { get; set; } = [];
    public List<TituloViewModel> ProximosVencimentos { get; set; } = [];
    public List<MovimentacaoViewModel> UltimosRecebimentos { get; set; } = [];
    public List<MovimentacaoViewModel> UltimosPagamentos { get; set; } = [];
}

public class GraficoSeriesViewModel
{
    public List<string> Labels { get; set; } = [];
    public List<decimal> Receitas { get; set; } = [];
    public List<decimal> Despesas { get; set; } = [];
}

public class GraficoFluxoViewModel
{
    public List<string> Labels { get; set; } = [];
    public List<decimal> Saldos { get; set; } = [];
}

public class GraficoDistribuicaoViewModel
{
    public List<string> Labels { get; set; } = [];
    public List<int> Valores { get; set; } = [];
}

public class FluxoResumoViewModel
{
    public decimal SaldoInicial { get; set; }
    public decimal EntradasRealizadas { get; set; }
    public decimal SaidasRealizadas { get; set; }
    public decimal SaldoFinal { get; set; }
    public decimal RecebimentosPrevistos { get; set; }
    public decimal PagamentosPrevistos { get; set; }
    public decimal SaldoProjetado { get; set; }
    public List<MovimentacaoViewModel> Movimentacoes { get; set; } = [];
}
