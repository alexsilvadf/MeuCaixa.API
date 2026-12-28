using MeuCaixa.Application.Services;
using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.Enums;

namespace MeuCaixa.Teste;

public class TituloStatusServiceTests
{
    private readonly TituloStatusService _status = new();

    [Fact]
    public void Titulo_vencido_quando_data_anterior_a_hoje_e_saldo_aberto()
    {
        var titulo = new Titulo
        {
            Tipo = TipoTitulo.Receber,
            DataVencimento = new DateOnly(2026, 12, 1),
            SaldoAberto = 100,
            Cancelado = false
        };

        Assert.Equal(StatusTitulo.Vencido, _status.Status(titulo, new DateOnly(2026, 12, 28)));
    }

    [Fact]
    public void Titulo_cancelado_nao_fica_pendente()
    {
        var titulo = new Titulo
        {
            Tipo = TipoTitulo.Receber,
            DataVencimento = new DateOnly(2026, 12, 1),
            SaldoAberto = 0,
            Cancelado = true
        };

        Assert.Equal(StatusTitulo.Cancelado, _status.Status(titulo, new DateOnly(2026, 12, 28)));
        Assert.False(_status.IsAberto(titulo));
    }

    [Fact]
    public void Liquidacao_parcial_mantem_saldo_e_status()
    {
        var titulo = new Titulo
        {
            Tipo = TipoTitulo.Receber,
            DataVencimento = new DateOnly(2026, 12, 30),
            ValorTotal = 2000,
            SaldoAberto = 1400,
            Liquidacoes = [new Liquidacao { Valor = 600 }]
        };

        Assert.Equal(StatusTitulo.ParcialmenteRecebido, _status.Status(titulo, new DateOnly(2026, 12, 28)));
        Assert.True(_status.IsAberto(titulo));
        Assert.False(_status.IsLiquidado(titulo));
    }
}
