using System.Text.Json;
using MeuCaixa.Application.Results;
using MeuCaixa.Core.Excecao;

namespace MeuCaixa.Service.Middleware;

public class ErrorHandlerMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception error)
        {
            var content = new JsonResponse<object>();
            var autenticacao = error is MeuCaixaException &&
                               (error.Message.Contains("Usuário ou senha inválidos", StringComparison.OrdinalIgnoreCase) ||
                                error.Message.Contains("Perfil de acesso inativo", StringComparison.OrdinalIgnoreCase));

            if (error is MeuCaixaException)
            {
                content.CodeResponse = JsonMessageCode.Error;
            }
            else
            {
                content.CodeResponse = JsonMessageCode.UnknowError;
            }

            content.Message = error.InnerException?.Message ?? error.Message;

            var response = context.Response;
            response.ContentType = "application/json";
            response.StatusCode = autenticacao ? StatusCodes.Status401Unauthorized
                : error is MeuCaixaException ? StatusCodes.Status400BadRequest
                : StatusCodes.Status500InternalServerError;

            var result = JsonSerializer.Serialize(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            await response.WriteAsync(result);
        }
    }
}
