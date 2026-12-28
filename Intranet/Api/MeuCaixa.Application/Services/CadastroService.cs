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

public class CadastroService : ICadastroService
{
    private readonly IRepositorioGenerico<Cliente> _clientes;
    private readonly IRepositorioGenerico<Fornecedor> _fornecedores;
    private readonly IRepositorioGenerico<ContaFinanceira> _contas;
    private readonly IRepositorioGenerico<Usuario> _usuarios;
    private readonly IRepositorioGenerico<Perfil> _perfis;
    private readonly IRepositorioGenerico<Categoria> _categorias;
    private readonly IRepositorioGenerico<CentroCusto> _centros;
    private readonly IRepositorioGenerico<FormaPagamento> _formasPagamento;
    private readonly IRepositorioGenerico<FormaRecebimento> _formasRecebimento;
    private readonly IRepositorioGenerico<TipoDocumento> _tiposDocumento;
    private readonly IRepositorioGenerico<CondicaoPagamento> _condicoes;
    private readonly IRepositorioGenerico<Titulo> _titulos;
    private readonly IRepositorioGenerico<Movimentacao> _movimentacoes;
    private readonly ISenhaHasher _hasher;
    private readonly ContaSaldoService _saldos;
    private readonly IUsuarioAutenticadoService _usuario;

    public CadastroService(
        IRepositorioGenerico<Cliente> clientes,
        IRepositorioGenerico<Fornecedor> fornecedores,
        IRepositorioGenerico<ContaFinanceira> contas,
        IRepositorioGenerico<Usuario> usuarios,
        IRepositorioGenerico<Perfil> perfis,
        IRepositorioGenerico<Categoria> categorias,
        IRepositorioGenerico<CentroCusto> centros,
        IRepositorioGenerico<FormaPagamento> formasPagamento,
        IRepositorioGenerico<FormaRecebimento> formasRecebimento,
        IRepositorioGenerico<TipoDocumento> tiposDocumento,
        IRepositorioGenerico<CondicaoPagamento> condicoes,
        IRepositorioGenerico<Titulo> titulos,
        IRepositorioGenerico<Movimentacao> movimentacoes,
        ISenhaHasher hasher,
        ContaSaldoService saldos,
        IUsuarioAutenticadoService usuario)
    {
        _clientes = clientes;
        _fornecedores = fornecedores;
        _contas = contas;
        _usuarios = usuarios;
        _perfis = perfis;
        _categorias = categorias;
        _centros = centros;
        _formasPagamento = formasPagamento;
        _formasRecebimento = formasRecebimento;
        _tiposDocumento = tiposDocumento;
        _condicoes = condicoes;
        _titulos = titulos;
        _movimentacoes = movimentacoes;
        _hasher = hasher;
        _saldos = saldos;
        _usuario = usuario;
    }

    public async Task<List<ClienteViewModel>> ListarClientes() =>
        (await _clientes.SelecionarTodos()).OrderBy(x => x.Nome).Select(DominioMapper.ToView).ToList();

    public async Task<ClienteViewModel> ObterCliente(string id)
    {
        var item = await _clientes.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Cliente não encontrado.");
        return DominioMapper.ToView(item);
    }

    public async Task<ClienteViewModel> SalvarCliente(ClienteViewModel cliente)
    {
        ValidarNomeDocumento(cliente.Nome, cliente.CpfCnpj);
        if (cliente.LimiteCredito < 0 || cliente.PrazoPadraoDias < 0)
        {
            throw new MeuCaixaException("Limite de crédito e prazo não podem ser negativos.");
        }

        var id = string.IsNullOrWhiteSpace(cliente.Id) ? Dinheiro.NovoId() : cliente.Id;
        var atual = await _clientes.IQueryable().FirstOrDefaultAsync(x => x.Id == id);
        if (atual == null)
        {
            atual = new Cliente { Id = id };
            _clientes.Adicionar(atual);
        }

        atual.Nome = cliente.Nome.Trim();
        atual.CpfCnpj = cliente.CpfCnpj.Trim();
        atual.TipoPessoa = string.IsNullOrWhiteSpace(cliente.TipoPessoa) ? TipoPessoa.Juridica : cliente.TipoPessoa;
        atual.Telefone = cliente.Telefone ?? "";
        atual.Whatsapp = cliente.Whatsapp ?? "";
        atual.Email = cliente.Email ?? "";
        atual.Cep = cliente.Cep ?? "";
        atual.Endereco = cliente.Endereco ?? "";
        atual.Numero = cliente.Numero ?? "";
        atual.Complemento = cliente.Complemento ?? "";
        atual.Bairro = cliente.Bairro ?? "";
        atual.Cidade = cliente.Cidade ?? "";
        atual.Estado = cliente.Estado ?? "";
        atual.Observacoes = cliente.Observacoes ?? "";
        atual.Situacao = string.IsNullOrWhiteSpace(cliente.Situacao) ? SituacaoCadastro.Ativo : cliente.Situacao;
        atual.LimiteCredito = Dinheiro.Round(cliente.LimiteCredito);
        atual.PrazoPadraoDias = cliente.PrazoPadraoDias;
        await _clientes.SalvarAsync();
        return DominioMapper.ToView(atual);
    }

    public async Task ExcluirCliente(string id)
    {
        if (await _titulos.IQueryable().AnyAsync(x => x.Tipo == TipoTitulo.Receber && x.PessoaId == id))
        {
            throw new MeuCaixaException("Não é possível excluir cliente com títulos vinculados.");
        }

        var item = await _clientes.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Cliente não encontrado.");
        _clientes.Deletar(item);
        await _clientes.SalvarAsync();
    }

    public async Task<List<FornecedorViewModel>> ListarFornecedores() =>
        (await _fornecedores.SelecionarTodos()).OrderBy(x => x.Nome).Select(DominioMapper.ToView).ToList();

    public async Task<FornecedorViewModel> ObterFornecedor(string id)
    {
        var item = await _fornecedores.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Fornecedor não encontrado.");
        return DominioMapper.ToView(item);
    }

    public async Task<FornecedorViewModel> SalvarFornecedor(FornecedorViewModel fornecedor)
    {
        ValidarNomeDocumento(fornecedor.Nome, fornecedor.CpfCnpj);
        var id = string.IsNullOrWhiteSpace(fornecedor.Id) ? Dinheiro.NovoId() : fornecedor.Id;
        var atual = await _fornecedores.IQueryable().FirstOrDefaultAsync(x => x.Id == id);
        if (atual == null)
        {
            atual = new Fornecedor { Id = id };
            _fornecedores.Adicionar(atual);
        }

        atual.Nome = fornecedor.Nome.Trim();
        atual.CpfCnpj = fornecedor.CpfCnpj.Trim();
        atual.Telefone = fornecedor.Telefone ?? "";
        atual.Email = fornecedor.Email ?? "";
        atual.Endereco = fornecedor.Endereco ?? "";
        atual.Cidade = fornecedor.Cidade ?? "";
        atual.Estado = fornecedor.Estado ?? "";
        atual.Observacoes = fornecedor.Observacoes ?? "";
        atual.Situacao = string.IsNullOrWhiteSpace(fornecedor.Situacao) ? SituacaoCadastro.Ativo : fornecedor.Situacao;
        await _fornecedores.SalvarAsync();
        return DominioMapper.ToView(atual);
    }

    public async Task ExcluirFornecedor(string id)
    {
        if (await _titulos.IQueryable().AnyAsync(x => x.Tipo == TipoTitulo.Pagar && x.PessoaId == id))
        {
            throw new MeuCaixaException("Não é possível excluir fornecedor com títulos vinculados.");
        }

        var item = await _fornecedores.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Fornecedor não encontrado.");
        _fornecedores.Deletar(item);
        await _fornecedores.SalvarAsync();
    }

    public async Task<List<ContaFinanceiraViewModel>> ListarContasFinanceiras()
    {
        var contas = (await _contas.SelecionarTodos()).OrderBy(x => x.Nome).ToList();
        var resultado = new List<ContaFinanceiraViewModel>();
        foreach (var conta in contas)
        {
            resultado.Add(DominioMapper.ToView(conta, await _saldos.SaldoAtual(conta.Id)));
        }

        return resultado;
    }

    public async Task<ContaFinanceiraViewModel> ObterContaFinanceira(string id)
    {
        var item = await _contas.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Conta financeira não encontrada.");
        return DominioMapper.ToView(item, await _saldos.SaldoAtual(item.Id));
    }

    public async Task<ContaFinanceiraViewModel> SalvarContaFinanceira(ContaFinanceiraViewModel conta)
    {
        if (string.IsNullOrWhiteSpace(conta.Nome))
        {
            throw new MeuCaixaException("Informe o nome da conta.");
        }

        if (conta.SaldoInicial < 0)
        {
            throw new MeuCaixaException("O saldo inicial não pode ser negativo.");
        }

        var id = string.IsNullOrWhiteSpace(conta.Id) ? Dinheiro.NovoId() : conta.Id;
        var atual = await _contas.IQueryable().FirstOrDefaultAsync(x => x.Id == id);
        if (atual == null)
        {
            atual = new ContaFinanceira { Id = id };
            _contas.Adicionar(atual);
        }

        atual.Nome = conta.Nome.Trim();
        atual.Banco = conta.Banco ?? "";
        atual.Agencia = conta.Agencia ?? "";
        atual.Numero = conta.Numero ?? "";
        atual.Tipo = conta.Tipo ?? "";
        atual.SaldoInicial = Dinheiro.Round(conta.SaldoInicial);
        atual.Situacao = string.IsNullOrWhiteSpace(conta.Situacao) ? SituacaoCadastro.Ativo : conta.Situacao;
        await _contas.SalvarAsync();
        return DominioMapper.ToView(atual, await _saldos.SaldoAtual(atual.Id));
    }

    public async Task ExcluirContaFinanceira(string id)
    {
        if (await _movimentacoes.IQueryable().AnyAsync(x => x.ContaFinanceiraId == id))
        {
            throw new MeuCaixaException("Não é possível excluir conta com movimentações.");
        }

        var item = await _contas.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Conta financeira não encontrada.");
        _contas.Deletar(item);
        await _contas.SalvarAsync();
    }

    public async Task<List<UsuarioViewModel>> ListarUsuarios()
    {
        GarantirAdministrador();
        return (await _usuarios.SelecionarTodos()).OrderBy(x => x.Nome).Select(DominioMapper.ToView).ToList();
    }

    public async Task<UsuarioViewModel> ObterUsuario(string id)
    {
        GarantirAdministrador();
        var item = await _usuarios.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Usuário não encontrado.");
        return DominioMapper.ToView(item);
    }

    public async Task<UsuarioViewModel> SalvarUsuario(UsuarioViewModel usuario)
    {
        GarantirAdministrador();
        if (string.IsNullOrWhiteSpace(usuario.Nome) || string.IsNullOrWhiteSpace(usuario.Usuario) || string.IsNullOrWhiteSpace(usuario.Email))
        {
            throw new MeuCaixaException("Preencha nome, usuário e e-mail.");
        }

        var id = string.IsNullOrWhiteSpace(usuario.Id) ? string.Empty : usuario.Id;
        if (string.IsNullOrWhiteSpace(id) && string.IsNullOrWhiteSpace(usuario.Senha))
        {
            throw new MeuCaixaException("Informe a senha do novo usuário.");
        }

        var login = usuario.Usuario.Trim();
        var email = usuario.Email.Trim();
        var duplicado = await _usuarios.IQueryable().AnyAsync(x =>
            x.Id != id && (x.Login.ToLower() == login.ToLower() || x.Email.ToLower() == email.ToLower()));
        if (duplicado)
        {
            throw new MeuCaixaException("Já existe usuário com este login ou e-mail.");
        }

        if (!await _perfis.IQueryable().AnyAsync(x => x.Id == usuario.PerfilId))
        {
            throw new MeuCaixaException("Perfil informado não encontrado.");
        }

        Usuario atual;
        if (string.IsNullOrWhiteSpace(id))
        {
            atual = new Usuario { Id = Dinheiro.NovoId() };
            _usuarios.Adicionar(atual);
        }
        else
        {
            atual = await _usuarios.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new MeuCaixaException("Usuário não encontrado.");
        }

        atual.Nome = usuario.Nome.Trim();
        atual.Login = login;
        atual.Email = email;
        atual.PerfilId = usuario.PerfilId;
        atual.Situacao = string.IsNullOrWhiteSpace(usuario.Situacao) ? SituacaoCadastro.Ativo : usuario.Situacao;
        if (!string.IsNullOrWhiteSpace(usuario.Senha))
        {
            atual.SenhaHash = _hasher.Hash(usuario.Senha);
        }

        await _usuarios.SalvarAsync();
        return DominioMapper.ToView(atual);
    }

    public async Task ExcluirUsuario(string id)
    {
        GarantirAdministrador();
        if (id == "usr-admin")
        {
            throw new MeuCaixaException("O usuário administrador padrão não pode ser excluído.");
        }

        var item = await _usuarios.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Usuário não encontrado.");
        _usuarios.Deletar(item);
        await _usuarios.SalvarAsync();
    }

    public async Task<List<PerfilViewModel>> ListarPerfis()
    {
        GarantirAdministrador();
        return (await _perfis.SelecionarTodos()).OrderBy(x => x.Nome).Select(DominioMapper.ToView).ToList();
    }

    public async Task<PerfilViewModel> ObterPerfil(string id)
    {
        GarantirAdministrador();
        var item = await _perfis.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Perfil não encontrado.");
        return DominioMapper.ToView(item);
    }

    public async Task<PerfilViewModel> SalvarPerfil(PerfilViewModel perfil)
    {
        GarantirAdministrador();
        if (string.IsNullOrWhiteSpace(perfil.Nome))
        {
            throw new MeuCaixaException("Informe o nome do perfil.");
        }

        var id = string.IsNullOrWhiteSpace(perfil.Id) ? Dinheiro.NovoId() : perfil.Id;
        var atual = await _perfis.IQueryable().FirstOrDefaultAsync(x => x.Id == id);
        if (atual == null)
        {
            atual = new Perfil { Id = id };
            _perfis.Adicionar(atual);
        }

        atual.Nome = perfil.Nome.Trim();
        atual.Descricao = perfil.Descricao ?? "";
        atual.PermissoesJson = DominioMapper.PermissoesJson(perfil.Permissoes);
        atual.Situacao = string.IsNullOrWhiteSpace(perfil.Situacao) ? SituacaoCadastro.Ativo : perfil.Situacao;
        await _perfis.SalvarAsync();
        return DominioMapper.ToView(atual);
    }

    public async Task ExcluirPerfil(string id)
    {
        GarantirAdministrador();
        if (await _usuarios.IQueryable().AnyAsync(x => x.PerfilId == id))
        {
            throw new MeuCaixaException("Não é possível excluir perfil vinculado a usuários.");
        }

        var item = await _perfis.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Perfil não encontrado.");
        _perfis.Deletar(item);
        await _perfis.SalvarAsync();
    }

    public async Task<List<CategoriaViewModel>> ListarCategorias() =>
        (await _categorias.SelecionarTodos()).OrderBy(x => x.Nome).Select(DominioMapper.ToView).ToList();

    public async Task<CategoriaViewModel> SalvarCategoria(CategoriaViewModel item)
    {
        ValidarNome(item.Nome);
        var id = string.IsNullOrWhiteSpace(item.Id) ? Dinheiro.NovoId() : item.Id;
        var atual = await _categorias.IQueryable().FirstOrDefaultAsync(x => x.Id == id);
        if (atual == null)
        {
            atual = new Categoria { Id = id };
            _categorias.Adicionar(atual);
        }

        atual.Nome = item.Nome.Trim();
        atual.Tipo = string.IsNullOrWhiteSpace(item.Tipo) ? TipoCategoria.Ambos : item.Tipo;
        atual.Situacao = string.IsNullOrWhiteSpace(item.Situacao) ? SituacaoCadastro.Ativo : item.Situacao;
        await _categorias.SalvarAsync();
        return DominioMapper.ToView(atual);
    }

    public async Task ExcluirCategoria(string id)
    {
        var item = await _categorias.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Categoria não encontrada.");
        _categorias.Deletar(item);
        await _categorias.SalvarAsync();
    }

    public async Task<List<CentroCustoViewModel>> ListarCentrosCusto() =>
        (await _centros.SelecionarTodos()).OrderBy(x => x.Nome).Select(DominioMapper.ToView).ToList();

    public async Task<CentroCustoViewModel> SalvarCentroCusto(CentroCustoViewModel item)
    {
        ValidarNome(item.Nome);
        var id = string.IsNullOrWhiteSpace(item.Id) ? Dinheiro.NovoId() : item.Id;
        var atual = await _centros.IQueryable().FirstOrDefaultAsync(x => x.Id == id);
        if (atual == null)
        {
            atual = new CentroCusto { Id = id };
            _centros.Adicionar(atual);
        }

        atual.Codigo = item.Codigo ?? "";
        atual.Nome = item.Nome.Trim();
        atual.Situacao = string.IsNullOrWhiteSpace(item.Situacao) ? SituacaoCadastro.Ativo : item.Situacao;
        await _centros.SalvarAsync();
        return DominioMapper.ToView(atual);
    }

    public async Task ExcluirCentroCusto(string id)
    {
        var item = await _centros.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Centro de custo não encontrado.");
        _centros.Deletar(item);
        await _centros.SalvarAsync();
    }

    public async Task<List<FormaFinanceiraViewModel>> ListarFormasPagamento() =>
        (await _formasPagamento.SelecionarTodos()).OrderBy(x => x.Nome).Select(DominioMapper.ToView).ToList();

    public async Task<FormaFinanceiraViewModel> SalvarFormaPagamento(FormaFinanceiraViewModel item)
    {
        ValidarNome(item.Nome);
        var id = string.IsNullOrWhiteSpace(item.Id) ? Dinheiro.NovoId() : item.Id;
        var atual = await _formasPagamento.IQueryable().FirstOrDefaultAsync(x => x.Id == id);
        if (atual == null)
        {
            atual = new FormaPagamento { Id = id };
            _formasPagamento.Adicionar(atual);
        }

        atual.Nome = item.Nome.Trim();
        atual.Situacao = string.IsNullOrWhiteSpace(item.Situacao) ? SituacaoCadastro.Ativo : item.Situacao;
        await _formasPagamento.SalvarAsync();
        return DominioMapper.ToView(atual);
    }

    public async Task ExcluirFormaPagamento(string id)
    {
        var item = await _formasPagamento.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Forma de pagamento não encontrada.");
        _formasPagamento.Deletar(item);
        await _formasPagamento.SalvarAsync();
    }

    public async Task<List<FormaFinanceiraViewModel>> ListarFormasRecebimento() =>
        (await _formasRecebimento.SelecionarTodos()).OrderBy(x => x.Nome).Select(DominioMapper.ToView).ToList();

    public async Task<FormaFinanceiraViewModel> SalvarFormaRecebimento(FormaFinanceiraViewModel item)
    {
        ValidarNome(item.Nome);
        var id = string.IsNullOrWhiteSpace(item.Id) ? Dinheiro.NovoId() : item.Id;
        var atual = await _formasRecebimento.IQueryable().FirstOrDefaultAsync(x => x.Id == id);
        if (atual == null)
        {
            atual = new FormaRecebimento { Id = id };
            _formasRecebimento.Adicionar(atual);
        }

        atual.Nome = item.Nome.Trim();
        atual.Situacao = string.IsNullOrWhiteSpace(item.Situacao) ? SituacaoCadastro.Ativo : item.Situacao;
        await _formasRecebimento.SalvarAsync();
        return DominioMapper.ToView(atual);
    }

    public async Task ExcluirFormaRecebimento(string id)
    {
        var item = await _formasRecebimento.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Forma de recebimento não encontrada.");
        _formasRecebimento.Deletar(item);
        await _formasRecebimento.SalvarAsync();
    }

    public async Task<List<TipoDocumentoViewModel>> ListarTiposDocumento() =>
        (await _tiposDocumento.SelecionarTodos()).OrderBy(x => x.Nome).Select(DominioMapper.ToView).ToList();

    public async Task<TipoDocumentoViewModel> SalvarTipoDocumento(TipoDocumentoViewModel item)
    {
        ValidarNome(item.Nome);
        var id = string.IsNullOrWhiteSpace(item.Id) ? Dinheiro.NovoId() : item.Id;
        var atual = await _tiposDocumento.IQueryable().FirstOrDefaultAsync(x => x.Id == id);
        if (atual == null)
        {
            atual = new TipoDocumento { Id = id };
            _tiposDocumento.Adicionar(atual);
        }

        atual.Nome = item.Nome.Trim();
        atual.Situacao = string.IsNullOrWhiteSpace(item.Situacao) ? SituacaoCadastro.Ativo : item.Situacao;
        await _tiposDocumento.SalvarAsync();
        return DominioMapper.ToView(atual);
    }

    public async Task ExcluirTipoDocumento(string id)
    {
        var item = await _tiposDocumento.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Tipo de documento não encontrado.");
        _tiposDocumento.Deletar(item);
        await _tiposDocumento.SalvarAsync();
    }

    public async Task<List<CondicaoPagamentoViewModel>> ListarCondicoesPagamento() =>
        (await _condicoes.SelecionarTodos()).OrderBy(x => x.Nome).Select(DominioMapper.ToView).ToList();

    public async Task<CondicaoPagamentoViewModel> SalvarCondicaoPagamento(CondicaoPagamentoViewModel item)
    {
        ValidarNome(item.Nome);
        if (item.Parcelas < 1 || item.IntervaloDias < 0)
        {
            throw new MeuCaixaException("Parcelas deve ser maior que zero e o intervalo não pode ser negativo.");
        }

        var id = string.IsNullOrWhiteSpace(item.Id) ? Dinheiro.NovoId() : item.Id;
        var atual = await _condicoes.IQueryable().FirstOrDefaultAsync(x => x.Id == id);
        if (atual == null)
        {
            atual = new CondicaoPagamento { Id = id };
            _condicoes.Adicionar(atual);
        }

        atual.Nome = item.Nome.Trim();
        atual.Parcelas = item.Parcelas;
        atual.IntervaloDias = item.IntervaloDias;
        atual.Situacao = string.IsNullOrWhiteSpace(item.Situacao) ? SituacaoCadastro.Ativo : item.Situacao;
        await _condicoes.SalvarAsync();
        return DominioMapper.ToView(atual);
    }

    public async Task ExcluirCondicaoPagamento(string id)
    {
        var item = await _condicoes.IQueryable().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new MeuCaixaException("Condição de pagamento não encontrada.");
        _condicoes.Deletar(item);
        await _condicoes.SalvarAsync();
    }

    private void GarantirAdministrador()
    {
        if (!_usuario.IsAdministrador)
        {
            throw new MeuCaixaException("Acesso restrito ao Administrador.");
        }
    }

    private static void ValidarNomeDocumento(string nome, string documento)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new MeuCaixaException("Informe o nome ou razão social.");
        }

        if (string.IsNullOrWhiteSpace(documento))
        {
            throw new MeuCaixaException("Informe o CPF/CNPJ.");
        }
    }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new MeuCaixaException("Informe o nome do cadastro.");
        }
    }
}
