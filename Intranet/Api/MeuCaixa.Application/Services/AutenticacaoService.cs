using MeuCaixa.Application.Interface;
using MeuCaixa.Application.Mapper;
using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.Enums;
using MeuCaixa.Core.Excecao;
using MeuCaixa.Core.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace MeuCaixa.Application.Services;

public class AutenticacaoService : IAutenticacaoService
{
    private readonly IRepositorioGenerico<Usuario> _usuarios;
    private readonly IRepositorioGenerico<Perfil> _perfis;
    private readonly ISenhaHasher _hasher;
    private readonly ITokenService _token;

    public AutenticacaoService(
        IRepositorioGenerico<Usuario> usuarios,
        IRepositorioGenerico<Perfil> perfis,
        ISenhaHasher hasher,
        ITokenService token)
    {
        _usuarios = usuarios;
        _perfis = perfis;
        _hasher = hasher;
        _token = token;
    }

    public async Task<LoginResponse> Autenticar(LoginRequest request)
    {
        var identificador = (request.Identificador ?? request.Usuario ?? request.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(identificador) || string.IsNullOrWhiteSpace(request.Senha))
        {
            throw new MeuCaixaException("Informe o usuário ou e-mail e a senha.");
        }

        var usuario = await _usuarios.IQueryable()
            .FirstOrDefaultAsync(x => x.Situacao == SituacaoCadastro.Ativo &&
                                      (x.Login.ToLower() == identificador || x.Email.ToLower() == identificador));

        if (usuario == null || !_hasher.Verificar(usuario.SenhaHash, request.Senha))
        {
            throw new MeuCaixaException("Usuário ou senha inválidos.");
        }

        var perfil = await _perfis.IQueryable().FirstOrDefaultAsync(x => x.Id == usuario.PerfilId);
        if (perfil == null || perfil.Situacao != SituacaoCadastro.Ativo)
        {
            throw new MeuCaixaException("Perfil de acesso inativo.");
        }

        var sessao = new LoginResponse
        {
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Usuario = usuario.Login,
            Email = usuario.Email,
            PerfilId = perfil.Id,
            PerfilNome = perfil.Nome,
            Permissoes = DominioMapper.Permissoes(perfil.PermissoesJson),
            ManterConectado = request.ManterConectado
        };
        sessao.Token = _token.Gerar(sessao, request.ManterConectado);
        return sessao;
    }

    public async Task<bool> ValidarAdministrador(string? identificador, string? senha)
    {
        var login = (identificador ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(senha))
        {
            return false;
        }

        var usuario = await _usuarios.IQueryable()
            .FirstOrDefaultAsync(x => x.Situacao == SituacaoCadastro.Ativo &&
                                      (x.Login.ToLower() == login || x.Email.ToLower() == login));

        if (usuario == null || !_hasher.Verificar(usuario.SenhaHash, senha))
        {
            return false;
        }

        var perfil = await _perfis.IQueryable().FirstOrDefaultAsync(x => x.Id == usuario.PerfilId);
        if (perfil == null || perfil.Situacao != SituacaoCadastro.Ativo)
        {
            return false;
        }

        var permissoes = DominioMapper.Permissoes(perfil.PermissoesJson);
        return string.Equals(perfil.Nome, "Administrador", StringComparison.OrdinalIgnoreCase)
               || permissoes.Contains("*");
    }
}
