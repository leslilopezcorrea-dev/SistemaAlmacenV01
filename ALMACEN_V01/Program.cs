using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Entities;
using ALMACEN_V01.Repository;
using ALMACEN_V01.Services;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<AlmacenSistemaContext>(options =>
            options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")));



            //Inyeccion de dependencias
            //Repositoris  
            builder.Services.AddScoped<RepositoryUsuario>();
            builder.Services.AddScoped<RepositoryRol>();
            builder.Services.AddScoped<ServiceUsuario>();


            builder.Services.AddScoped<RepositoryCategoria>();
            builder.Services.AddScoped<ServiceCategoria>();

            builder.Services.AddScoped<RepositoryProveedor>();
            builder.Services.AddScoped<ServiceProveedor>();


            builder.Services.AddScoped<RepositoryCentroC>();
            builder.Services.AddScoped<ServiceCentroC>();

            builder.Services.AddScoped<RepositoryMaquina>();
            builder.Services.AddScoped<ServiceMaquina>();

            builder.Services.AddScoped<RepositoryReceptor>();
            builder.Services.AddScoped<ServiceReceptor>();


            builder.Services.AddScoped<RepositoryUbicacion>();
            builder.Services.AddScoped<ServiceUbicacion>();

            builder.Services.AddScoped<RepositoryTipoInventario>();
            builder.Services.AddScoped<ServiceTipoInventario>();

            builder.Services.AddScoped<RepositoryProducto>();
            builder.Services.AddScoped<ServiceProducto>();

            builder.Services.AddScoped<RepositoryEntrada>();
            builder.Services.AddScoped<ServiceEntrada>();

            builder.Services.AddScoped<RepositoryDetalleEntrada>();
           

            builder.Services.AddScoped<RepositorySalida>();
            builder.Services.AddScoped<ServiceSalida>();

            builder.Services.AddScoped<RepositoryInventario>();
            builder.Services.AddScoped<ServiceInventario>();




            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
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
