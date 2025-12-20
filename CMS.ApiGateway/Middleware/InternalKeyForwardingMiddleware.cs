public class InternalKeyForwardingMiddleware
{
    private readonly RequestDelegate _next;

    public InternalKeyForwardingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IConfiguration config)
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            var internalKey = config["InternalApiKey"];

            if (!string.IsNullOrWhiteSpace(internalKey))
            {
                context.Request.Headers["X-INTERNAL-KEY"] = internalKey;
            }
        }

        await _next(context);
    }
}