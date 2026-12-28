using MeuCaixa.Application.Results;
using Microsoft.AspNetCore.Mvc;

namespace MeuCaixa.Service.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult OkData<T>(T data, string? message = null)
    {
        return new JsonResult(new JsonResponse<T>
        {
            Data = data,
            Message = message,
            CodeResponse = JsonMessageCode.Success
        });
    }
}
