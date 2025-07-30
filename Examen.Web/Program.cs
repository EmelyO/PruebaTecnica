using Examen.Web.Services.insurance;

namespace Examen.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddHttpClient("ExamenApi", client =>
            {
                client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("Apiconfig:BaseUrl") ?? "https://localhost:5001/");
            });

            builder.Services.AddTransient<IFacturaHttpService, FacturaHttpService>();
            builder.Services.AddTransient<IFacturaDetalleHttpService, FacturaDetalleHttpService>(); 
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
