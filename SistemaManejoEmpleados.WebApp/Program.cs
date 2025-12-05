using FluentValidation;
using FluentValidation.AspNetCore;
using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Application.Services;
using SistemaManejoEmpleados.Domain.Contracts;
using SistemaManejoEmpleados.Domain.FluentDataValidator;
using SistemaManejoEmpleados.Repository.AuthenticationService;
using SistemaManejoEmpleados.Repository.DataActions;
using SistemaManejoEmpleados.Repository.DependencyInjectionRepository;

namespace SistemaManejoEmpleados.WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddRepository(builder.Configuration);

            builder.Services.AddValidatorsFromAssemblyContaining<CargosValidator>();

            builder.Services.AddValidatorsFromAssemblyContaining<DepartamentosValidator>();

            builder.Services.AddValidatorsFromAssemblyContaining<EmpleadosValidator>();

            builder.Services.AddFluentValidationAutoValidation();

            builder.Services.AddFluentValidationClientsideAdapters();


            // Data
            builder.Services.AddScoped<ICargosData, CargosData>();
            builder.Services.AddScoped<IDepartamentosData, DepartamentosData>();
            builder.Services.AddScoped<IEmpleadosData, EmpleadosData>();
            builder.Services.AddScoped<IUsuariosData, UsuariosData>();
            builder.Services.AddScoped<IAuthService, AuthService>();

            // Services
            builder.Services.AddScoped<ICargosService, CargosService>();
            builder.Services.AddScoped<IDepartamentosService, DepartamentosService>();
            builder.Services.AddScoped<IEmpleadosService, EmpleadosService>();
            builder.Services.AddScoped<IUsuarioService, UsuarioService>();
            builder.Services.AddScoped<IAuthentication, Authentication>();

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

            app.MapGet("/", context =>
            {
                context.Response.Redirect("/login");
                return Task.CompletedTask;
            });

            app.MapControllerRoute(
                name: "auth_login",
                pattern: "login",
                defaults: new { controller = "Auth", action = "Login" });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
