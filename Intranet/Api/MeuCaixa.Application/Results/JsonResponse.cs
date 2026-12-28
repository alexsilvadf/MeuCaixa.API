namespace MeuCaixa.Application.Results;

public class JsonResponse<T>
{
    public JsonResponse(T itemResponse) : this()
    {
        Data = itemResponse;
        InterromperSeErro = true;
    }

    public JsonResponse()
    {
        CodeResponse = JsonMessageCode.Success;
    }

    public JsonMessageCode CodeResponse { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public bool InterromperSeErro { get; set; }
}

public enum JsonMessageCode
{
    Success = 1,
    Error = 2,
    UnknowError = 3,
    SesssaoExpirada = 4
}
