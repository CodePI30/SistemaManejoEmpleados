
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;
using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Application.Services;
using SistemaManejoEmpleados.Domain.Contracts;
using SistemaManejoEmpleados.Domain.FluentDataValidator;
using SistemaManejoEmpleados.Repository.AuthenticationService;
using SistemaManejoEmpleados.Repository.DataActions;
using SistemaManejoEmpleados.Repository.DependencyInjectionRepository;
using System.Reflection;

namespace SistemaManejoEmpleados.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.


            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddRepository(builder.Configuration);


            // Fluent Validation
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


            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Mi API",
                    Version = "v1"
                });

                c.AddSecurityDefinition("Authorization", new OpenApiSecurityScheme
                {
                    Description = "Ingrese el token que le otorgo el endpoint /api/Auth/login",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Authorization"
                            }
                        },
                        Array.Empty<string>()
                    }
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
            });


            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                    };
                });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
