using MeuCaixa.Application.Interface;
using MeuCaixa.Application.Util;
using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.Enums;
using MeuCaixa.Core.Excecao;
using MeuCaixa.Core.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace MeuCaixa.Application.Services;

public class RelatorioService : IRelatorioService
{
    private readonly IRepositorioGenerico<Titulo> _titulos;
    private readonly IRepositorioGenerico<Movimentacao> _movimentacoes;
    private readonly IRepositorioGenerico<Cliente> _clientes;
    private readonly IRepositorioGenerico<Fornecedor> _fornecedores;
    private readonly IRepositorioGenerico<Categoria> _categorias;
    private readonly IRepositorioGenerico<ContaFinanceira> _contas;
    private readonly TituloStatusService _status;
    private readonly CreditoService _credito;
    private readonly ContaSaldoService _saldos;

    public RelatorioService(
        IRepositorioGenerico<Titulo> titulos,
        IRepositorioGenerico<Movimentacao> movimentacoes,
        IRepositorioGenerico<Cliente> clientes,
        IRepositorioGenerico<Fornecedor> fornecedores,
        IRepositorioGenerico<Categoria> categorias,
        IRepositorioGenerico<ContaFinanceira> contas,
        TituloStatusService status,
        CreditoService credito,
        ContaSaldoService saldos)
    {
        _titulos = titulos;
        _movimentacoes = movimentacoes;
        _clientes = clientes;
        _fornecedores = fornecedores;
        _categorias = categorias;
        _contas = contas;
        _status = status;
        _credito = credito;
        _saldos = saldos;
    }

    public async Task<RelatorioResultadoViewModel> Gerar(string id, RelatorioFiltroViewModel filtro)
    {
        NormalizarFiltro(filtro);
        return id switch
        {
            "receber" => await Titulos("Contas a receber", await FiltrarTitulos(TipoTitulo.Receber, filtro), "Cliente"),
            "pagar" => await Titulos("Contas a pagar", await FiltrarTitulos(TipoTitulo.Pagar, filtro), "Fornecedor"),
            "vencidos" => await Vencidos(filtro),
            "recebidos" => await Liquidados("Títulos recebidos", TipoTitulo.Receber, filtro),
            "pagos" => await Liquidados("Títulos pagos", TipoTitulo.Pagar, filtro),
            "fluxo" => await Fluxo(filtro),
            "extrato" => await Extrato(filtro),
            "credito" => await PosicaoCredito(filtro),
            "inadimplencia" => await Inadimplencia(filtro),
            "categorias" => await PorCategoria(filtro),
            "contas" => await PorConta(filtro),
            _ => throw new MeuCaixaException("Relatório não encontrado.")
        };
    }

    private async Task<RelatorioResultadoViewModel> Titulos(string titulo, List<Titulo> lista, string pessoaLabel)
    {
        var linhas = new List<Dictionary<string, object?>>();
        foreach (var item in lista)
        {
            linhas.Add(new Dictionary<string, object?>
            {
                ["documento"] = item.NumeroDocumento,
                ["pessoa"] = await NomePessoa(item),
                ["descricao"] = item.Descricao,
                ["vencimento"] = item.DataVencimento.ToString("dd/MM/yyyy"),
                ["vencimentoIso"] = Dinheiro.Iso(item.DataVencimento),
                ["status"] = _status.Status(item),
                ["valor"] = item.ValorTotal,
                ["saldo"] = item.SaldoAberto,
                ["categoria"] = await NomeCategoria(item.CategoriaId)
            });
        }

        return new RelatorioResultadoViewModel
        {
            Titulo = titulo,
            Colunas =
            [
                Col("documento", "Documento"),
                Col("pessoa", pessoaLabel),
                Col("descricao", "Descrição"),
                Col("vencimento", "Vencimento", "data"),
                Col("status", "Status", "status"),
                Col("categoria", "Categoria"),
                Col("valor", "Valor", "moeda"),
                Col("saldo", "Saldo", "moeda")
            ],
            Linhas = linhas,
            Totais = new Dictionary<string, decimal>
            {
                ["valor"] = Dinheiro.Round(lista.Sum(x => x.ValorTotal)),
                ["saldo"] = Dinheiro.Round(lista.Sum(x => x.SaldoAberto))
            }
        };
    }

    private async Task<RelatorioResultadoViewModel> Vencidos(RelatorioFiltroViewModel filtro)
    {
        var receber = (await FiltrarTitulos(TipoTitulo.Receber, filtro)).Where(x => _status.Status(x) == StatusTitulo.Vencido).ToList();
        var pagar = (await FiltrarTitulos(TipoTitulo.Pagar, filtro)).Where(x => _status.Status(x) == StatusTitulo.Vencido).ToList();
        var linhas = new List<Dictionary<string, object?>>();
        foreach (var item in receber)
        {
            linhas.Add(await LinhaVencido(item, "Receber"));
        }

        foreach (var item in pagar)
        {
            linhas.Add(await LinhaVencido(item, "Pagar"));
        }

        return new RelatorioResultadoViewModel
        {
            Titulo = "Títulos vencidos",
            Colunas =
            [
                Col("tipo", "Tipo"),
                Col("documento", "Documento"),
                Col("pessoa", "Cliente/Fornecedor"),
                Col("vencimento", "Vencimento"),
                Col("saldo", "Saldo", "moeda")
            ],
            Linhas = linhas,
            Totais = new Dictionary<string, decimal>
            {
                ["saldo"] = Dinheiro.Round(receber.Concat(pagar).Sum(x => x.SaldoAberto))
            }
        };
    }

    private async Task<RelatorioResultadoViewModel> Liquidados(string titulo, string tipo, RelatorioFiltroViewModel filtro)
    {
        var lista = (await FiltrarTitulos(tipo, filtro)).Where(_status.IsLiquidado).ToList();
        var inicio = Dinheiro.ParseIso(filtro.Inicio);
        var fim = Dinheiro.ParseIso(filtro.Fim);
        var linhas = new List<Dictionary<string, object?>>();
        foreach (var item in lista)
        {
            foreach (var liq in item.Liquidacoes.Where(x => x.Data >= inicio && x.Data <= fim))
            {
                if (!string.IsNullOrWhiteSpace(filtro.ContaFinanceiraId) && liq.ContaFinanceiraId != filtro.ContaFinanceiraId)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(filtro.FormaId) && liq.FormaId != filtro.FormaId)
                {
                    continue;
                }

                linhas.Add(new Dictionary<string, object?>
                {
                    ["documento"] = item.NumeroDocumento,
                    ["pessoa"] = await NomePessoa(item),
                    ["data"] = liq.Data.ToString("dd/MM/yyyy"),
                    ["conta"] = await NomeConta(liq.ContaFinanceiraId),
                    ["valor"] = liq.Valor
                });
            }
        }

        return new RelatorioResultadoViewModel
        {
            Titulo = titulo,
            Colunas =
            [
                Col("documento", "Documento"),
                Col("pessoa", tipo == TipoTitulo.Receber ? "Cliente" : "Fornecedor"),
                Col("data", "Data"),
                Col("conta", "Conta"),
                Col("valor", "Valor", "moeda")
            ],
            Linhas = linhas,
            Totais = new Dictionary<string, decimal>
            {
                ["valor"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["valor"] ?? 0)))
            }
        };
    }

    private async Task<RelatorioResultadoViewModel> Fluxo(RelatorioFiltroViewModel filtro)
    {
        var movimentos = await FiltrarMovimentos(filtro);
        var linhas = movimentos.Select(item => new Dictionary<string, object?>
        {
            ["data"] = item.Data.ToString("dd/MM/yyyy"),
            ["natureza"] = item.Natureza,
            ["tipo"] = item.Tipo == TipoMovimentacao.Entrada ? "Entrada" : "Saída",
            ["descricao"] = item.Descricao,
            ["origem"] = item.Origem,
            ["valor"] = item.Valor
        }).ToList();
        var realizados = movimentos.Where(x => x.Natureza == NaturezaMovimentacao.Realizado).ToList();
        return new RelatorioResultadoViewModel
        {
            Titulo = "Fluxo de caixa",
            Colunas =
            [
                Col("data", "Data"),
                Col("natureza", "Natureza"),
                Col("tipo", "Tipo"),
                Col("descricao", "Descrição"),
                Col("origem", "Origem"),
                Col("valor", "Valor", "moeda")
            ],
            Linhas = linhas,
            Totais = new Dictionary<string, decimal>
            {
                ["entradas"] = Dinheiro.Round(realizados.Where(x => x.Tipo == TipoMovimentacao.Entrada).Sum(x => x.Valor)),
                ["saidas"] = Dinheiro.Round(realizados.Where(x => x.Tipo == TipoMovimentacao.Saida).Sum(x => x.Valor))
            }
        };
    }

    private async Task<RelatorioResultadoViewModel> Extrato(RelatorioFiltroViewModel filtro)
    {
        var movimentos = (await FiltrarMovimentos(filtro)).Where(x => x.Natureza == NaturezaMovimentacao.Realizado).ToList();
        decimal saldo = 0;
        var inicio = Dinheiro.ParseIso(filtro.Inicio);
        if (!string.IsNullOrWhiteSpace(filtro.ContaFinanceiraId))
        {
            var conta = await _contas.IQueryable().FirstOrDefaultAsync(x => x.Id == filtro.ContaFinanceiraId);
            saldo = conta?.SaldoInicial ?? 0;
            var anteriores = await _movimentacoes.IQueryable()
                .Where(x => x.Natureza == NaturezaMovimentacao.Realizado && x.ContaFinanceiraId == filtro.ContaFinanceiraId && x.Data < inicio)
                .ToListAsync();
            saldo = Dinheiro.Round(saldo + anteriores.Sum(x => x.Tipo == TipoMovimentacao.Entrada ? x.Valor : -x.Valor));
        }

        var linhas = new List<Dictionary<string, object?>>();
        foreach (var item in movimentos)
        {
            saldo = Dinheiro.Round(saldo + (item.Tipo == TipoMovimentacao.Entrada ? item.Valor : -item.Valor));
            linhas.Add(new Dictionary<string, object?>
            {
                ["data"] = item.Data.ToString("dd/MM/yyyy"),
                ["conta"] = await NomeConta(item.ContaFinanceiraId),
                ["descricao"] = item.Descricao,
                ["entrada"] = item.Tipo == TipoMovimentacao.Entrada ? item.Valor : 0,
                ["saida"] = item.Tipo == TipoMovimentacao.Saida ? item.Valor : 0,
                ["saldo"] = saldo
            });
        }

        return new RelatorioResultadoViewModel
        {
            Titulo = "Extrato financeiro",
            Colunas =
            [
                Col("data", "Data"),
                Col("conta", "Conta"),
                Col("descricao", "Descrição"),
                Col("entrada", "Entrada", "moeda"),
                Col("saida", "Saída", "moeda"),
                Col("saldo", "Saldo", "moeda")
            ],
            Linhas = linhas,
            Totais = new Dictionary<string, decimal>
            {
                ["entrada"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["entrada"] ?? 0))),
                ["saida"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["saida"] ?? 0)))
            }
        };
    }

    private async Task<RelatorioResultadoViewModel> PosicaoCredito(RelatorioFiltroViewModel filtro)
    {
        var clientes = await _clientes.IQueryable()
            .Where(x => string.IsNullOrWhiteSpace(filtro.ClienteId) || x.Id == filtro.ClienteId)
            .OrderBy(x => x.Nome)
            .ToListAsync();
        var linhas = new List<Dictionary<string, object?>>();
        foreach (var cliente in clientes)
        {
            var credito = await _credito.Calcular(cliente.Id);
            linhas.Add(new Dictionary<string, object?>
            {
                ["cliente"] = cliente.Nome,
                ["limite"] = credito.Limite,
                ["utilizado"] = credito.Utilizado,
                ["disponivel"] = credito.Disponivel,
                ["prazo"] = credito.PrazoPadraoDias,
                ["situacao"] = credito.Situacao
            });
        }

        return new RelatorioResultadoViewModel
        {
            Titulo = "Posição de crédito dos clientes",
            Colunas =
            [
                Col("cliente", "Cliente"),
                Col("limite", "Limite", "moeda"),
                Col("utilizado", "Utilizado", "moeda"),
                Col("disponivel", "Disponível", "moeda"),
                Col("prazo", "Prazo (dias)"),
                Col("situacao", "Situação", "status")
            ],
            Linhas = linhas,
            Totais = new Dictionary<string, decimal>
            {
                ["limite"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["limite"] ?? 0))),
                ["utilizado"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["utilizado"] ?? 0))),
                ["disponivel"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["disponivel"] ?? 0)))
            }
        };
    }

    private async Task<RelatorioResultadoViewModel> Inadimplencia(RelatorioFiltroViewModel filtro)
    {
        var inicio = Dinheiro.ParseIso(filtro.Inicio);
        var fim = Dinheiro.ParseIso(filtro.Fim);
        var vencidos = (await _titulos.IQueryable().Include(x => x.Liquidacoes).Where(x => x.Tipo == TipoTitulo.Receber).ToListAsync())
            .Where(x => _status.Status(x) == StatusTitulo.Vencido)
            .Where(x => string.IsNullOrWhiteSpace(filtro.ClienteId) || x.PessoaId == filtro.ClienteId)
            .Where(x => x.DataVencimento >= inicio && x.DataVencimento <= fim)
            .ToList();

        var grupos = new Dictionary<string, (string Cliente, int Quantidade, decimal Saldo)>();
        foreach (var titulo in vencidos)
        {
            var nome = await NomePessoa(titulo);
            if (!grupos.TryGetValue(titulo.PessoaId, out var atual))
            {
                atual = (nome, 0, 0);
            }

            atual.Quantidade += 1;
            atual.Saldo = Dinheiro.Round(atual.Saldo + titulo.SaldoAberto);
            grupos[titulo.PessoaId] = atual;
        }

        var linhas = grupos.Values.Select(item => new Dictionary<string, object?>
        {
            ["cliente"] = item.Cliente,
            ["quantidade"] = item.Quantidade,
            ["saldo"] = item.Saldo
        }).ToList();

        return new RelatorioResultadoViewModel
        {
            Titulo = "Inadimplência por cliente",
            Colunas =
            [
                Col("cliente", "Cliente"),
                Col("quantidade", "Títulos vencidos"),
                Col("saldo", "Saldo vencido", "moeda")
            ],
            Linhas = linhas,
            Totais = new Dictionary<string, decimal>
            {
                ["quantidade"] = linhas.Sum(x => Convert.ToDecimal(x["quantidade"] ?? 0)),
                ["saldo"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["saldo"] ?? 0)))
            },
            Subtotais = linhas.Select(item => new RelatorioSubtotalViewModel
            {
                Grupo = Convert.ToString(item["cliente"]) ?? "",
                Totais = new Dictionary<string, decimal> { ["saldo"] = Convert.ToDecimal(item["saldo"] ?? 0) }
            }).ToList()
        };
    }

    private async Task<RelatorioResultadoViewModel> PorCategoria(RelatorioFiltroViewModel filtro)
    {
        var movimentos = (await FiltrarMovimentos(filtro)).Where(x => x.Natureza == NaturezaMovimentacao.Realizado).ToList();
        var grupos = new Dictionary<string, (string Categoria, decimal Receitas, decimal Despesas)>();
        foreach (var mov in movimentos)
        {
            var nome = await NomeCategoria(mov.CategoriaId);
            if (string.IsNullOrWhiteSpace(nome))
            {
                nome = "Sem categoria";
            }

            if (!grupos.TryGetValue(nome, out var atual))
            {
                atual = (nome, 0, 0);
            }

            if (mov.Tipo == TipoMovimentacao.Entrada)
            {
                atual.Receitas = Dinheiro.Round(atual.Receitas + mov.Valor);
            }
            else
            {
                atual.Despesas = Dinheiro.Round(atual.Despesas + mov.Valor);
            }

            grupos[nome] = atual;
        }

        var linhas = grupos.Values.Select(item => new Dictionary<string, object?>
        {
            ["categoria"] = item.Categoria,
            ["receitas"] = item.Receitas,
            ["despesas"] = item.Despesas,
            ["resultado"] = Dinheiro.Round(item.Receitas - item.Despesas)
        }).ToList();

        return new RelatorioResultadoViewModel
        {
            Titulo = "Receitas e despesas por categoria",
            Colunas =
            [
                Col("categoria", "Categoria"),
                Col("receitas", "Receitas", "moeda"),
                Col("despesas", "Despesas", "moeda"),
                Col("resultado", "Resultado", "moeda")
            ],
            Linhas = linhas,
            Totais = new Dictionary<string, decimal>
            {
                ["receitas"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["receitas"] ?? 0))),
                ["despesas"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["despesas"] ?? 0))),
                ["resultado"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["resultado"] ?? 0)))
            }
        };
    }

    private async Task<RelatorioResultadoViewModel> PorConta(RelatorioFiltroViewModel filtro)
    {
        var movimentos = await FiltrarMovimentos(filtro);
        var linhas = new List<Dictionary<string, object?>>();
        foreach (var item in movimentos)
        {
            var nome = await NomeConta(item.ContaFinanceiraId);
            linhas.Add(new Dictionary<string, object?>
            {
                ["conta"] = string.IsNullOrWhiteSpace(nome) ? "Não informada" : nome,
                ["data"] = item.Data.ToString("dd/MM/yyyy"),
                ["natureza"] = item.Natureza,
                ["descricao"] = item.Descricao,
                ["valor"] = item.Tipo == TipoMovimentacao.Entrada ? item.Valor : -item.Valor
            });
        }

        var contas = await _contas.SelecionarTodos();
        var subtotais = new List<RelatorioSubtotalViewModel>();
        foreach (var conta in contas)
        {
            subtotais.Add(new RelatorioSubtotalViewModel
            {
                Grupo = conta.Nome,
                Totais = new Dictionary<string, decimal> { ["saldoAtual"] = await _saldos.SaldoAtual(conta.Id) }
            });
        }

        return new RelatorioResultadoViewModel
        {
            Titulo = "Movimentações por conta financeira",
            Colunas =
            [
                Col("conta", "Conta"),
                Col("data", "Data"),
                Col("natureza", "Natureza"),
                Col("descricao", "Descrição"),
                Col("valor", "Valor", "moeda")
            ],
            Linhas = linhas,
            Totais = new Dictionary<string, decimal>
            {
                ["valor"] = Dinheiro.Round(linhas.Sum(x => Convert.ToDecimal(x["valor"] ?? 0)))
            },
            Subtotais = subtotais
        };
    }

    private async Task<List<Titulo>> FiltrarTitulos(string tipo, RelatorioFiltroViewModel filtro)
    {
        var inicio = Dinheiro.ParseIso(filtro.Inicio);
        var fim = Dinheiro.ParseIso(filtro.Fim);
        var lista = await _titulos.IQueryable().Include(x => x.Liquidacoes).Where(x => x.Tipo == tipo).ToListAsync();
        return lista.Where(item =>
        {
            if (item.DataVencimento < inicio || item.DataVencimento > fim)
            {
                return false;
            }

            if (tipo == TipoTitulo.Receber && !string.IsNullOrWhiteSpace(filtro.ClienteId) && item.PessoaId != filtro.ClienteId)
            {
                return false;
            }

            if (tipo == TipoTitulo.Pagar && !string.IsNullOrWhiteSpace(filtro.FornecedorId) && item.PessoaId != filtro.FornecedorId)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filtro.Status) && _status.Status(item) != filtro.Status)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filtro.CategoriaId) && item.CategoriaId != filtro.CategoriaId)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filtro.CentroCustoId) && item.CentroCustoId != filtro.CentroCustoId)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filtro.FormaId) && item.FormaId != filtro.FormaId)
            {
                return false;
            }

            return true;
        }).ToList();
    }

    private async Task<List<Movimentacao>> FiltrarMovimentos(RelatorioFiltroViewModel filtro)
    {
        var inicio = Dinheiro.ParseIso(filtro.Inicio);
        var fim = Dinheiro.ParseIso(filtro.Fim);
        return await _movimentacoes.IQueryable()
            .Where(x => x.Data >= inicio && x.Data <= fim)
            .Where(x => string.IsNullOrWhiteSpace(filtro.ContaFinanceiraId) || x.ContaFinanceiraId == filtro.ContaFinanceiraId)
            .Where(x => string.IsNullOrWhiteSpace(filtro.CategoriaId) || x.CategoriaId == filtro.CategoriaId)
            .OrderBy(x => x.Data)
            .ToListAsync();
    }

    private async Task<Dictionary<string, object?>> LinhaVencido(Titulo item, string tipo) => new()
    {
        ["tipo"] = tipo,
        ["documento"] = item.NumeroDocumento,
        ["pessoa"] = await NomePessoa(item),
        ["vencimento"] = item.DataVencimento.ToString("dd/MM/yyyy"),
        ["saldo"] = item.SaldoAberto
    };

    private async Task<string> NomePessoa(Titulo titulo)
    {
        if (titulo.Tipo == TipoTitulo.Receber)
        {
            return (await _clientes.IQueryable().FirstOrDefaultAsync(x => x.Id == titulo.PessoaId))?.Nome ?? "Cliente";
        }

        return (await _fornecedores.IQueryable().FirstOrDefaultAsync(x => x.Id == titulo.PessoaId))?.Nome ?? "Fornecedor";
    }

    private async Task<string> NomeCategoria(string id) =>
        (await _categorias.IQueryable().FirstOrDefaultAsync(x => x.Id == id))?.Nome ?? "";

    private async Task<string> NomeConta(string id) =>
        (await _contas.IQueryable().FirstOrDefaultAsync(x => x.Id == id))?.Nome ?? "";

    private static RelatorioColunaViewModel Col(string field, string header, string? tipo = null) =>
        new() { Field = field, Header = header, Tipo = tipo };

    private static void NormalizarFiltro(RelatorioFiltroViewModel filtro)
    {
        var hoje = Dinheiro.Hoje();
        if (string.IsNullOrWhiteSpace(filtro.Inicio))
        {
            filtro.Inicio = Dinheiro.Iso(hoje.AddYears(-1));
        }

        if (string.IsNullOrWhiteSpace(filtro.Fim))
        {
            filtro.Fim = Dinheiro.Iso(hoje.AddYears(1));
        }
    }
}
