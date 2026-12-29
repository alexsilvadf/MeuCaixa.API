using MeuCaixa.Core.ViewModels;

namespace MeuCaixa.Application.Interface;

public interface IAutenticacaoService
{
    Task<LoginResponse> Autenticar(LoginRequest request);
    Task<bool> ValidarAdministrador(string? identificador, string? senha);
}

public interface ICadastroService
{
    Task<List<ClienteViewModel>> ListarClientes();
    Task<ClienteViewModel> ObterCliente(string id);
    Task<ClienteViewModel> SalvarCliente(ClienteViewModel cliente);
    Task ExcluirCliente(string id);

    Task<List<FornecedorViewModel>> ListarFornecedores();
    Task<FornecedorViewModel> ObterFornecedor(string id);
    Task<FornecedorViewModel> SalvarFornecedor(FornecedorViewModel fornecedor);
    Task ExcluirFornecedor(string id);

    Task<List<ContaFinanceiraViewModel>> ListarContasFinanceiras();
    Task<ContaFinanceiraViewModel> ObterContaFinanceira(string id);
    Task<ContaFinanceiraViewModel> SalvarContaFinanceira(ContaFinanceiraViewModel conta);
    Task ExcluirContaFinanceira(string id);

    Task<List<UsuarioViewModel>> ListarUsuarios();
    Task<UsuarioViewModel> ObterUsuario(string id);
    Task<UsuarioViewModel> SalvarUsuario(UsuarioViewModel usuario);
    Task ExcluirUsuario(string id);

    Task<List<PerfilViewModel>> ListarPerfis();
    Task<PerfilViewModel> ObterPerfil(string id);
    Task<PerfilViewModel> SalvarPerfil(PerfilViewModel perfil);
    Task ExcluirPerfil(string id);

    Task<List<CategoriaViewModel>> ListarCategorias();
    Task<CategoriaViewModel> SalvarCategoria(CategoriaViewModel item);
    Task ExcluirCategoria(string id);

    Task<List<CentroCustoViewModel>> ListarCentrosCusto();
    Task<CentroCustoViewModel> SalvarCentroCusto(CentroCustoViewModel item);
    Task ExcluirCentroCusto(string id);

    Task<List<FormaFinanceiraViewModel>> ListarFormasPagamento();
    Task<FormaFinanceiraViewModel> SalvarFormaPagamento(FormaFinanceiraViewModel item);
    Task ExcluirFormaPagamento(string id);

    Task<List<FormaFinanceiraViewModel>> ListarFormasRecebimento();
    Task<FormaFinanceiraViewModel> SalvarFormaRecebimento(FormaFinanceiraViewModel item);
    Task ExcluirFormaRecebimento(string id);

    Task<List<TipoDocumentoViewModel>> ListarTiposDocumento();
    Task<TipoDocumentoViewModel> SalvarTipoDocumento(TipoDocumentoViewModel item);
    Task ExcluirTipoDocumento(string id);

    Task<List<CondicaoPagamentoViewModel>> ListarCondicoesPagamento();
    Task<CondicaoPagamentoViewModel> SalvarCondicaoPagamento(CondicaoPagamentoViewModel item);
    Task ExcluirCondicaoPagamento(string id);
}

public interface ITituloService
{
    Task<List<TituloViewModel>> Listar(string tipo);
    Task<TituloViewModel> Obter(string tipo, string id);
    Task<List<TituloViewModel>> PorPessoa(string tipo, string pessoaId);
    Task<List<TituloViewModel>> Salvar(string tipo, TituloFormViewModel form, string? id = null);
    Task Excluir(string tipo, string id);
    Task<TituloViewModel> Liquidar(string tipo, string id, LiquidacaoFormViewModel form);
    Task Cancelar(string tipo, string id);
    Task<List<TituloViewModel>> Parcelar(string tipo, string id, int quantidade, int intervaloDias);
    Task<TituloViewModel> Duplicar(string tipo, string id);
}

public interface ICreditoService
{
    Task<CreditoClienteViewModel> Calcular(string clienteId);
    Task<List<TituloViewModel>> TitulosCliente(string clienteId);
}

public interface IDashboardService
{
    Task<DashboardViewModel> Consultar(string? inicio, string? fim);
}

public interface IFluxoCaixaService
{
    Task<FluxoResumoViewModel> Consultar(string visao, string? referencia, string? inicio, string? fim);
}

public interface IRelatorioService
{
    Task<RelatorioResultadoViewModel> Gerar(string id, RelatorioFiltroViewModel filtro);
}

public interface IDemonstracaoService
{
    Task InicializarAsync();
    Task RestaurarAsync();
}

public interface ISenhaHasher
{
    string Hash(string senha);
    bool Verificar(string hash, string senha);
}

public interface ITokenService
{
    string Gerar(LoginResponse sessao, bool manterConectado);
}
