using MeuCaixa.Application.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MeuCaixa.Service.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContasFinanceirasController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;

    public ContasFinanceirasController(ICadastroService cadastro)
    {
        _cadastro = cadastro;
    }

    [HttpGet]
    public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarContasFinanceiras());

    [HttpGet("{id}")]
    public async Task<IActionResult> Obter(string id) => OkData(await _cadastro.ObterContaFinanceira(id));

    [HttpPost]
    public async Task<IActionResult> Salvar([FromBody] ContaFinanceiraViewModel conta) =>
        OkData(await _cadastro.SalvarContaFinanceira(conta), "Conta financeira salva com sucesso.");

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(string id, [FromBody] ContaFinanceiraViewModel conta)
    {
        conta.Id = id;
        return OkData(await _cadastro.SalvarContaFinanceira(conta), "Conta financeira salva com sucesso.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(string id)
    {
        await _cadastro.ExcluirContaFinanceira(id);
        return OkData(true, "Conta financeira excluída com sucesso.");
    }
}
