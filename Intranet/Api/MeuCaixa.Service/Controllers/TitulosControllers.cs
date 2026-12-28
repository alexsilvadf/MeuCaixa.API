using MeuCaixa.Application.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MeuCaixa.Service.Controllers;

public abstract class TitulosControllerBase : ApiControllerBase
{
    private readonly ITituloService _titulos;
    private readonly string _tipo;

    protected TitulosControllerBase(ITituloService titulos, string tipo)
    {
        _titulos = titulos;
        _tipo = tipo;
    }

    [HttpGet]
    public async Task<IActionResult> Listar() => OkData(await _titulos.Listar(_tipo));

    [HttpGet("{id}")]
    public async Task<IActionResult> Obter(string id) => OkData(await _titulos.Obter(_tipo, id));

    [HttpGet("pessoa/{pessoaId}")]
    public async Task<IActionResult> PorPessoa(string pessoaId) => OkData(await _titulos.PorPessoa(_tipo, pessoaId));

    [HttpPost]
    public async Task<IActionResult> Salvar([FromBody] TituloFormViewModel form) =>
        OkData(await _titulos.Salvar(_tipo, form), "Título salvo com sucesso.");

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(string id, [FromBody] TituloFormViewModel form) =>
        OkData(await _titulos.Salvar(_tipo, form, id), "Título salvo com sucesso.");

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(string id)
    {
        await _titulos.Excluir(_tipo, id);
        return OkData(true, "Título excluído com sucesso.");
    }

    [HttpPost("{id}/liquidar")]
    public async Task<IActionResult> Liquidar(string id, [FromBody] LiquidacaoFormViewModel form) =>
        OkData(await _titulos.Liquidar(_tipo, id, form), "Liquidação registrada com sucesso.");

    [HttpPost("{id}/cancelar")]
    public async Task<IActionResult> Cancelar(string id)
    {
        await _titulos.Cancelar(_tipo, id);
        return OkData(true, "Título cancelado com sucesso.");
    }

    [HttpPost("{id}/parcelar")]
    public async Task<IActionResult> Parcelar(string id, [FromBody] ParcelarFormViewModel form) =>
        OkData(await _titulos.Parcelar(_tipo, id, form.Quantidade, form.IntervaloDias), "Parcelas geradas com sucesso.");

    [HttpPost("{id}/duplicar")]
    public async Task<IActionResult> Duplicar(string id) =>
        OkData(await _titulos.Duplicar(_tipo, id), "Título duplicado com sucesso.");
}

[Route("api/[controller]")]
[ApiController]
public class ContasReceberController : TitulosControllerBase
{
    public ContasReceberController(ITituloService titulos) : base(titulos, "receber")
    {
    }
}

[Route("api/[controller]")]
[ApiController]
public class ContasPagarController : TitulosControllerBase
{
    public ContasPagarController(ITituloService titulos) : base(titulos, "pagar")
    {
    }
}
