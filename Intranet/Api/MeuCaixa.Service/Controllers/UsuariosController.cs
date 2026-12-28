using MeuCaixa.Application.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MeuCaixa.Service.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsuariosController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;

    public UsuariosController(ICadastroService cadastro)
    {
        _cadastro = cadastro;
    }

    [HttpGet]
    public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarUsuarios());

    [HttpGet("{id}")]
    public async Task<IActionResult> Obter(string id) => OkData(await _cadastro.ObterUsuario(id));

    [HttpPost]
    public async Task<IActionResult> Salvar([FromBody] UsuarioViewModel usuario) =>
        OkData(await _cadastro.SalvarUsuario(usuario), "Usuário salvo com sucesso.");

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(string id, [FromBody] UsuarioViewModel usuario)
    {
        usuario.Id = id;
        return OkData(await _cadastro.SalvarUsuario(usuario), "Usuário salvo com sucesso.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(string id)
    {
        await _cadastro.ExcluirUsuario(id);
        return OkData(true, "Usuário excluído com sucesso.");
    }
}
