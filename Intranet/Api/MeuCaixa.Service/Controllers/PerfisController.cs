using MeuCaixa.Application.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MeuCaixa.Service.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PerfisController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;

    public PerfisController(ICadastroService cadastro)
    {
        _cadastro = cadastro;
    }

    [HttpGet]
    public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarPerfis());

    [HttpGet("{id}")]
    public async Task<IActionResult> Obter(string id) => OkData(await _cadastro.ObterPerfil(id));

    [HttpPost]
    public async Task<IActionResult> Salvar([FromBody] PerfilViewModel perfil) =>
        OkData(await _cadastro.SalvarPerfil(perfil), "Perfil salvo com sucesso.");

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(string id, [FromBody] PerfilViewModel perfil)
    {
        perfil.Id = id;
        return OkData(await _cadastro.SalvarPerfil(perfil), "Perfil salvo com sucesso.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(string id)
    {
        await _cadastro.ExcluirPerfil(id);
        return OkData(true, "Perfil excluído com sucesso.");
    }
}
