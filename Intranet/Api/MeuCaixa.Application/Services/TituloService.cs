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

public class TituloService : ITituloService
{
    private readonly IRepositorioGenerico<Titulo> _titulos;
    private readonly IRepositorioGenerico<Movimentacao> _movimentacoes;
    private readonly IRepositorioGenerico<HistoricoItem> _historicos;
    private readonly IRepositorioGenerico<Liquidacao> _liquidacoes;
    private readonly IRepositorioGenerico<CondicaoPagamento> _condicoes;
    private readonly IRepositorioGenerico<Cliente> _clientes;
    private readonly IRepositorioGenerico<Fornecedor> _fornecedores;
    private readonly TituloStatusService _status;
    private readonly CreditoService _credito;
    private readonly IUsuarioAutenticadoService _usuario;
    private readonly IAutenticacaoService _autenticacao;

    public TituloService(
        IRepositorioGenerico<Titulo> titulos,
        IRepositorioGenerico<Movimentacao> movimentacoes,
        IRepositorioGenerico<HistoricoItem> historicos,
        IRepositorioGenerico<Liquidacao> liquidacoes,
        IRepositorioGenerico<CondicaoPagamento> condicoes,
        IRepositorioGenerico<Cliente> clientes,
        IRepositorioGenerico<Fornecedor> fornecedores,
        TituloStatusService status,
        CreditoService credito,
        IUsuarioAutenticadoService usuario,
        IAutenticacaoService autenticacao)
    {
        _titulos = titulos;
        _movimentacoes = movimentacoes;
        _historicos = historicos;
        _liquidacoes = liquidacoes;
        _condicoes = condicoes;
        _clientes = clientes;
        _fornecedores = fornecedores;
        _status = status;
        _credito = credito;
        _usuario = usuario;
        _autenticacao = autenticacao;
    }

    public async Task<List<TituloViewModel>> Listar(string tipo)
    {
        var lista = await Query(tipo).OrderBy(x => x.DataVencimento).ToListAsync();
        return lista.Select(x => DominioMapper.ToView(x, _status.Status(x))).ToList();
    }

    public async Task<TituloViewModel> Obter(string tipo, string id)
    {
        var titulo = await ObterEntidade(tipo, id);
        return DominioMapper.ToView(titulo, _status.Status(titulo));
    }

    public async Task<List<TituloViewModel>> PorPessoa(string tipo, string pessoaId)
    {
        var lista = await Query(tipo).Where(x => x.PessoaId == pessoaId).ToListAsync();
        return lista.Select(x => DominioMapper.ToView(x, _status.Status(x))).ToList();
    }

    public async Task<List<TituloViewModel>> Salvar(string tipo, TituloFormViewModel form, string? id = null)
    {
        ValidarFormulario(form);
        var valorTotal = _status.ValorTotal(form.ValorOriginal, form.Desconto, form.Juros, form.Multa);
        if (valorTotal < 0)
        {
            throw new MeuCaixaException("O valor total não pode ser negativo.");
        }

        await ValidarPessoa(tipo, form.PessoaId);

        if (tipo == TipoTitulo.Receber)
        {
            var validacao = await _credito.ValidarVendaPrazo(form.PessoaId, valorTotal, id);
            if (!validacao.Permitido && !form.AutorizacaoCredito)
            {
                throw new MeuCaixaException(validacao.Mensagem);
            }

            if (!validacao.Permitido && form.AutorizacaoCredito)
            {
                await GarantirAutorizacaoAdministrativa(form);
            }
        }

        if (!string.IsNullOrWhiteSpace(id))
        {
            var atual = await ObterEntidade(tipo, id);
            if (_status.IsLiquidado(atual))
            {
                throw new MeuCaixaException("Títulos liquidados não podem ser editados.");
            }

            if (atual.Cancelado)
            {
                throw new MeuCaixaException("Títulos cancelados não podem ser editados.");
            }

            var liquidado = _status.Liquidado(atual);
            if (valorTotal < liquidado)
            {
                throw new MeuCaixaException("O valor total não pode ser menor que o valor já liquidado.");
            }

            atual.PessoaId = form.PessoaId;
            atual.Descricao = form.Descricao.Trim();
            atual.NumeroDocumento = form.NumeroDocumento.Trim();
            atual.TipoDocumentoId = form.TipoDocumentoId;
            atual.DataEmissao = Dinheiro.ParseIso(form.DataEmissao);
            atual.DataVencimento = Dinheiro.ParseIso(form.DataVencimento);
            atual.ValorOriginal = Dinheiro.Round(form.ValorOriginal);
            atual.Desconto = Dinheiro.Round(form.Desconto);
            atual.Juros = Dinheiro.Round(form.Juros);
            atual.Multa = Dinheiro.Round(form.Multa);
            atual.ValorTotal = valorTotal;
            atual.SaldoAberto = Dinheiro.Round(valorTotal - liquidado);
            atual.FormaId = form.FormaId;
            atual.CategoriaId = form.CategoriaId;
            atual.CentroCustoId = form.CentroCustoId;
            atual.Observacoes = form.Observacoes ?? "";
            atual.AutorizacaoCredito = form.AutorizacaoCredito;
            atual.Historico.Add(Historico("Edição", "Título atualizado."));
            await _titulos.SalvarAsync();
            await SincronizarPrevisto(atual);
            await _titulos.SalvarAsync();
            return [DominioMapper.ToView(atual, _status.Status(atual))];
        }

        CondicaoPagamento? condicao = null;
        if (!string.IsNullOrWhiteSpace(form.CondicaoPagamentoId))
        {
            condicao = await _condicoes.IQueryable().FirstOrDefaultAsync(x => x.Id == form.CondicaoPagamentoId);
        }

        var parcelas = Math.Max(condicao?.Parcelas ?? 1, 1);
        var intervalo = condicao?.IntervaloDias ?? 0;
        var gerados = await GerarParcelasInterno(tipo, form, valorTotal, parcelas, intervalo);
        await _titulos.SalvarAsync();
        return gerados.Select(x => DominioMapper.ToView(x, _status.Status(x))).ToList();
    }

    public async Task Excluir(string tipo, string id)
    {
        var atual = await ObterEntidade(tipo, id);
        if (_status.IsLiquidado(atual))
        {
            throw new MeuCaixaException("Não é permitido excluir títulos liquidados.");
        }

        await RemoverTitulo(atual);
        await _titulos.SalvarAsync();
    }

    public async Task<TituloViewModel> Liquidar(string tipo, string id, LiquidacaoFormViewModel form)
    {
        var atual = await ObterEntidade(tipo, id);
        if (atual.Cancelado)
        {
            throw new MeuCaixaException("Título cancelado não pode ser liquidado.");
        }

        if (atual.SaldoAberto <= 0)
        {
            throw new MeuCaixaException("Este título já está liquidado.");
        }

        if (string.IsNullOrWhiteSpace(form.ContaFinanceiraId))
        {
            throw new MeuCaixaException("Selecione a conta financeira.");
        }

        if (string.IsNullOrWhiteSpace(form.FormaId))
        {
            throw new MeuCaixaException(tipo == TipoTitulo.Receber ? "Selecione a forma de recebimento." : "Selecione a forma de pagamento.");
        }

        var desconto = Dinheiro.Round(form.Desconto);
        var juros = Dinheiro.Round(form.Juros);
        var multa = Dinheiro.Round(form.Multa);
        var valor = Dinheiro.Round(form.Valor);
        if (valor < 0 || desconto < 0 || juros < 0 || multa < 0)
        {
            throw new MeuCaixaException("Não são permitidos valores negativos.");
        }

        var novoTotal = _status.ValorTotal(atual.ValorOriginal, atual.Desconto + desconto, atual.Juros + juros, atual.Multa + multa);
        var liquidadoAtual = _status.Liquidado(atual);
        var saldoAposAjuste = Dinheiro.Round(novoTotal - liquidadoAtual);
        if (valor <= 0)
        {
            throw new MeuCaixaException("Informe um valor maior que zero.");
        }

        if (valor > saldoAposAjuste)
        {
            throw new MeuCaixaException("O valor informado é superior ao saldo devedor do título.");
        }

        var data = Dinheiro.ParseIso(form.Data);
        if (data == default)
        {
            data = Dinheiro.Hoje();
        }

        var liquidacao = new Liquidacao
        {
            Id = Dinheiro.NovoId(),
            TituloId = atual.Id,
            Data = data,
            Valor = valor,
            Desconto = desconto,
            Juros = juros,
            Multa = multa,
            ContaFinanceiraId = form.ContaFinanceiraId,
            FormaId = form.FormaId,
            Observacoes = form.Observacoes ?? "",
            Usuario = _usuario.Nome
        };

        var saldoAberto = Dinheiro.Round(saldoAposAjuste - valor);
        var acao = saldoAberto <= 0
            ? tipo == TipoTitulo.Receber ? "Recebimento total" : "Pagamento total"
            : tipo == TipoTitulo.Receber ? "Recebimento parcial" : "Pagamento parcial";

        atual.Desconto = Dinheiro.Round(atual.Desconto + desconto);
        atual.Juros = Dinheiro.Round(atual.Juros + juros);
        atual.Multa = Dinheiro.Round(atual.Multa + multa);
        atual.ValorTotal = novoTotal;
        atual.SaldoAberto = saldoAberto;
        atual.Liquidacoes.Add(liquidacao);
        atual.Historico.Add(Historico(acao, $"{acao} de {Dinheiro.FormatBr(valor)}.", valor));

        await RegistrarMovimentacaoRealizada(atual, data, valor, form.ContaFinanceiraId);
        await SincronizarPrevisto(atual);
        await _titulos.SalvarAsync();
        return DominioMapper.ToView(atual, _status.Status(atual));
    }

    public async Task Cancelar(string tipo, string id)
    {
        var atual = await ObterEntidade(tipo, id);
        if (_status.IsLiquidado(atual))
        {
            throw new MeuCaixaException("Títulos liquidados não podem ser cancelados.");
        }

        atual.Cancelado = true;
        atual.SaldoAberto = 0;
        atual.Historico.Add(Historico("Cancelamento", "Título cancelado."));
        await RemoverPrevistos(atual.Id);
        await _titulos.SalvarAsync();
    }

    public async Task<List<TituloViewModel>> Parcelar(string tipo, string id, int quantidade, int intervaloDias)
    {
        var atual = await ObterEntidade(tipo, id);
        if (atual.Liquidacoes.Count > 0 || atual.Cancelado)
        {
            throw new MeuCaixaException("Somente títulos em aberto e sem liquidação podem ser parcelados.");
        }

        if (quantidade < 2)
        {
            throw new MeuCaixaException("Informe ao menos 2 parcelas.");
        }

        if (intervaloDias < 1)
        {
            throw new MeuCaixaException("O intervalo entre parcelas deve ser de pelo menos 1 dia.");
        }

        var form = new TituloFormViewModel
        {
            PessoaId = atual.PessoaId,
            Descricao = atual.Descricao,
            NumeroDocumento = atual.NumeroDocumento,
            TipoDocumentoId = atual.TipoDocumentoId,
            DataEmissao = Dinheiro.Iso(atual.DataEmissao),
            DataVencimento = Dinheiro.Iso(atual.DataVencimento),
            ValorOriginal = atual.ValorOriginal,
            Desconto = atual.Desconto,
            Juros = atual.Juros,
            Multa = atual.Multa,
            FormaId = atual.FormaId,
            CategoriaId = atual.CategoriaId,
            CentroCustoId = atual.CentroCustoId,
            Observacoes = atual.Observacoes,
            AutorizacaoCredito = true
        };

        var grupo = string.IsNullOrWhiteSpace(atual.GrupoParcelasId) ? atual.Id : atual.GrupoParcelasId;
        var valorTotal = atual.ValorTotal;
        await RemoverTitulo(atual);
        var gerados = await GerarParcelasInterno(tipo, form, valorTotal, quantidade, intervaloDias, grupo);
        await _titulos.SalvarAsync();
        return gerados.Select(x => DominioMapper.ToView(x, _status.Status(x))).ToList();
    }

    public async Task<TituloViewModel> Duplicar(string tipo, string id)
    {
        var atual = await ObterEntidade(tipo, id);
        var copia = new Titulo
        {
            Id = Dinheiro.NovoId(),
            Tipo = tipo,
            PessoaId = atual.PessoaId,
            Descricao = atual.Descricao,
            NumeroDocumento = $"{atual.NumeroDocumento}-C",
            TipoDocumentoId = atual.TipoDocumentoId,
            DataEmissao = Dinheiro.Hoje(),
            DataVencimento = atual.DataVencimento,
            ValorOriginal = atual.ValorOriginal,
            Desconto = atual.Desconto,
            Juros = atual.Juros,
            Multa = atual.Multa,
            ValorTotal = atual.ValorTotal,
            SaldoAberto = atual.ValorTotal,
            FormaId = atual.FormaId,
            CategoriaId = atual.CategoriaId,
            CentroCustoId = atual.CentroCustoId,
            Observacoes = atual.Observacoes,
            Cancelado = false,
            ParcelaNumero = 1,
            ParcelaTotal = 1,
            AutorizacaoCredito = false
        };
        copia.GrupoParcelasId = copia.Id;
        copia.Historico.Add(Historico("Duplicação", $"Título duplicado a partir de {atual.NumeroDocumento}."));

        if (tipo == TipoTitulo.Receber)
        {
            var validacao = await _credito.ValidarVendaPrazo(copia.PessoaId, copia.ValorTotal);
            if (!validacao.Permitido)
            {
                throw new MeuCaixaException(validacao.Mensagem);
            }
        }

        _titulos.Adicionar(copia);
        await SincronizarPrevisto(copia);
        await _titulos.SalvarAsync();
        return DominioMapper.ToView(copia, _status.Status(copia));
    }

    private async Task<List<Titulo>> GerarParcelasInterno(
        string tipo,
        TituloFormViewModel form,
        decimal valorTotal,
        int parcelas,
        int intervaloDias,
        string? grupoId = null)
    {
        var grupo = grupoId ?? Dinheiro.NovoId();
        var valorParcelaBase = Dinheiro.Round(valorTotal / parcelas);
        var gerados = new List<Titulo>();
        decimal acumulado = 0;
        var vencimentoBase = Dinheiro.ParseIso(form.DataVencimento);

        for (var i = 1; i <= parcelas; i++)
        {
            var valorParcela = i == parcelas ? Dinheiro.Round(valorTotal - acumulado) : valorParcelaBase;
            acumulado = Dinheiro.Round(acumulado + valorParcela);
            var deslocamentoDias = parcelas == 1 ? intervaloDias : (i - 1) * intervaloDias;
            var titulo = new Titulo
            {
                Id = Dinheiro.NovoId(),
                Tipo = tipo,
                PessoaId = form.PessoaId,
                Descricao = parcelas > 1 ? $"{form.Descricao.Trim()} ({i}/{parcelas})" : form.Descricao.Trim(),
                NumeroDocumento = parcelas > 1 ? $"{form.NumeroDocumento.Trim()}-{i}" : form.NumeroDocumento.Trim(),
                TipoDocumentoId = form.TipoDocumentoId,
                DataEmissao = Dinheiro.ParseIso(form.DataEmissao),
                DataVencimento = vencimentoBase.AddDays(deslocamentoDias),
                ValorOriginal = valorParcela,
                Desconto = 0,
                Juros = 0,
                Multa = 0,
                ValorTotal = valorParcela,
                SaldoAberto = valorParcela,
                FormaId = form.FormaId,
                CategoriaId = form.CategoriaId,
                CentroCustoId = form.CentroCustoId,
                Observacoes = form.Observacoes ?? "",
                Cancelado = false,
                ParcelaNumero = i,
                ParcelaTotal = parcelas,
                GrupoParcelasId = grupo,
                AutorizacaoCredito = form.AutorizacaoCredito
            };
            titulo.Historico.Add(Historico("Cadastro", parcelas > 1 ? $"Parcela {i}/{parcelas} gerada." : "Título cadastrado."));
            _titulos.Adicionar(titulo);
            await SincronizarPrevisto(titulo);
            gerados.Add(titulo);
        }

        return gerados;
    }

    private IQueryable<Titulo> Query(string tipo) =>
        _titulos.IQueryable()
            .Include(x => x.Liquidacoes)
            .Include(x => x.Historico)
            .Where(x => x.Tipo == tipo);

    private async Task<Titulo> ObterEntidade(string tipo, string id)
    {
        return await Query(tipo).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Título não encontrado.");
    }

    private async Task ValidarPessoa(string tipo, string pessoaId)
    {
        if (tipo == TipoTitulo.Receber)
        {
            if (!await _clientes.IQueryable().AnyAsync(x => x.Id == pessoaId))
            {
                throw new MeuCaixaException("Cliente não encontrado.");
            }
        }
        else if (!await _fornecedores.IQueryable().AnyAsync(x => x.Id == pessoaId))
        {
            throw new MeuCaixaException("Fornecedor não encontrado.");
        }
    }

    private async Task GarantirAutorizacaoAdministrativa(TituloFormViewModel form)
    {
        if (_usuario.IsAdministrador)
        {
            return;
        }

        var credencialInformada = !string.IsNullOrWhiteSpace(form.AutorizacaoUsuario)
                                  || !string.IsNullOrWhiteSpace(form.AutorizacaoSenha);
        if (!credencialInformada)
        {
            throw new MeuCaixaException("A autorização de crédito acima do limite é restrita ao Administrador.");
        }

        if (!await _autenticacao.ValidarAdministrador(form.AutorizacaoUsuario, form.AutorizacaoSenha))
        {
            throw new MeuCaixaException("Autorização administrativa inválida.");
        }
    }

    private static void ValidarFormulario(TituloFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.PessoaId))
        {
            throw new MeuCaixaException("Selecione o cliente ou fornecedor.");
        }

        if (string.IsNullOrWhiteSpace(form.Descricao))
        {
            throw new MeuCaixaException("Informe a descrição.");
        }

        if (string.IsNullOrWhiteSpace(form.NumeroDocumento))
        {
            throw new MeuCaixaException("Informe o número do documento.");
        }

        if (string.IsNullOrWhiteSpace(form.TipoDocumentoId) || string.IsNullOrWhiteSpace(form.FormaId) ||
            string.IsNullOrWhiteSpace(form.CategoriaId) || string.IsNullOrWhiteSpace(form.CentroCustoId))
        {
            throw new MeuCaixaException("Preencha tipo de documento, forma, categoria e centro de custo.");
        }

        if (Dinheiro.ParseIso(form.DataEmissao) == default || Dinheiro.ParseIso(form.DataVencimento) == default)
        {
            throw new MeuCaixaException("Informe as datas de emissão e vencimento.");
        }

        if (form.ValorOriginal < 0 || form.Desconto < 0 || form.Juros < 0 || form.Multa < 0)
        {
            throw new MeuCaixaException("Não são permitidos valores negativos.");
        }

        if (form.ValorOriginal <= 0)
        {
            throw new MeuCaixaException("O valor original deve ser maior que zero.");
        }
    }

    private HistoricoItem Historico(string acao, string descricao, decimal? valor = null) => new()
    {
        Id = Dinheiro.NovoId(),
        DataHora = DateTime.UtcNow,
        Acao = acao,
        Descricao = descricao,
        Usuario = string.IsNullOrWhiteSpace(_usuario.Nome) ? "Sistema" : _usuario.Nome,
        Valor = valor
    };

    private async Task RegistrarMovimentacaoRealizada(Titulo titulo, DateOnly data, decimal valor, string contaFinanceiraId)
    {
        var mov = new Movimentacao
        {
            Id = Dinheiro.NovoId(),
            Data = data,
            Tipo = titulo.Tipo == TipoTitulo.Receber ? TipoMovimentacao.Entrada : TipoMovimentacao.Saida,
            Natureza = NaturezaMovimentacao.Realizado,
            Valor = valor,
            Descricao = $"{(titulo.Tipo == TipoTitulo.Receber ? "Recebimento" : "Pagamento")} {titulo.NumeroDocumento}",
            Origem = titulo.Tipo == TipoTitulo.Receber ? "Recebimento" : "Pagamento",
            TituloId = titulo.Id,
            ContaFinanceiraId = contaFinanceiraId,
            CategoriaId = titulo.CategoriaId
        };
        mov.Historico.Add(Historico("Movimentação", "Movimentação realizada gerada pela liquidação.", valor));
        _movimentacoes.Adicionar(mov);
        await Task.CompletedTask;
    }

    private async Task SincronizarPrevisto(Titulo titulo)
    {
        await RemoverPrevistos(titulo.Id);
        if (!_status.IsAberto(titulo))
        {
            return;
        }

        var mov = new Movimentacao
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
        };
        mov.Historico.Add(Historico("Previsão", "Movimentação prevista atualizada pelo saldo em aberto.", titulo.SaldoAberto));
        _movimentacoes.Adicionar(mov);
    }

    private async Task RemoverPrevistos(string tituloId)
    {
        var previstos = await _movimentacoes.IQueryable()
            .Include(x => x.Historico)
            .Where(x => x.TituloId == tituloId && x.Natureza == NaturezaMovimentacao.Previsto)
            .ToListAsync();
        foreach (var item in previstos)
        {
            _movimentacoes.Deletar(item);
        }
    }

    private async Task RemoverTitulo(Titulo atual)
    {
        var movimentos = await _movimentacoes.IQueryable()
            .Include(x => x.Historico)
            .Where(x => x.TituloId == atual.Id)
            .ToListAsync();
        foreach (var mov in movimentos)
        {
            _movimentacoes.Deletar(mov);
        }

        foreach (var liq in atual.Liquidacoes.ToList())
        {
            _liquidacoes.Deletar(liq);
        }

        foreach (var hist in atual.Historico.ToList())
        {
            _historicos.Deletar(hist);
        }

        _titulos.Deletar(atual);
    }
}
