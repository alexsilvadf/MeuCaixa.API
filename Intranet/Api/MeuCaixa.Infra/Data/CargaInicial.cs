using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.Enums;

namespace MeuCaixa.Infra.Data;

public static class CargaInicial
{
    public static void Aplicar(MeuCaixaContexto contexto, Func<string, string> hashSenha, DateTime? referencia = null)
    {
        var hoje = DateOnly.FromDateTime(referencia ?? DateTime.Today);

        contexto.Perfis.AddRange(
            new Perfil
            {
                Id = "perfil-admin",
                Nome = "Administrador",
                Descricao = "Acesso total ao sistema, cadastros e autorizações.",
                PermissoesJson = "[\"*\"]",
                Situacao = SituacaoCadastro.Ativo
            },
            new Perfil
            {
                Id = "perfil-operador",
                Nome = "Operador",
                Descricao = "Opera títulos, cadastros financeiros e relatórios. Sem gestão de usuários.",
                PermissoesJson = "[\"dashboard\",\"contas-receber\",\"contas-pagar\",\"clientes\",\"fornecedores\",\"fluxo-caixa\",\"contas-financeiras\",\"relatorios\",\"cadastros\"]",
                Situacao = SituacaoCadastro.Ativo
            });

        contexto.Usuarios.AddRange(
            new Usuario
            {
                Id = "usr-admin",
                Nome = "Ana Administradora",
                Login = "admin",
                Email = "admin@meucaixa.local",
                SenhaHash = hashSenha("admin123"),
                PerfilId = "perfil-admin",
                Situacao = SituacaoCadastro.Ativo
            },
            new Usuario
            {
                Id = "usr-operador",
                Nome = "Carlos Operador",
                Login = "operador",
                Email = "operador@meucaixa.local",
                SenhaHash = hashSenha("operador123"),
                PerfilId = "perfil-operador",
                Situacao = SituacaoCadastro.Ativo
            });

        contexto.Clientes.AddRange(
            Cliente("cli-01", "Mercado Bom Preço Ltda", "12.345.678/0001-90", TipoPessoa.Juridica, 15000, 28, "São Paulo", "SP"),
            Cliente("cli-02", "Padaria Estrela do Sul", "23.456.789/0001-01", TipoPessoa.Juridica, 4000, 21, "Campinas", "SP"),
            Cliente("cli-03", "João da Silva", "123.456.789-00", TipoPessoa.Fisica, 2500, 15, "Santos", "SP"),
            Cliente("cli-04", "Clínica Vida Plena", "34.567.890/0001-12", TipoPessoa.Juridica, 8000, 30, "Ribeirão Preto", "SP"),
            Cliente("cli-05", "Auto Peças Horizonte", "45.678.901/0001-23", TipoPessoa.Juridica, 6000, 28, "Sorocaba", "SP"),
            Cliente("cli-06", "Maria Oliveira", "987.654.321-00", TipoPessoa.Fisica, 1800, 10, "Guarulhos", "SP"),
            Cliente("cli-07", "Construtora Alicerce", "56.789.012/0001-34", TipoPessoa.Juridica, 20000, 35, "São Paulo", "SP"),
            Cliente("cli-08", "Escola Saber Mais", "67.890.123/0001-45", TipoPessoa.Juridica, 5000, 20, "Osasco", "SP"),
            Cliente("cli-09", "Restaurante Sabor Caseiro", "78.901.234/0001-56", TipoPessoa.Juridica, 3500, 14, "São Paulo", "SP"),
            Cliente("cli-10", "Pedro Almeida", "321.654.987-00", TipoPessoa.Fisica, 1200, 7, "Jundiaí", "SP"),
            Cliente("cli-11", "Farmácia Central", "89.012.345/0001-67", TipoPessoa.Juridica, 7000, 21, "São Paulo", "SP"),
            Cliente("cli-12", "Transportes RápidoLog", "90.123.456/0001-78", TipoPessoa.Juridica, 9000, 28, "Barueri", "SP"),
            Cliente("cli-13", "Boutique Elegance", "11.222.333/0001-44", TipoPessoa.Juridica, 3000, 15, "São Paulo", "SP"),
            Cliente("cli-14", "Oficina Motor Forte", "22.333.444/0001-55", TipoPessoa.Juridica, 4500, 21, "Santo André", "SP"),
            Cliente("cli-15", "Hotel Vista Alegre", "33.444.555/0001-66", TipoPessoa.Juridica, 10000, 30, "Campos do Jordão", "SP", SituacaoCadastro.Inativo));

        contexto.Fornecedores.AddRange(
            Fornecedor("for-01", "Distribuidora Aliança", "10.111.222/0001-01", "São Paulo", "SP"),
            Fornecedor("for-02", "Energia Paulista S.A.", "10.222.333/0001-02", "São Paulo", "SP"),
            Fornecedor("for-03", "Papelaria Central", "10.333.444/0001-03", "Campinas", "SP"),
            Fornecedor("for-04", "Telecom Brasil", "10.444.555/0001-04", "São Paulo", "SP"),
            Fornecedor("for-05", "Limpeza Total Ltda", "10.555.666/0001-05", "Guarulhos", "SP"),
            Fornecedor("for-06", "Imobiliária Centro", "10.666.777/0001-06", "São Paulo", "SP"),
            Fornecedor("for-07", "Software House Tech", "10.777.888/0001-07", "Barueri", "SP"),
            Fornecedor("for-08", "Transportadora União", "10.888.999/0001-08", "Santos", "SP"),
            Fornecedor("for-09", "Manutenção Predial Sul", "10.999.000/0001-09", "São Paulo", "SP"),
            Fornecedor("for-10", "Contabilidade Precisa", "11.000.111/0001-10", "São Paulo", "SP"));

        contexto.ContasFinanceiras.AddRange(
            new ContaFinanceira { Id = "cta-caixa", Nome = "Caixa", Banco = "Caixa interno", Agencia = "-", Numero = "0001", Tipo = "Caixa", SaldoInicial = 2500, Situacao = SituacaoCadastro.Ativo },
            new ContaFinanceira { Id = "cta-bb", Nome = "Banco do Brasil", Banco = "Banco do Brasil", Agencia = "1234-5", Numero = "98765-4", Tipo = "Conta corrente", SaldoInicial = 18500, Situacao = SituacaoCadastro.Ativo },
            new ContaFinanceira { Id = "cta-cef", Nome = "Caixa Econômica", Banco = "Caixa Econômica Federal", Agencia = "4321", Numero = "11223-3", Tipo = "Conta corrente", SaldoInicial = 9200, Situacao = SituacaoCadastro.Ativo },
            new ContaFinanceira { Id = "cta-nu", Nome = "Nubank", Banco = "Nu Pagamentos", Agencia = "0001", Numero = "556677-8", Tipo = "Conta pagamento", SaldoInicial = 4300, Situacao = SituacaoCadastro.Ativo },
            new ContaFinanceira { Id = "cta-itau", Nome = "Itaú Reserva", Banco = "Itaú Unibanco", Agencia = "3000", Numero = "44556-7", Tipo = "Poupança", SaldoInicial = 15000, Situacao = SituacaoCadastro.Ativo });

        contexto.Categorias.AddRange(
            new Categoria { Id = "cat-vendas", Nome = "Vendas de mercadorias", Tipo = TipoCategoria.Receita, Situacao = SituacaoCadastro.Ativo },
            new Categoria { Id = "cat-servicos", Nome = "Prestação de serviços", Tipo = TipoCategoria.Receita, Situacao = SituacaoCadastro.Ativo },
            new Categoria { Id = "cat-juros-rec", Nome = "Juros recebidos", Tipo = TipoCategoria.Receita, Situacao = SituacaoCadastro.Ativo },
            new Categoria { Id = "cat-fornecedores", Nome = "Fornecedores", Tipo = TipoCategoria.Despesa, Situacao = SituacaoCadastro.Ativo },
            new Categoria { Id = "cat-folha", Nome = "Folha e encargos", Tipo = TipoCategoria.Despesa, Situacao = SituacaoCadastro.Ativo },
            new Categoria { Id = "cat-aluguel", Nome = "Aluguel", Tipo = TipoCategoria.Despesa, Situacao = SituacaoCadastro.Ativo },
            new Categoria { Id = "cat-energia", Nome = "Energia e utilidades", Tipo = TipoCategoria.Despesa, Situacao = SituacaoCadastro.Ativo },
            new Categoria { Id = "cat-impostos", Nome = "Impostos e taxas", Tipo = TipoCategoria.Despesa, Situacao = SituacaoCadastro.Ativo },
            new Categoria { Id = "cat-marketing", Nome = "Marketing", Tipo = TipoCategoria.Despesa, Situacao = SituacaoCadastro.Ativo },
            new Categoria { Id = "cat-outros", Nome = "Outros", Tipo = TipoCategoria.Ambos, Situacao = SituacaoCadastro.Ativo });

        contexto.CentrosCusto.AddRange(
            new CentroCusto { Id = "cc-adm", Codigo = "ADM", Nome = "Administrativo", Situacao = SituacaoCadastro.Ativo },
            new CentroCusto { Id = "cc-com", Codigo = "COM", Nome = "Comercial", Situacao = SituacaoCadastro.Ativo },
            new CentroCusto { Id = "cc-ope", Codigo = "OPE", Nome = "Operações", Situacao = SituacaoCadastro.Ativo },
            new CentroCusto { Id = "cc-fin", Codigo = "FIN", Nome = "Financeiro", Situacao = SituacaoCadastro.Ativo },
            new CentroCusto { Id = "cc-mkt", Codigo = "MKT", Nome = "Marketing", Situacao = SituacaoCadastro.Ativo });

        contexto.FormasPagamento.AddRange(
            new FormaPagamento { Id = "fp-dinheiro", Nome = "Dinheiro", Situacao = SituacaoCadastro.Ativo },
            new FormaPagamento { Id = "fp-pix", Nome = "PIX", Situacao = SituacaoCadastro.Ativo },
            new FormaPagamento { Id = "fp-ted", Nome = "TED", Situacao = SituacaoCadastro.Ativo },
            new FormaPagamento { Id = "fp-boleto", Nome = "Boleto", Situacao = SituacaoCadastro.Ativo },
            new FormaPagamento { Id = "fp-cartao", Nome = "Cartão corporativo", Situacao = SituacaoCadastro.Ativo });

        contexto.FormasRecebimento.AddRange(
            new FormaRecebimento { Id = "fr-dinheiro", Nome = "Dinheiro", Situacao = SituacaoCadastro.Ativo },
            new FormaRecebimento { Id = "fr-pix", Nome = "PIX", Situacao = SituacaoCadastro.Ativo },
            new FormaRecebimento { Id = "fr-ted", Nome = "TED", Situacao = SituacaoCadastro.Ativo },
            new FormaRecebimento { Id = "fr-boleto", Nome = "Boleto", Situacao = SituacaoCadastro.Ativo },
            new FormaRecebimento { Id = "fr-cartao", Nome = "Cartão", Situacao = SituacaoCadastro.Ativo });

        contexto.TiposDocumento.AddRange(
            new TipoDocumento { Id = "td-nf", Nome = "Nota fiscal", Situacao = SituacaoCadastro.Ativo },
            new TipoDocumento { Id = "td-dup", Nome = "Duplicata", Situacao = SituacaoCadastro.Ativo },
            new TipoDocumento { Id = "td-bol", Nome = "Boleto", Situacao = SituacaoCadastro.Ativo },
            new TipoDocumento { Id = "td-rec", Nome = "Recibo", Situacao = SituacaoCadastro.Ativo },
            new TipoDocumento { Id = "td-fat", Nome = "Fatura", Situacao = SituacaoCadastro.Ativo },
            new TipoDocumento { Id = "td-con", Nome = "Contrato", Situacao = SituacaoCadastro.Ativo });

        contexto.CondicoesPagamento.AddRange(
            new CondicaoPagamento { Id = "cp-vista", Nome = "À vista", Parcelas = 1, IntervaloDias = 0, Situacao = SituacaoCadastro.Ativo },
            new CondicaoPagamento { Id = "cp-15", Nome = "15 dias", Parcelas = 1, IntervaloDias = 15, Situacao = SituacaoCadastro.Ativo },
            new CondicaoPagamento { Id = "cp-30", Nome = "30 dias", Parcelas = 1, IntervaloDias = 30, Situacao = SituacaoCadastro.Ativo },
            new CondicaoPagamento { Id = "cp-2x", Nome = "2x 30/60", Parcelas = 2, IntervaloDias = 30, Situacao = SituacaoCadastro.Ativo },
            new CondicaoPagamento { Id = "cp-3x", Nome = "3x 30/60/90", Parcelas = 3, IntervaloDias = 30, Situacao = SituacaoCadastro.Ativo });

        var recLiq1 = Liquidacao("liq-rec-16", hoje.AddDays(-8), 1800, "cta-bb", "fr-pix");
        var recLiq2 = Liquidacao("liq-rec-17", hoje.AddDays(-3), 950, "cta-nu", "fr-boleto");
        var recParcial = Liquidacao("liq-rec-14", hoje.AddDays(-2), 600, "cta-caixa", "fr-dinheiro");
        var recParcial2 = Liquidacao("liq-rec-15", hoje.AddDays(-1), 400, "cta-cef", "fr-ted");
        var pagLiq1 = Liquidacao("liq-pag-07", hoje.AddDays(-6), 2200, "cta-bb", "fp-ted");
        var pagLiq2 = Liquidacao("liq-pag-08", hoje.AddDays(-4), 780, "cta-nu", "fp-pix");
        var pagParcial = Liquidacao("liq-pag-06", hoje.AddDays(-1), 500, "cta-cef", "fp-boleto");

        contexto.Titulos.AddRange(
            TituloBase(TipoTitulo.Receber, "cr-01", "cli-01", "Venda de mercadorias - pedido 1001", hoje.AddDays(-12), 3200, "NF-1001", "cat-vendas", "cc-com"),
            TituloBase(TipoTitulo.Receber, "cr-02", "cli-03", "Serviço de instalação", hoje.AddDays(-5), 850, "NF-1002", "cat-servicos", "cc-ope"),
            TituloBase(TipoTitulo.Receber, "cr-03", "cli-06", "Venda a prazo - pedido 1003", hoje.AddDays(-20), 1100, "NF-1003"),
            TituloBase(TipoTitulo.Receber, "cr-04", "cli-10", "Pedido 1004 em atraso", hoje.AddDays(-2), 640, "NF-1004"),
            TituloBase(TipoTitulo.Receber, "cr-05", "cli-02", "Fornecimento semanal", hoje, 1280, "NF-1005"),
            TituloBase(TipoTitulo.Receber, "cr-06", "cli-04", "Contrato mensal de manutenção", hoje, 2100, "NF-1006", "cat-servicos"),
            TituloBase(TipoTitulo.Receber, "cr-07", "cli-05", "Pedido 1007", hoje.AddDays(5), 1750, "NF-1007"),
            TituloBase(TipoTitulo.Receber, "cr-08", "cli-07", "Medição de obra - etapa 2", hoje.AddDays(8), 5400, "NF-1008", "cat-servicos"),
            TituloBase(TipoTitulo.Receber, "cr-09", "cli-08", "Material didático", hoje.AddDays(12), 980, "NF-1009"),
            TituloBase(TipoTitulo.Receber, "cr-10", "cli-09", "Fornecimento quinzenal", hoje.AddDays(3), 1420, "NF-1010"),
            TituloBase(TipoTitulo.Receber, "cr-11", "cli-11", "Pedido 1011", hoje.AddDays(18), 2360, "NF-1011"),
            TituloBase(TipoTitulo.Receber, "cr-12", "cli-12", "Frete e armazenagem", hoje.AddDays(22), 1890, "NF-1012", "cat-servicos"),
            TituloBase(TipoTitulo.Receber, "cr-13", "cli-13", "Coleção verão", hoje.AddDays(9), 2760, "NF-1013"),
            TituloBase(TipoTitulo.Receber, "cr-14", "cli-01", "Pedido 1014 recebido parcialmente", hoje.AddDays(6), 2000, "NF-1014", liquidacoes: [recParcial], historicoExtra: Hist("hist-cr-14-2", "Recebimento parcial", "Recebimento de R$ 600,00.", "Administrador", 600)),
            TituloBase(TipoTitulo.Receber, "cr-15", "cli-14", "Serviço de revisão recebido em parte", hoje.AddDays(-1), 1500, "NF-1015", "cat-servicos", liquidacoes: [recParcial2], historicoExtra: Hist("hist-cr-15-2", "Recebimento parcial", "Recebimento de R$ 400,00.", "Administrador", 400)),
            TituloBase(TipoTitulo.Receber, "cr-16", "cli-02", "Pedido 1016 liquidado", hoje.AddDays(-8), 1800, "NF-1016", liquidacoes: [recLiq1], historicoExtra: Hist("hist-cr-16-2", "Recebimento total", "Título liquidado.", "Administrador", 1800)),
            TituloBase(TipoTitulo.Receber, "cr-17", "cli-04", "Mensalidade liquidada", hoje.AddDays(-3), 950, "NF-1017", "cat-servicos", liquidacoes: [recLiq2], historicoExtra: Hist("hist-cr-17-2", "Recebimento total", "Título liquidado.", "Administrador", 950)),
            TituloBase(TipoTitulo.Receber, "cr-18", "cli-07", "Parcela 1/2 da obra", hoje.AddDays(15), 4000, "NF-1018-1", parcelaNumero: 1, parcelaTotal: 2, grupo: "grp-cr-18"),
            TituloBase(TipoTitulo.Receber, "cr-19", "cli-07", "Parcela 2/2 da obra", hoje.AddDays(45), 4000, "NF-1018-2", parcelaNumero: 2, parcelaTotal: 2, grupo: "grp-cr-18"),
            TituloBase(TipoTitulo.Receber, "cr-20", "cli-09", "Pedido cancelado pelo cliente", hoje.AddDays(4), 700, "NF-1020", cancelado: true, historicoExtra: Hist("hist-cr-20-2", "Cancelamento", "Título cancelado.")),
            TituloBase(TipoTitulo.Pagar, "cp-01", "for-02", "Conta de energia", hoje.AddDays(-7), 860, "ENE-221", "cat-energia", "cc-adm"),
            TituloBase(TipoTitulo.Pagar, "cp-02", "for-06", "Aluguel da sede", hoje, 4500, "ALG-12", "cat-aluguel", "cc-adm"),
            TituloBase(TipoTitulo.Pagar, "cp-03", "for-01", "Compra de mercadorias", hoje.AddDays(4), 3100, "NF-F-331", "cat-fornecedores", "cc-ope"),
            TituloBase(TipoTitulo.Pagar, "cp-04", "for-04", "Link de internet e telefonia", hoje.AddDays(10), 420, "TEL-88", "cat-energia", "cc-adm"),
            TituloBase(TipoTitulo.Pagar, "cp-05", "for-07", "Licenças de software", hoje.AddDays(16), 1290, "SW-19", "cat-outros", "cc-fin"),
            TituloBase(TipoTitulo.Pagar, "cp-06", "for-03", "Material de escritório parcial", hoje.AddDays(2), 980, "NF-F-340", "cat-fornecedores", liquidacoes: [pagParcial], historicoExtra: Hist("hist-cp-06-2", "Pagamento parcial", "Pagamento de R$ 500,00.", "Administrador", 500)),
            TituloBase(TipoTitulo.Pagar, "cp-07", "for-10", "Honorários contábeis liquidados", hoje.AddDays(-6), 2200, "HON-12", "cat-outros", "cc-fin", liquidacoes: [pagLiq1], historicoExtra: Hist("hist-cp-07-2", "Pagamento total", "Título liquidado.", "Administrador", 2200)),
            TituloBase(TipoTitulo.Pagar, "cp-08", "for-05", "Serviço de limpeza liquidado", hoje.AddDays(-4), 780, "LIM-07", "cat-outros", liquidacoes: [pagLiq2], historicoExtra: Hist("hist-cp-08-2", "Pagamento total", "Título liquidado.", "Administrador", 780)),
            TituloBase(TipoTitulo.Pagar, "cp-09", "for-08", "Fretes do mês", hoje.AddDays(-3), 1540, "FRE-55", "cat-fornecedores", "cc-ope"),
            TituloBase(TipoTitulo.Pagar, "cp-10", "for-09", "Manutenção predial cancelada", hoje.AddDays(7), 600, "MAN-03", cancelado: true, historicoExtra: Hist("hist-cp-10-2", "Cancelamento", "Título cancelado.")));

        contexto.Movimentacoes.AddRange(
            Mov("mov-01", recLiq1.Data, TipoMovimentacao.Entrada, NaturezaMovimentacao.Realizado, 1800, "Recebimento NF-1016", "Recebimento", "cr-16", "cta-bb", "cat-vendas"),
            Mov("mov-02", recLiq2.Data, TipoMovimentacao.Entrada, NaturezaMovimentacao.Realizado, 950, "Recebimento NF-1017", "Recebimento", "cr-17", "cta-nu", "cat-servicos"),
            Mov("mov-03", recParcial.Data, TipoMovimentacao.Entrada, NaturezaMovimentacao.Realizado, 600, "Recebimento parcial NF-1014", "Recebimento", "cr-14", "cta-caixa", "cat-vendas"),
            Mov("mov-04", recParcial2.Data, TipoMovimentacao.Entrada, NaturezaMovimentacao.Realizado, 400, "Recebimento parcial NF-1015", "Recebimento", "cr-15", "cta-cef", "cat-servicos"),
            Mov("mov-05", pagLiq1.Data, TipoMovimentacao.Saida, NaturezaMovimentacao.Realizado, 2200, "Pagamento HON-12", "Pagamento", "cp-07", "cta-bb", "cat-outros"),
            Mov("mov-06", pagLiq2.Data, TipoMovimentacao.Saida, NaturezaMovimentacao.Realizado, 780, "Pagamento LIM-07", "Pagamento", "cp-08", "cta-nu", "cat-outros"),
            Mov("mov-07", pagParcial.Data, TipoMovimentacao.Saida, NaturezaMovimentacao.Realizado, 500, "Pagamento parcial NF-F-340", "Pagamento", "cp-06", "cta-cef", "cat-fornecedores"),
            Mov("mov-08", hoje.AddDays(-10), TipoMovimentacao.Entrada, NaturezaMovimentacao.Realizado, 350, "Aporte de troco no caixa", "Ajuste", "", "cta-caixa", "cat-outros"),
            Mov("mov-09", hoje.AddDays(-9), TipoMovimentacao.Saida, NaturezaMovimentacao.Realizado, 120, "Tarifa bancária Banco do Brasil", "Ajuste", "", "cta-bb", "cat-outros"),
            Mov("mov-10", hoje.AddDays(-15), TipoMovimentacao.Entrada, NaturezaMovimentacao.Realizado, 5000, "Transferência para reserva Itaú", "Ajuste", "", "cta-itau", "cat-outros"),
            Mov("mov-11", hoje.AddDays(-15), TipoMovimentacao.Saida, NaturezaMovimentacao.Realizado, 5000, "Transferência enviada ao Itaú", "Ajuste", "", "cta-bb", "cat-outros"),
            Mov("mov-12", hoje, TipoMovimentacao.Entrada, NaturezaMovimentacao.Previsto, 1280, "Recebimento previsto NF-1005", "Recebimento", "cr-05", "cta-bb", "cat-vendas"),
            Mov("mov-13", hoje, TipoMovimentacao.Saida, NaturezaMovimentacao.Previsto, 4500, "Pagamento previsto aluguel", "Pagamento", "cp-02", "cta-bb", "cat-aluguel"),
            Mov("mov-14", hoje.AddDays(5), TipoMovimentacao.Entrada, NaturezaMovimentacao.Previsto, 1750, "Recebimento previsto NF-1007", "Recebimento", "cr-07", "cta-bb", "cat-vendas"),
            Mov("mov-15", hoje.AddDays(4), TipoMovimentacao.Saida, NaturezaMovimentacao.Previsto, 3100, "Pagamento previsto NF-F-331", "Pagamento", "cp-03", "cta-bb", "cat-fornecedores"));
    }

    public static void Limpar(MeuCaixaContexto contexto)
    {
        contexto.Historicos.RemoveRange(contexto.Historicos);
        contexto.Liquidacoes.RemoveRange(contexto.Liquidacoes);
        contexto.Movimentacoes.RemoveRange(contexto.Movimentacoes);
        contexto.Titulos.RemoveRange(contexto.Titulos);
        contexto.Usuarios.RemoveRange(contexto.Usuarios);
        contexto.Perfis.RemoveRange(contexto.Perfis);
        contexto.Clientes.RemoveRange(contexto.Clientes);
        contexto.Fornecedores.RemoveRange(contexto.Fornecedores);
        contexto.ContasFinanceiras.RemoveRange(contexto.ContasFinanceiras);
        contexto.Categorias.RemoveRange(contexto.Categorias);
        contexto.CentrosCusto.RemoveRange(contexto.CentrosCusto);
        contexto.FormasPagamento.RemoveRange(contexto.FormasPagamento);
        contexto.FormasRecebimento.RemoveRange(contexto.FormasRecebimento);
        contexto.TiposDocumento.RemoveRange(contexto.TiposDocumento);
        contexto.CondicoesPagamento.RemoveRange(contexto.CondicoesPagamento);
        contexto.SaveChanges();
    }

    private static Cliente Cliente(string id, string nome, string cpfCnpj, string tipoPessoa, decimal limite, int prazo, string cidade, string estado, string situacao = SituacaoCadastro.Ativo)
    {
        return new Cliente
        {
            Id = id,
            Nome = nome,
            CpfCnpj = cpfCnpj,
            TipoPessoa = tipoPessoa,
            Telefone = "(11) 3000-0000",
            Whatsapp = "(11) 99000-0000",
            Email = $"{id}@cliente.demo",
            Cep = "01000-000",
            Endereco = "Rua das Flores",
            Numero = "100",
            Complemento = "",
            Bairro = "Centro",
            Cidade = cidade,
            Estado = estado,
            Observacoes = "",
            Situacao = situacao,
            LimiteCredito = limite,
            PrazoPadraoDias = prazo
        };
    }

    private static Fornecedor Fornecedor(string id, string nome, string cpfCnpj, string cidade, string estado)
    {
        return new Fornecedor
        {
            Id = id,
            Nome = nome,
            CpfCnpj = cpfCnpj,
            Telefone = "(11) 4000-0000",
            Email = $"{id}@fornecedor.demo",
            Endereco = "Av. Industrial, 500",
            Cidade = cidade,
            Estado = estado,
            Observacoes = "",
            Situacao = SituacaoCadastro.Ativo
        };
    }

    private static Liquidacao Liquidacao(string id, DateOnly data, decimal valor, string conta, string forma)
    {
        return new Liquidacao
        {
            Id = id,
            Data = data,
            Valor = valor,
            Desconto = 0,
            Juros = 0,
            Multa = 0,
            ContaFinanceiraId = conta,
            FormaId = forma,
            Observacoes = "",
            Usuario = "Administrador"
        };
    }

    private static HistoricoItem Hist(string id, string acao, string descricao, string usuario = "Sistema", decimal? valor = null)
    {
        return new HistoricoItem
        {
            Id = id,
            DataHora = DateTime.UtcNow,
            Acao = acao,
            Descricao = descricao,
            Usuario = usuario,
            Valor = valor
        };
    }

    private static Titulo TituloBase(
        string tipo,
        string id,
        string pessoaId,
        string descricao,
        DateOnly vencimento,
        decimal valorOriginal,
        string numeroDocumento,
        string? categoriaId = null,
        string? centroCustoId = null,
        List<Liquidacao>? liquidacoes = null,
        HistoricoItem? historicoExtra = null,
        bool cancelado = false,
        int parcelaNumero = 1,
        int parcelaTotal = 1,
        string? grupo = null)
    {
        liquidacoes ??= [];
        var recebido = liquidacoes.Sum(x => x.Valor);
        var valorTotal = valorOriginal;
        var saldo = cancelado ? 0 : Math.Max(valorTotal - recebido, 0);
        var historico = new List<HistoricoItem>
        {
            Hist($"hist-{id}-1", "Cadastro", "Título incluído na carga inicial.")
        };
        if (historicoExtra != null)
        {
            historico.Add(historicoExtra);
        }

        foreach (var item in liquidacoes)
        {
            item.TituloId = id;
        }

        foreach (var item in historico)
        {
            item.TituloId = id;
        }

        return new Titulo
        {
            Id = id,
            Tipo = tipo,
            PessoaId = pessoaId,
            Descricao = descricao,
            NumeroDocumento = numeroDocumento,
            TipoDocumentoId = "td-nf",
            DataEmissao = vencimento.AddDays(-15),
            DataVencimento = vencimento,
            ValorOriginal = valorOriginal,
            Desconto = 0,
            Juros = 0,
            Multa = 0,
            ValorTotal = valorTotal,
            SaldoAberto = saldo,
            FormaId = tipo == TipoTitulo.Receber ? "fr-boleto" : "fp-boleto",
            CategoriaId = categoriaId ?? (tipo == TipoTitulo.Receber ? "cat-vendas" : "cat-fornecedores"),
            CentroCustoId = centroCustoId ?? "cc-adm",
            Observacoes = "",
            Cancelado = cancelado,
            ParcelaNumero = parcelaNumero,
            ParcelaTotal = parcelaTotal,
            GrupoParcelasId = grupo ?? id,
            AutorizacaoCredito = false,
            Liquidacoes = liquidacoes,
            Historico = historico
        };
    }

    private static Movimentacao Mov(string id, DateOnly data, string tipo, string natureza, decimal valor, string descricao, string origem, string tituloId, string conta, string categoria)
    {
        return new Movimentacao
        {
            Id = id,
            Data = data,
            Tipo = tipo,
            Natureza = natureza,
            Valor = valor,
            Descricao = descricao,
            Origem = origem,
            TituloId = tituloId,
            ContaFinanceiraId = conta,
            CategoriaId = categoria,
            Historico =
            [
                new HistoricoItem
                {
                    Id = $"hist-{id}",
                    MovimentacaoId = id,
                    DataHora = DateTime.UtcNow,
                    Acao = "Movimentação",
                    Descricao = descricao,
                    Usuario = "Sistema",
                    Valor = valor
                }
            ]
        };
    }
}
