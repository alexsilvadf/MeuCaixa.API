using MeuCaixa.Application.Util;
using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.Enums;

namespace MeuCaixa.Application.Services;

public class TituloStatusService
{
    public string Status(Titulo titulo, DateOnly? hoje = null)
    {
        var data = hoje ?? Dinheiro.Hoje();
        if (titulo.Cancelado)
        {
            return StatusTitulo.Cancelado;
        }

        if (titulo.SaldoAberto <= 0)
        {
            return titulo.Tipo == TipoTitulo.Receber ? StatusTitulo.Recebido : StatusTitulo.Pago;
        }

        if (titulo.DataVencimento < data)
        {
            return StatusTitulo.Vencido;
        }

        if (titulo.Liquidacoes.Count > 0)
        {
            return titulo.Tipo == TipoTitulo.Receber ? StatusTitulo.ParcialmenteRecebido : StatusTitulo.ParcialmentePago;
        }

        return StatusTitulo.Pendente;
    }

    public bool IsAberto(Titulo titulo) => !titulo.Cancelado && titulo.SaldoAberto > 0;

    public bool IsLiquidado(Titulo titulo) => !titulo.Cancelado && titulo.SaldoAberto <= 0;

    public decimal ValorTotal(decimal valorOriginal, decimal desconto, decimal juros, decimal multa) =>
        Dinheiro.Round(valorOriginal - desconto + juros + multa);

    public decimal Liquidado(Titulo titulo) =>
        Dinheiro.Round(titulo.Liquidacoes.Sum(x => x.Valor));
}
