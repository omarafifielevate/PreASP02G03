using Microsoft.Extensions.FileProviders;
using PreASP02G03.Middlewares;

namespace PreASP02G03
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            //app.UseStaticFiles(new StaticFileOptions()
            //{
            //    FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "cv")),
            //    RequestPath = "/cv"
            //});

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Recieving the request");

            //    await next(context);

            //    Console.WriteLine("Delivering the response");
            //});

            //app.UseMiddleware<TestMiddleware>();
            //app.UseTest();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
