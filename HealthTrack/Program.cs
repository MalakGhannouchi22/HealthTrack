using System;
using Microsoft.EntityFrameworkCore;
using HealthTrack.Data;
using HealthTrack.Services;

namespace HealthTrack
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configuration de la base de données
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("La chaîne de connexion 'DefaultConnection' est manquante dans appsettings.json");
            }
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Configuration des services
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IMedecinService, MedecinService>();
            builder.Services.AddScoped<IRendezVousService, RendezVousService>();
            builder.Services.AddScoped<IPdfService, PdfService>();

            // Configuration de la session (pour l'authentification simple)
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Sera Secure en production avec HTTPS
            });

            // Configuration CORS - Sécurisé
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigins", policy =>
                {
                    // En développement, permettre localhost
                    if (builder.Environment.IsDevelopment())
                    {
                        policy.WithOrigins("http://localhost:5164", "https://localhost:7086", "http://localhost:15377", "https://localhost:44322")
                              .AllowAnyMethod()
                              .AllowAnyHeader()
                              .AllowCredentials();
                    }
                    else
                    {
                        // En production, spécifier les origines autorisées depuis la configuration
                        // Si non configuré, utiliser une valeur par défaut (à remplacer en production)
                        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
                                           ?? new[] { "https://votre-domaine.com" };
                        policy.WithOrigins(allowedOrigins)
                              .AllowAnyMethod()
                              .AllowAnyHeader()
                              .AllowCredentials();
                    }
                });
            });

            // Configuration des contrôleurs MVC
            builder.Services.AddControllersWithViews(options =>
            {
                // Protection CSRF globale
                options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
            });

            var app = builder.Build();

            // Configuration du pipeline HTTP
            // Ordre important : Exception handling → HTTPS → Static Files → Routing → CORS → Session → Authorization → Endpoints
            
            // 1. Gestion des exceptions (doit être en premier)
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // 2. Redirection HTTPS (doit être avant CORS et Static Files)
            if (!app.Environment.IsDevelopment() || app.Configuration.GetValue<int?>("HTTPS_PORT") != null)
            {
                app.UseHttpsRedirection();
            }

            // 3. Fichiers statiques (CSS, JS, images)
            app.UseStaticFiles();

            // 4. Routing (doit être avant CORS si AllowCredentials est utilisé)
            app.UseRouting();

            // 5. CORS (doit être après UseRouting si AllowCredentials est utilisé)
            app.UseCors("AllowSpecificOrigins");

            // 6. Session (doit être après UseRouting)
            app.UseSession();

            // 7. Autorisation
            app.UseAuthorization();

            // 8. Endpoints (routing des contrôleurs)
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Démarrer l'application
            app.Run();
        }
    }
}
