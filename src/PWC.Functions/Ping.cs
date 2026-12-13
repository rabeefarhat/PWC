using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace PWC.Functions;

public sealed class Ping
{
    [Function("Ping")]
    public IActionResult Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "ping")] HttpRequest req)
    {
        return new OkObjectResult(new PingResponse("ok", DateTimeOffset.UtcNow));
    }
}

public sealed record PingResponse(string Status, DateTimeOffset Utc);