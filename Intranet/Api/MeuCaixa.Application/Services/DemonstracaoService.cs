using MeuCaixa.Application.Interface;
using MeuCaixa.Core.Entidade;
using MeuCaixa.Core.Excecao;
using MeuCaixa.Core.Interface;
using MeuCaixa.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace MeuCaixa.Application.Services;

public class DemonstracaoService : IDemonstracaoService
{
    private readonly MeuCaixaContexto _contexto;
    private readonly ISenhaHasher _hasher;
    private readonly FluxoCaixaService _fluxo;
    private readonly IUsuarioAutenticadoService _usuario;

    public DemonstracaoService(
        MeuCaixaContexto contexto,
        ISenhaHasher hasher,
        FluxoCaixaService fluxo,
        IUsuarioAutenticadoService usuario)
    {
        _contexto = contexto;
        _hasher = hasher;
        _fluxo = fluxo;
        _usuario = usuario;
    }

    public async Task InicializarAsync()
    {
        await _contexto.Database.EnsureCreatedAsync();
        if (!await _contexto.Usuarios.AnyAsync())
        {
            CargaInicial.Aplicar(_contexto, _hasher.Hash);
            await _contexto.SaveChangesAsync();
        }

        await _fluxo.GarantirPrevistos();
    }

    public async Task RestaurarAsync()
    {
        if (!_usuario.IsAdministrador)
        {
            throw new MeuCaixaException("Somente o Administrador pode restaurar a demonstração.");
        }

        CargaInicial.Limpar(_contexto);
        CargaInicial.Aplicar(_contexto, _hasher.Hash);
        await _contexto.SaveChangesAsync();
        await _fluxo.GarantirPrevistos();
    }
}
