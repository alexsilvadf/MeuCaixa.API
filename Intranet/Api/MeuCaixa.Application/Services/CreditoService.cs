using MeuCaixa.Application.Interface;
using MeuCaixa.Application.Mapper;
using MeuCaixa.Application.Util;
using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.Enums;
using MeuCaixa.Core.Excecao;
using MeuCaixa.Core.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace MeuCaixa.Application.Services;

public class CreditoService : ICreditoService
{
    private readonly IRepositorioGenerico<Cliente> _clientes;
    private readonly IRepositorioGenerico<Titulo> _titulos;
    private readonly TituloStatusService _status;

    public CreditoService(
        IRepositorioGenerico<Cliente> clientes,
        IRepositorioGenerico<Titulo> titulos,
        TituloStatusService status)
    {
        _clientes = clientes;
        _titulos = titulos;
        _status = status;
    }

    public async Task<CreditoClienteViewModel> Calcular(string clienteId)
    {
        var cliente = await _clientes.IQueryable().FirstOrDefaultAsync(x => x.Id == clienteId)
            ?? throw new MeuCaixaException("Cliente não encontrado.");
        return await Calcular(cliente);
    }

    public async Task<CreditoClienteViewModel> Calcular(Cliente cliente)
    {
        var titulos = await TitulosAbertos(cliente.Id);
        var utilizado = Dinheiro.Round(titulos.Sum(x => x.SaldoAberto));
        var disponivel = Dinheiro.Round(cliente.LimiteCredito - utilizado);
        var inadimplente = titulos.Any(x => _status.Status(x) == StatusTitulo.Vencido);
        var situacao = SituacaoCredito.Regular;
        if (inadimplente)
        {
            situacao = SituacaoCredito.Inadimplente;
        }
        else if (disponivel <= 0)
        {
            situacao = SituacaoCredito.Bloqueado;
        }
        else if (cliente.LimiteCredito > 0 && utilizado / cliente.LimiteCredito >= 0.8m)
        {
            situacao = SituacaoCredito.Atencao;
        }

        return new CreditoClienteViewModel
        {
            Limite = cliente.LimiteCredito,
            Utilizado = utilizado,
            Disponivel = disponivel,
            PrazoPadraoDias = cliente.PrazoPadraoDias,
            Situacao = situacao
        };
    }

    public async Task<(bool Permitido, CreditoClienteViewModel Credito, string Mensagem)> ValidarVendaPrazo(
        string clienteId, decimal valor, string? tituloAtualId = null)
    {
        var cliente = await _clientes.IQueryable().FirstOrDefaultAsync(x => x.Id == clienteId);
        if (cliente == null)
        {
            return (false, new CreditoClienteViewModel { Situacao = SituacaoCredito.Bloqueado }, "Cliente não encontrado.");
        }

        if (cliente.Situacao != SituacaoCadastro.Ativo)
        {
            return (false, await Calcular(cliente), "Cliente inativo não pode receber venda a prazo.");
        }

        var credito = await Calcular(cliente);
        Titulo? tituloAtual = null;
        if (!string.IsNullOrWhiteSpace(tituloAtualId))
        {
            tituloAtual = await _titulos.IQueryable()
                .Include(x => x.Liquidacoes)
                .FirstOrDefaultAsync(x => x.Id == tituloAtualId);
        }

        var saldoAtual = tituloAtual != null && _status.IsAberto(tituloAtual) ? tituloAtual.SaldoAberto : 0;
        var disponivelAjustado = Dinheiro.Round(credito.Disponivel + saldoAtual);
        if (valor > disponivelAjustado)
        {
            return (false, credito, $"A venda ultrapassa o crédito disponível de {Dinheiro.FormatBr(disponivelAjustado)}.");
        }

        return (true, credito, string.Empty);
    }

    public async Task<List<TituloViewModel>> TitulosCliente(string clienteId)
    {
        var titulos = await _titulos.IQueryable()
            .Include(x => x.Liquidacoes)
            .Include(x => x.Historico)
            .Where(x => x.Tipo == TipoTitulo.Receber && x.PessoaId == clienteId)
            .ToListAsync();
        return titulos.Select(x => DominioMapper.ToView(x, _status.Status(x))).ToList();
    }

    private async Task<List<Titulo>> TitulosAbertos(string clienteId)
    {
        var titulos = await _titulos.IQueryable()
            .Include(x => x.Liquidacoes)
            .Where(x => x.Tipo == TipoTitulo.Receber && x.PessoaId == clienteId)
            .ToListAsync();
        return titulos.Where(_status.IsAberto).ToList();
    }
}
