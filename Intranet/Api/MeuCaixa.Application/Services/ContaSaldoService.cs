using MeuCaixa.Application.Util;
using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.Enums;
using MeuCaixa.Core.Interface;
using Microsoft.EntityFrameworkCore;

namespace MeuCaixa.Application.Services;

public class ContaSaldoService
{
    private readonly IRepositorioGenerico<ContaFinanceira> _contas;
    private readonly IRepositorioGenerico<Movimentacao> _movimentacoes;

    public ContaSaldoService(
        IRepositorioGenerico<ContaFinanceira> contas,
        IRepositorioGenerico<Movimentacao> movimentacoes)
    {
        _contas = contas;
        _movimentacoes = movimentacoes;
    }

    public async Task<decimal> SaldoAtual(string contaId)
    {
        var conta = await _contas.IQueryable().FirstOrDefaultAsync(x => x.Id == contaId);
        if (conta == null)
        {
            return 0;
        }

        var movimentos = await _movimentacoes.IQueryable()
            .Where(x => x.ContaFinanceiraId == contaId && x.Natureza == NaturezaMovimentacao.Realizado)
            .ToListAsync();
        var entradas = movimentos.Where(x => x.Tipo == TipoMovimentacao.Entrada).Sum(x => x.Valor);
        var saidas = movimentos.Where(x => x.Tipo == TipoMovimentacao.Saida).Sum(x => x.Valor);
        return Dinheiro.Round(conta.SaldoInicial + entradas - saidas);
    }

    public async Task<decimal> SaldoDisponivelTotal()
    {
        var contas = await _contas.IQueryable().Where(x => x.Situacao == SituacaoCadastro.Ativo).ToListAsync();
        decimal total = 0;
        foreach (var conta in contas)
        {
            total += await SaldoAtual(conta.Id);
        }

        return Dinheiro.Round(total);
    }
}
