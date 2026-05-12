
namespace PreASP02G03.Middlewares
{
    public class TestMiddleware
    {
        private readonly RequestDelegate next;

        public TestMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("Recieving the request");

            await next(context);

            Console.WriteLine("Delivering the response");
        }
    }

    public static class TestMiddlewareExtensions
    {
        public static IApplicationBuilder UseTest(this IApplicationBuilder app)
        {
            app.UseMiddleware<TestMiddleware>();
            return app;
        }
    }



}
