using MeuCaixa.Application.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MeuCaixa.Service.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CreditoController : ApiControllerBase
{
    private readonly ICreditoService _credito;
    public CreditoController(ICreditoService credito) => _credito = credito;

    [HttpGet("{clienteId}")]
    public async Task<IActionResult> Obter(string clienteId) => OkData(await _credito.Calcular(clienteId));
}

[Route("api/[controller]")]
[ApiController]
public class DashboardController : ApiControllerBase
{
    private readonly IDashboardService _dashboard;
    public DashboardController(IDashboardService dashboard) => _dashboard = dashboard;

    [HttpGet]
    public async Task<IActionResult> Consultar([FromQuery] string? inicio, [FromQuery] string? fim) =>
        OkData(await _dashboard.Consultar(inicio, fim));
}

[Route("api/[controller]")]
[ApiController]
public class FluxoCaixaController : ApiControllerBase
{
    private readonly IFluxoCaixaService _fluxo;
    public FluxoCaixaController(IFluxoCaixaService fluxo) => _fluxo = fluxo;

    [HttpGet]
    public async Task<IActionResult> Consultar(
        [FromQuery] string visao = "mensal",
        [FromQuery] string? referencia = null,
        [FromQuery] string? inicio = null,
        [FromQuery] string? fim = null) =>
        OkData(await _fluxo.Consultar(visao, referencia, inicio, fim));
}

[Route("api/[controller]")]
[ApiController]
public class RelatoriosController : ApiControllerBase
{
    private readonly IRelatorioService _relatorios;
    public RelatoriosController(IRelatorioService relatorios) => _relatorios = relatorios;

    [HttpGet("{id}")]
    public async Task<IActionResult> Gerar(string id, [FromQuery] RelatorioFiltroViewModel filtro) =>
        OkData(await _relatorios.Gerar(id, filtro));
}

[Route("api/[controller]")]
[ApiController]
public class DemonstracaoController : ApiControllerBase
{
    private readonly IDemonstracaoService _demonstracao;
    public DemonstracaoController(IDemonstracaoService demonstracao) => _demonstracao = demonstracao;

    [HttpPost("restaurar")]
    public async Task<IActionResult> Restaurar()
    {
        await _demonstracao.RestaurarAsync();
        return OkData(true, "Demonstração restaurada com sucesso.");
    }
}
