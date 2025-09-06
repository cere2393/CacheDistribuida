
namespace CacheDistribuida.Middlewares
{
    public class LogOperationsMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            Console.WriteLine("Previo a la ejecucion del endpoint");
            Console.WriteLine($"{context.Request.Method} {context.Request.Path}");
            await next.Invoke(context);
        }
    }
}
