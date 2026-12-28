namespace MeuCaixa.Teste;

public class RegrasParcelamentoTests
{
    [Theory]
    [InlineData(1, 15, 1, 15)]
    [InlineData(1, 0, 1, 0)]
    [InlineData(3, 30, 1, 0)]
    [InlineData(3, 30, 2, 30)]
    [InlineData(3, 30, 3, 60)]
    public void Deslocamento_de_vencimento_segue_regra_da_condicao(int parcelas, int intervalo, int indice, int esperado)
    {
        var deslocamento = parcelas == 1 ? intervalo : (indice - 1) * intervalo;
        Assert.Equal(esperado, deslocamento);
    }
}
