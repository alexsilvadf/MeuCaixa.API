using MeuCaixa.Application.Interface;
using MeuCaixa.Application.Mapper;
using MeuCaixa.Application.Util;
using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.Enums;
using MeuCaixa.Core.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace MeuCaixa.Application.Services;

public class FluxoCaixaService : IFluxoCaixaService
{
    private readonly IRepositorioGenerico<Movimentacao> _movimentacoes;
    private readonly IRepositorioGenerico<Titulo> _titulos;
    private readonly IRepositorioGenerico<ContaFinanceira> _contas;
    private readonly TituloStatusService _status;

    public FluxoCaixaService(
        IRepositorioGenerico<Movimentacao> movimentacoes,
        IRepositorioGenerico<Titulo> titulos,
        IRepositorioGenerico<ContaFinanceira> contas,
        TituloStatusService status)
    {
        _movimentacoes = movimentacoes;
        _titulos = titulos;
        _contas = contas;
        _status = status;
    }

    public async Task<FluxoResumoViewModel> Consultar(string visao, string? referencia, string? inicio, string? fim)
    {
        await GarantirPrevistos();
        var hoje = Dinheiro.Hoje();
        var refData = string.IsNullOrWhiteSpace(referencia) ? hoje : Dinheiro.ParseIso(referencia);
        if (refData == default)
        {
            refData = hoje;
        }

        var periodo = PeriodoPorVisao(visao, refData, inicio, fim);
        var movimentos = await _movimentacoes.IQueryable().Include(x => x.Historico).ToListAsync();
        var movimentosPeriodo = movimentos
            .Where(x => x.Data >= periodo.Inicio && x.Data <= periodo.Fim)
            .OrderBy(x => x.Data).ThenBy(x => x.Descricao)
            .ToList();

        var contas = await _contas.SelecionarTodos();
        var saldoInicialContas = Dinheiro.Round(contas.Sum(x => x.SaldoInicial));
        var deltaAntes = movimentos.Where(x => x.Natureza == NaturezaMovimentacao.Realizado && x.Data < periodo.Inicio)
            .Sum(x => x.Tipo == TipoMovimentacao.Entrada ? x.Valor : -x.Valor);
        var saldoInicial = Dinheiro.Round(saldoInicialContas + deltaAntes);

        var realizados = movimentosPeriodo.Where(x => x.Natureza == NaturezaMovimentacao.Realizado).ToList();
        var entradas = Dinheiro.Round(realizados.Where(x => x.Tipo == TipoMovimentacao.Entrada).Sum(x => x.Valor));
        var saidas = Dinheiro.Round(realizados.Where(x => x.Tipo == TipoMovimentacao.Saida).Sum(x => x.Valor));
        var saldoFinal = Dinheiro.Round(saldoInicial + entradas - saidas);

        var titulos = await _titulos.IQueryable().Include(x => x.Liquidacoes).ToListAsync();
        var recebimentosPrevistos = Dinheiro.Round(titulos.Where(x => x.Tipo == TipoTitulo.Receber && _status.IsAberto(x) && x.DataVencimento >= periodo.Inicio && x.DataVencimento <= periodo.Fim).Sum(x => x.SaldoAberto));
        var pagamentosPrevistos = Dinheiro.Round(titulos.Where(x => x.Tipo == TipoTitulo.Pagar && _status.IsAberto(x) && x.DataVencimento >= periodo.Inicio && x.DataVencimento <= periodo.Fim).Sum(x => x.SaldoAberto));

        return new FluxoResumoViewModel
        {
            SaldoInicial = saldoInicial,
            EntradasRealizadas = entradas,
            SaidasRealizadas = saidas,
            SaldoFinal = saldoFinal,
            RecebimentosPrevistos = recebimentosPrevistos,
            PagamentosPrevistos = pagamentosPrevistos,
            SaldoProjetado = Dinheiro.Round(saldoFinal + recebimentosPrevistos - pagamentosPrevistos),
            Movimentacoes = movimentosPeriodo.Select(DominioMapper.ToView).ToList()
        };
    }

    public async Task GarantirPrevistos()
    {
        var previstos = await _movimentacoes.IQueryable()
            .Where(x => x.Natureza == NaturezaMovimentacao.Previsto && x.TituloId != "")
            .Select(x => x.TituloId)
            .ToListAsync();
        var atuais = previstos.ToHashSet();
        var titulos = await _titulos.IQueryable().Include(x => x.Liquidacoes).ToListAsync();
        var faltantes = titulos.Where(x => _status.IsAberto(x) && !atuais.Contains(x.Id)).ToList();
        foreach (var titulo in faltantes)
        {
            _movimentacoes.Adicionar(new Movimentacao
            {
                Id = Dinheiro.NovoId(),
                Data = titulo.DataVencimento,
                Tipo = titulo.Tipo == TipoTitulo.Receber ? TipoMovimentacao.Entrada : TipoMovimentacao.Saida,
                Natureza = NaturezaMovimentacao.Previsto,
                Valor = titulo.SaldoAberto,
                Descricao = $"{(titulo.Tipo == TipoTitulo.Receber ? "Recebimento" : "Pagamento")} previsto {titulo.NumeroDocumento}",
                Origem = titulo.Tipo == TipoTitulo.Receber ? "Recebimento" : "Pagamento",
                TituloId = titulo.Id,
                ContaFinanceiraId = "",
                CategoriaId = titulo.CategoriaId
            });
        }

        if (faltantes.Count > 0)
        {
            await _movimentacoes.SalvarAsync();
        }
    }

    private static (DateOnly Inicio, DateOnly Fim) PeriodoPorVisao(string visao, DateOnly referencia, string? inicio, string? fim)
    {
        if (string.Equals(visao, VisaoFluxo.Diario, StringComparison.OrdinalIgnoreCase))
        {
            return (referencia, referencia);
        }

        if (string.Equals(visao, VisaoFluxo.Semanal, StringComparison.OrdinalIgnoreCase))
        {
            var diff = referencia.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)referencia.DayOfWeek;
            var inicioSemana = referencia.AddDays(diff);
            return (inicioSemana, inicioSemana.AddDays(6));
        }

        if (string.Equals(visao, VisaoFluxo.Mensal, StringComparison.OrdinalIgnoreCase))
        {
            var inicioMes = new DateOnly(referencia.Year, referencia.Month, 1);
            var fimMes = new DateOnly(referencia.Year, referencia.Month, DateTime.DaysInMonth(referencia.Year, referencia.Month));
            return (inicioMes, fimMes);
        }

        var ini = string.IsNullOrWhiteSpace(inicio) ? referencia : Dinheiro.ParseIso(inicio);
        var end = string.IsNullOrWhiteSpace(fim) ? referencia : Dinheiro.ParseIso(fim);
        return (ini == default ? referencia : ini, end == default ? referencia : end);
    }
}
