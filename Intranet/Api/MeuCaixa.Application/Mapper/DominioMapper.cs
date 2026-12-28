using System.Text.Json;
using MeuCaixa.Application.Util;
using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.ViewModels;

namespace MeuCaixa.Application.Mapper;

public static class DominioMapper
{
    public static List<string> Permissoes(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public static string PermissoesJson(IEnumerable<string>? permissoes) =>
        JsonSerializer.Serialize(permissoes ?? []);

    public static PerfilViewModel ToView(Perfil item) => new()
    {
        Id = item.Id,
        Nome = item.Nome,
        Descricao = item.Descricao,
        Permissoes = Permissoes(item.PermissoesJson),
        Situacao = item.Situacao
    };

    public static UsuarioViewModel ToView(Usuario item) => new()
    {
        Id = item.Id,
        Nome = item.Nome,
        Usuario = item.Login,
        Email = item.Email,
        PerfilId = item.PerfilId,
        Situacao = item.Situacao
    };

    public static ClienteViewModel ToView(Cliente item) => new()
    {
        Id = item.Id,
        Nome = item.Nome,
        CpfCnpj = item.CpfCnpj,
        TipoPessoa = item.TipoPessoa,
        Telefone = item.Telefone,
        Whatsapp = item.Whatsapp,
        Email = item.Email,
        Cep = item.Cep,
        Endereco = item.Endereco,
        Numero = item.Numero,
        Complemento = item.Complemento,
        Bairro = item.Bairro,
        Cidade = item.Cidade,
        Estado = item.Estado,
        Observacoes = item.Observacoes,
        Situacao = item.Situacao,
        LimiteCredito = item.LimiteCredito,
        PrazoPadraoDias = item.PrazoPadraoDias
    };

    public static FornecedorViewModel ToView(Fornecedor item) => new()
    {
        Id = item.Id,
        Nome = item.Nome,
        CpfCnpj = item.CpfCnpj,
        Telefone = item.Telefone,
        Email = item.Email,
        Endereco = item.Endereco,
        Cidade = item.Cidade,
        Estado = item.Estado,
        Observacoes = item.Observacoes,
        Situacao = item.Situacao
    };

    public static ContaFinanceiraViewModel ToView(ContaFinanceira item, decimal? saldoAtual = null) => new()
    {
        Id = item.Id,
        Nome = item.Nome,
        Banco = item.Banco,
        Agencia = item.Agencia,
        Numero = item.Numero,
        Tipo = item.Tipo,
        SaldoInicial = item.SaldoInicial,
        Situacao = item.Situacao,
        SaldoAtual = saldoAtual
    };

    public static CategoriaViewModel ToView(Categoria item) => new()
    {
        Id = item.Id,
        Nome = item.Nome,
        Tipo = item.Tipo,
        Situacao = item.Situacao
    };

    public static CentroCustoViewModel ToView(CentroCusto item) => new()
    {
        Id = item.Id,
        Codigo = item.Codigo,
        Nome = item.Nome,
        Situacao = item.Situacao
    };

    public static FormaFinanceiraViewModel ToView(FormaPagamento item) => new()
    {
        Id = item.Id,
        Nome = item.Nome,
        Situacao = item.Situacao
    };

    public static FormaFinanceiraViewModel ToView(FormaRecebimento item) => new()
    {
        Id = item.Id,
        Nome = item.Nome,
        Situacao = item.Situacao
    };

    public static TipoDocumentoViewModel ToView(TipoDocumento item) => new()
    {
        Id = item.Id,
        Nome = item.Nome,
        Situacao = item.Situacao
    };

    public static CondicaoPagamentoViewModel ToView(CondicaoPagamento item) => new()
    {
        Id = item.Id,
        Nome = item.Nome,
        Parcelas = item.Parcelas,
        IntervaloDias = item.IntervaloDias,
        Situacao = item.Situacao
    };

    public static HistoricoItemViewModel ToView(HistoricoItem item) => new()
    {
        Id = item.Id,
        DataHora = item.DataHora.ToString("o"),
        Acao = item.Acao,
        Descricao = item.Descricao,
        Usuario = item.Usuario,
        Valor = item.Valor
    };

    public static LiquidacaoViewModel ToView(Liquidacao item) => new()
    {
        Id = item.Id,
        Data = Dinheiro.Iso(item.Data),
        Valor = item.Valor,
        Desconto = item.Desconto,
        Juros = item.Juros,
        Multa = item.Multa,
        ContaFinanceiraId = item.ContaFinanceiraId,
        FormaId = item.FormaId,
        Observacoes = item.Observacoes,
        Usuario = item.Usuario
    };

    public static TituloViewModel ToView(Titulo item, string? status = null) => new()
    {
        Id = item.Id,
        Tipo = item.Tipo,
        PessoaId = item.PessoaId,
        Descricao = item.Descricao,
        NumeroDocumento = item.NumeroDocumento,
        TipoDocumentoId = item.TipoDocumentoId,
        DataEmissao = Dinheiro.Iso(item.DataEmissao),
        DataVencimento = Dinheiro.Iso(item.DataVencimento),
        ValorOriginal = item.ValorOriginal,
        Desconto = item.Desconto,
        Juros = item.Juros,
        Multa = item.Multa,
        ValorTotal = item.ValorTotal,
        SaldoAberto = item.SaldoAberto,
        FormaId = item.FormaId,
        CategoriaId = item.CategoriaId,
        CentroCustoId = item.CentroCustoId,
        Observacoes = item.Observacoes,
        Cancelado = item.Cancelado,
        ParcelaNumero = item.ParcelaNumero,
        ParcelaTotal = item.ParcelaTotal,
        GrupoParcelasId = item.GrupoParcelasId,
        Liquidacoes = item.Liquidacoes.OrderBy(x => x.Data).Select(ToView).ToList(),
        Historico = item.Historico.OrderBy(x => x.DataHora).Select(ToView).ToList(),
        AutorizacaoCredito = item.AutorizacaoCredito,
        Status = status
    };

    public static MovimentacaoViewModel ToView(Movimentacao item) => new()
    {
        Id = item.Id,
        Data = Dinheiro.Iso(item.Data),
        Tipo = item.Tipo,
        Natureza = item.Natureza,
        Valor = item.Valor,
        Descricao = item.Descricao,
        Origem = item.Origem,
        TituloId = item.TituloId,
        ContaFinanceiraId = item.ContaFinanceiraId,
        CategoriaId = item.CategoriaId,
        Historico = item.Historico.OrderBy(x => x.DataHora).Select(ToView).ToList()
    };
}
