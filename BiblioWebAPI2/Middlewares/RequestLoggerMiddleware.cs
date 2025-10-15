using System.Security.Claims;

namespace BiblioWebAPI2.Middlewares;

public class RequestLoggerMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string userName;

        if (context.User.Identity != null && context.User.Identity.IsAuthenticated)
        {
            userName = context.User.FindFirst(ClaimTypes.Name)?.Value ?? "Anonyme";
        }
        else
        {
            userName = "Anonyme";
        }
        Console.WriteLine($"{DateTime.Now:HH:mm:ss}  {context.Request.Method} {context.Request.Path}  User: {userName}");

        await _next(context);

        Console.WriteLine($"{DateTime.Now:HH:mm:ss} Réponse: {context.Response.StatusCode}");
    }
}



