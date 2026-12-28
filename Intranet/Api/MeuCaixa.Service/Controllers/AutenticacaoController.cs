using MeuCaixa.Application.Interface;
using MeuCaixa.Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MeuCaixa.Service.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AutenticacaoController : ApiControllerBase
{
    private readonly IAutenticacaoService _autenticacao;

    public AutenticacaoController(IAutenticacaoService autenticacao)
    {
        _autenticacao = autenticacao;
    }

    [AllowAnonymous]
    [HttpPost("autenticar")]
    public async Task<IActionResult> Autenticar([FromBody] LoginRequest request)
    {
        var resultado = await _autenticacao.Autenticar(request);
        return OkData(resultado);
    }
}
