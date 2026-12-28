namespace MeuCaixa.Core.Enums;

public static class SituacaoCadastro
{
    public const string Ativo = "Ativo";
    public const string Inativo = "Inativo";
}

public static class TipoPessoa
{
    public const string Fisica = "Fisica";
    public const string Juridica = "Juridica";
}

public static class TipoTitulo
{
    public const string Receber = "receber";
    public const string Pagar = "pagar";
}

public static class StatusTitulo
{
    public const string Pendente = "Pendente";
    public const string ParcialmenteRecebido = "Parcialmente recebido";
    public const string ParcialmentePago = "Parcialmente pago";
    public const string Recebido = "Recebido";
    public const string Pago = "Pago";
    public const string Vencido = "Vencido";
    public const string Cancelado = "Cancelado";
}

public static class SituacaoCredito
{
    public const string Regular = "Regular";
    public const string Atencao = "Atenção";
    public const string Bloqueado = "Bloqueado";
    public const string Inadimplente = "Inadimplente";
}

public static class TipoMovimentacao
{
    public const string Entrada = "Entrada";
    public const string Saida = "Saida";
}

public static class NaturezaMovimentacao
{
    public const string Realizado = "Realizado";
    public const string Previsto = "Previsto";
}

public static class TipoCategoria
{
    public const string Receita = "Receita";
    public const string Despesa = "Despesa";
    public const string Ambos = "Ambos";
}

public static class VisaoFluxo
{
    public const string Diario = "diario";
    public const string Semanal = "semanal";
    public const string Mensal = "mensal";
    public const string Periodo = "periodo";
}
