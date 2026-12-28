using MeuCaixa.Application.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MeuCaixa.Service.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientesController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;
    private readonly ICreditoService _credito;

    public ClientesController(ICadastroService cadastro, ICreditoService credito)
    {
        _cadastro = cadastro;
        _credito = credito;
    }

    [HttpGet]
    public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarClientes());

    [HttpGet("{id}")]
    public async Task<IActionResult> Obter(string id) => OkData(await _cadastro.ObterCliente(id));

    [HttpGet("{id}/credito")]
    public async Task<IActionResult> Credito(string id) => OkData(await _credito.Calcular(id));

    [HttpGet("{id}/titulos")]
    public async Task<IActionResult> Titulos(string id) => OkData(await _credito.TitulosCliente(id));

    [HttpPost]
    public async Task<IActionResult> Salvar([FromBody] ClienteViewModel cliente) =>
        OkData(await _cadastro.SalvarCliente(cliente), "Cliente salvo com sucesso.");

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(string id, [FromBody] ClienteViewModel cliente)
    {
        cliente.Id = id;
        return OkData(await _cadastro.SalvarCliente(cliente), "Cliente salvo com sucesso.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(string id)
    {
        await _cadastro.ExcluirCliente(id);
        return OkData(true, "Cliente excluído com sucesso.");
    }
}
