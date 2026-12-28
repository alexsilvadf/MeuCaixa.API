using MeuCaixa.Application.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MeuCaixa.Service.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FornecedoresController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;
    private readonly ITituloService _titulos;

    public FornecedoresController(ICadastroService cadastro, ITituloService titulos)
    {
        _cadastro = cadastro;
        _titulos = titulos;
    }

    [HttpGet]
    public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarFornecedores());

    [HttpGet("{id}")]
    public async Task<IActionResult> Obter(string id) => OkData(await _cadastro.ObterFornecedor(id));

    [HttpGet("{id}/titulos")]
    public async Task<IActionResult> Titulos(string id) => OkData(await _titulos.PorPessoa("pagar", id));

    [HttpPost]
    public async Task<IActionResult> Salvar([FromBody] FornecedorViewModel fornecedor) =>
        OkData(await _cadastro.SalvarFornecedor(fornecedor), "Fornecedor salvo com sucesso.");

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(string id, [FromBody] FornecedorViewModel fornecedor)
    {
        fornecedor.Id = id;
        return OkData(await _cadastro.SalvarFornecedor(fornecedor), "Fornecedor salvo com sucesso.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(string id)
    {
        await _cadastro.ExcluirFornecedor(id);
        return OkData(true, "Fornecedor excluído com sucesso.");
    }
}
