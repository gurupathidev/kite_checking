namespace McpClient.Api.Models.Mcp;

public class JsonRpcRequest
{
    public string Jsonrpc { get; set; } = "2.0";
    public string Method { get; set; } = string.Empty;
    public object? Params { get; set; }
    public string? Id { get; set; }
}

public class JsonRpcResponse<T>
{
    public string Jsonrpc { get; set; } = "2.0";
    public T? Result { get; set; }
    public JsonRpcError? Error { get; set; }
    public string? Id { get; set; }
}

public class JsonRpcError
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}
