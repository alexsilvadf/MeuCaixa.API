using MeuCaixa.Application.Interface;
using MeuCaixa.Application.Mapper;
using MeuCaixa.Application.Util;
using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.Enums;
using MeuCaixa.Core.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace MeuCaixa.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IRepositorioGenerico<Titulo> _titulos;
    private readonly IRepositorioGenerico<Movimentacao> _movimentacoes;
    private readonly TituloStatusService _status;
    private readonly ContaSaldoService _contas;

    public DashboardService(
        IRepositorioGenerico<Titulo> titulos,
        IRepositorioGenerico<Movimentacao> movimentacoes,
        TituloStatusService status,
        ContaSaldoService contas)
    {
        _titulos = titulos;
        _movimentacoes = movimentacoes;
        _status = status;
        _contas = contas;
    }

    public async Task<DashboardViewModel> Consultar(string? inicio, string? fim)
    {
        var hoje = Dinheiro.Hoje();
        var periodoInicio = string.IsNullOrWhiteSpace(inicio) ? new DateOnly(hoje.Year, hoje.Month, 1) : Dinheiro.ParseIso(inicio);
        var periodoFim = string.IsNullOrWhiteSpace(fim) ? new DateOnly(hoje.Year, hoje.Month, DateTime.DaysInMonth(hoje.Year, hoje.Month)) : Dinheiro.ParseIso(fim);

        var titulos = await _titulos.IQueryable().Include(x => x.Liquidacoes).Include(x => x.Historico).ToListAsync();
        var receber = titulos.Where(x => x.Tipo == TipoTitulo.Receber).ToList();
        var pagar = titulos.Where(x => x.Tipo == TipoTitulo.Pagar).ToList();
        var movimentos = await _movimentacoes.IQueryable().Include(x => x.Historico).ToListAsync();

        var saldoDisponivel = await _contas.SaldoDisponivelTotal();
        var previstosReceber = SomaSaldo(receber.Where(x => _status.IsAberto(x) && x.DataVencimento >= periodoInicio && x.DataVencimento <= periodoFim));
        var previstosPagar = SomaSaldo(pagar.Where(x => _status.IsAberto(x) && x.DataVencimento >= periodoInicio && x.DataVencimento <= periodoFim));

        var indicadores = new DashboardIndicadoresViewModel
        {
            SaldoDisponivel = saldoDisponivel,
            ReceberHoje = SomaSaldo(receber.Where(x => _status.IsAberto(x) && x.DataVencimento == hoje)),
            PagarHoje = SomaSaldo(pagar.Where(x => _status.IsAberto(x) && x.DataVencimento == hoje)),
            VencidasReceber = SomaSaldo(receber.Where(x => _status.Status(x) == StatusTitulo.Vencido)),
            VencidasPagar = SomaSaldo(pagar.Where(x => _status.Status(x) == StatusTitulo.Vencido)),
            RecebimentosMes = Dinheiro.Round(movimentos.Where(x => x.Natureza == NaturezaMovimentacao.Realizado && x.Tipo == TipoMovimentacao.Entrada && x.Data >= periodoInicio && x.Data <= periodoFim).Sum(x => x.Valor)),
            PagamentosMes = Dinheiro.Round(movimentos.Where(x => x.Natureza == NaturezaMovimentacao.Realizado && x.Tipo == TipoMovimentacao.Saida && x.Data >= periodoInicio && x.Data <= periodoFim).Sum(x => x.Valor)),
            SaldoProjetado = Dinheiro.Round(saldoDisponivel + previstosReceber - previstosPagar)
        };

        return new DashboardViewModel
        {
            Indicadores = indicadores,
            ReceitasDespesas = ReceitasDespesas(movimentos, periodoInicio, periodoFim),
            EvolucaoFluxo = await EvolucaoFluxo(movimentos, periodoInicio, periodoFim),
            DistribuicaoReceber = Distribuicao(receber, [StatusTitulo.Pendente, StatusTitulo.ParcialmenteRecebido, StatusTitulo.Recebido, StatusTitulo.Vencido, StatusTitulo.Cancelado]),
            DistribuicaoPagar = Distribuicao(pagar, [StatusTitulo.Pendente, StatusTitulo.ParcialmentePago, StatusTitulo.Pago, StatusTitulo.Vencido, StatusTitulo.Cancelado]),
            ReceberHoje = receber.Where(x => _status.IsAberto(x) && x.DataVencimento == hoje).Select(x => DominioMapper.ToView(x, _status.Status(x))).ToList(),
            PagarHoje = pagar.Where(x => _status.IsAberto(x) && x.DataVencimento == hoje).Select(x => DominioMapper.ToView(x, _status.Status(x))).ToList(),
            ProximosVencimentos = titulos.Where(x => _status.IsAberto(x) && x.DataVencimento >= hoje)
                .OrderBy(x => x.DataVencimento).Take(8)
                .Select(x => DominioMapper.ToView(x, _status.Status(x))).ToList(),
            UltimosRecebimentos = movimentos.Where(x => x.Natureza == NaturezaMovimentacao.Realizado && x.Tipo == TipoMovimentacao.Entrada && x.Origem == "Recebimento")
                .OrderByDescending(x => x.Data).Take(6).Select(DominioMapper.ToView).ToList(),
            UltimosPagamentos = movimentos.Where(x => x.Natureza == NaturezaMovimentacao.Realizado && x.Tipo == TipoMovimentacao.Saida && x.Origem == "Pagamento")
                .OrderByDescending(x => x.Data).Take(6).Select(DominioMapper.ToView).ToList()
        };
    }

    private GraficoSeriesViewModel ReceitasDespesas(List<Movimentacao> movimentos, DateOnly inicio, DateOnly fim)
    {
        var meses = MesesDoPeriodo(inicio, fim);
        return new GraficoSeriesViewModel
        {
            Labels = meses.Select(m => m.ToString("MMM/yyyy")).ToList(),
            Receitas = meses.Select(m => Dinheiro.Round(movimentos.Where(x => x.Natureza == NaturezaMovimentacao.Realizado && x.Tipo == TipoMovimentacao.Entrada && x.Data.Year == m.Year && x.Data.Month == m.Month).Sum(x => x.Valor))).ToList(),
            Despesas = meses.Select(m => Dinheiro.Round(movimentos.Where(x => x.Natureza == NaturezaMovimentacao.Realizado && x.Tipo == TipoMovimentacao.Saida && x.Data.Year == m.Year && x.Data.Month == m.Month).Sum(x => x.Valor))).ToList()
        };
    }

    private async Task<GraficoFluxoViewModel> EvolucaoFluxo(List<Movimentacao> movimentos, DateOnly inicio, DateOnly fim)
    {
        var meses = MesesDoPeriodo(inicio, fim);
        var cursor = await _contas.SaldoDisponivelTotal();
        var invertidos = new decimal[meses.Count];
        for (var i = meses.Count - 1; i >= 0; i--)
        {
            invertidos[i] = cursor;
            var mesInicio = meses[i];
            var mesFim = new DateOnly(mesInicio.Year, mesInicio.Month, DateTime.DaysInMonth(mesInicio.Year, mesInicio.Month));
            var delta = movimentos.Where(x => x.Natureza == NaturezaMovimentacao.Realizado && x.Data >= mesInicio && x.Data <= mesFim)
                .Sum(x => x.Tipo == TipoMovimentacao.Entrada ? x.Valor : -x.Valor);
            cursor = Dinheiro.Round(cursor - delta);
        }

        return new GraficoFluxoViewModel
        {
            Labels = meses.Select(m => m.ToString("MMM/yyyy")).ToList(),
            Saldos = invertidos.ToList()
        };
    }

    private GraficoDistribuicaoViewModel Distribuicao(List<Titulo> titulos, string[] labels) => new()
    {
        Labels = labels.ToList(),
        Valores = labels.Select(label => titulos.Count(x => _status.Status(x) == label)).ToList()
    };

    private static decimal SomaSaldo(IEnumerable<Titulo> titulos) => Dinheiro.Round(titulos.Sum(x => x.SaldoAberto));

    private static List<DateOnly> MesesDoPeriodo(DateOnly inicio, DateOnly fim)
    {
        var meses = new List<DateOnly>();
        var cursor = new DateOnly(inicio.Year, inicio.Month, 1);
        var limite = new DateOnly(fim.Year, fim.Month, 1);
        while (cursor <= limite)
        {
            meses.Add(cursor);
            cursor = cursor.AddMonths(1);
        }

        return meses.Count > 0 ? meses : [new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1)];
    }
}
