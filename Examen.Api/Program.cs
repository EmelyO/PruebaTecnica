
using Examen.Application.Interfaces.Repositories;
using Examen.Application.Interfaces.Services;
using Examen.Application.Services;
using Examen.Persistence.Context;
using Examen.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;

namespace Examen.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<ExamenContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("Db")));

            builder.Services.AddScoped<IFacturasRepository, FacturasRepository>();
            builder.Services.AddScoped<IFacturasDetalleRepository, FacturasDetalleRepository>();

            builder.Services.AddTransient<IFacturasService, FacturasService>();
            builder.Services.AddTransient<IFacturasDetalleService, FacturasDetalleService>();

            

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
