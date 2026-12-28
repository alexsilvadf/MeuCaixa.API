using MeuCaixa.Application.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MeuCaixa.Service.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;
    public CategoriasController(ICadastroService cadastro) => _cadastro = cadastro;

    [HttpGet] public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarCategorias());
    [HttpPost] public async Task<IActionResult> Salvar([FromBody] CategoriaViewModel item) => OkData(await _cadastro.SalvarCategoria(item));
    [HttpPut("{id}")] public async Task<IActionResult> Atualizar(string id, [FromBody] CategoriaViewModel item) { item.Id = id; return OkData(await _cadastro.SalvarCategoria(item)); }
    [HttpDelete("{id}")] public async Task<IActionResult> Excluir(string id) { await _cadastro.ExcluirCategoria(id); return OkData(true); }
}

[Route("api/[controller]")]
[ApiController]
public class CentrosCustoController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;
    public CentrosCustoController(ICadastroService cadastro) => _cadastro = cadastro;

    [HttpGet] public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarCentrosCusto());
    [HttpPost] public async Task<IActionResult> Salvar([FromBody] CentroCustoViewModel item) => OkData(await _cadastro.SalvarCentroCusto(item));
    [HttpPut("{id}")] public async Task<IActionResult> Atualizar(string id, [FromBody] CentroCustoViewModel item) { item.Id = id; return OkData(await _cadastro.SalvarCentroCusto(item)); }
    [HttpDelete("{id}")] public async Task<IActionResult> Excluir(string id) { await _cadastro.ExcluirCentroCusto(id); return OkData(true); }
}

[Route("api/[controller]")]
[ApiController]
public class FormasPagamentoController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;
    public FormasPagamentoController(ICadastroService cadastro) => _cadastro = cadastro;

    [HttpGet] public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarFormasPagamento());
    [HttpPost] public async Task<IActionResult> Salvar([FromBody] FormaFinanceiraViewModel item) => OkData(await _cadastro.SalvarFormaPagamento(item));
    [HttpPut("{id}")] public async Task<IActionResult> Atualizar(string id, [FromBody] FormaFinanceiraViewModel item) { item.Id = id; return OkData(await _cadastro.SalvarFormaPagamento(item)); }
    [HttpDelete("{id}")] public async Task<IActionResult> Excluir(string id) { await _cadastro.ExcluirFormaPagamento(id); return OkData(true); }
}

[Route("api/[controller]")]
[ApiController]
public class FormasRecebimentoController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;
    public FormasRecebimentoController(ICadastroService cadastro) => _cadastro = cadastro;

    [HttpGet] public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarFormasRecebimento());
    [HttpPost] public async Task<IActionResult> Salvar([FromBody] FormaFinanceiraViewModel item) => OkData(await _cadastro.SalvarFormaRecebimento(item));
    [HttpPut("{id}")] public async Task<IActionResult> Atualizar(string id, [FromBody] FormaFinanceiraViewModel item) { item.Id = id; return OkData(await _cadastro.SalvarFormaRecebimento(item)); }
    [HttpDelete("{id}")] public async Task<IActionResult> Excluir(string id) { await _cadastro.ExcluirFormaRecebimento(id); return OkData(true); }
}

[Route("api/[controller]")]
[ApiController]
public class TiposDocumentoController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;
    public TiposDocumentoController(ICadastroService cadastro) => _cadastro = cadastro;

    [HttpGet] public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarTiposDocumento());
    [HttpPost] public async Task<IActionResult> Salvar([FromBody] TipoDocumentoViewModel item) => OkData(await _cadastro.SalvarTipoDocumento(item));
    [HttpPut("{id}")] public async Task<IActionResult> Atualizar(string id, [FromBody] TipoDocumentoViewModel item) { item.Id = id; return OkData(await _cadastro.SalvarTipoDocumento(item)); }
    [HttpDelete("{id}")] public async Task<IActionResult> Excluir(string id) { await _cadastro.ExcluirTipoDocumento(id); return OkData(true); }
}

[Route("api/[controller]")]
[ApiController]
public class CondicoesPagamentoController : ApiControllerBase
{
    private readonly ICadastroService _cadastro;
    public CondicoesPagamentoController(ICadastroService cadastro) => _cadastro = cadastro;

    [HttpGet] public async Task<IActionResult> Listar() => OkData(await _cadastro.ListarCondicoesPagamento());
    [HttpPost] public async Task<IActionResult> Salvar([FromBody] CondicaoPagamentoViewModel item) => OkData(await _cadastro.SalvarCondicaoPagamento(item));
    [HttpPut("{id}")] public async Task<IActionResult> Atualizar(string id, [FromBody] CondicaoPagamentoViewModel item) { item.Id = id; return OkData(await _cadastro.SalvarCondicaoPagamento(item)); }
    [HttpDelete("{id}")] public async Task<IActionResult> Excluir(string id) { await _cadastro.ExcluirCondicaoPagamento(id); return OkData(true); }
}
