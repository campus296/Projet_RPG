
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;
using MyLittleRPG.Services;
using System;
using System.Text.Json.Serialization;

namespace MyLittleRPG
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(opt =>
            {
                opt.AddPolicy("CorsPolicy", policyBuilder =>
                {
                    policyBuilder
                        .WithOrigins( "http://localhost:8080", "http://localhost:8000", "http://localhost:5500")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            // Add services to the container.

            builder.Services.AddControllers()
             .AddJsonOptions(options =>
             {
                 options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                 options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
             });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Add Entity Framework
            builder.Services.AddDbContext<MyLittleRPGContext>(options =>
                options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"), ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))));

            builder.Services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "MyLittleRPG.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.None;

                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = 401;
                    return Task.CompletedTask;
                };

                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = 403;
                    return Task.CompletedTask;
                };
            });

            builder.Services.AddAuthorization();

            builder.Services.AddScoped<ExplorationService>();
            builder.Services.AddScoped<GenererTuilesService>();
            builder.Services.AddScoped<InstanceMonsterService>();
            builder.Services.AddScoped<VilleService>();
            builder.Services.AddScoped<CombatService>();
            var app = builder.Build();

            // Générer toutes les tuiles du monde au démarrage de l'application, générer les monstres et initialiser les villes domiciles pour tous les personnages
            using (var scope = app.Services.CreateScope())
            {
                var service = scope.ServiceProvider
                    .GetRequiredService<GenererTuilesService>();

                await service.GenererCarteCompleteAsync();

                var monsterService = scope.ServiceProvider
                    .GetRequiredService<InstanceMonsterService>();

                await monsterService.GenererMonstresAsync();

                var villeService = scope.ServiceProvider
                    .GetRequiredService<VilleService>();

                await villeService.InitialiserVillesDomicilesAsync();
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("CorsPolicy");

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
