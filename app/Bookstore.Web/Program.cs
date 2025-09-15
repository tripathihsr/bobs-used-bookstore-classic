
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Data.Entity;
using Newtonsoft.Json;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register Entity Framework context
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            builder.Services.AddSingleton<System.Data.Entity.DbContext>(provider =>
            {
                return new System.Data.Entity.DbContext(connectionString);
            });

            // Add configuration settings from Web.config appSettings
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Configure client validation
            builder.Services.AddControllersWithViews(options =>
            {
                options.EnableEndpointRouting = false;
            })
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });

            // Add built-in logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Add session support if needed
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add custom app settings from Web.config
            builder.Services.Configure<AppSettings>(builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                // Register all areas
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Default route
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            app.Run();
        }
    }

    public class AppSettings
    {
        public string Environment { get; set; }
        public ServicesConfig Services { get; set; }
        public AuthenticationConfig Authentication { get; set; }
        public FilesConfig Files { get; set; }
    }

    public class ServicesConfig
    {
        public string Authentication { get; set; }
        public string Database { get; set; }
        public string FileService { get; set; }
        public string ImageValidationService { get; set; }
        public string LoggingService { get; set; }
    }

    public class AuthenticationConfig
    {
        public CognitoConfig Cognito { get; set; }
    }

    public class CognitoConfig
    {
        public string LocalClientId { get; set; }
        public string AppRunnerClientId { get; set; }
        public string MetadataAddress { get; set; }
        public string CognitoDomain { get; set; }
    }

    public class FilesConfig
    {
        public string BucketName { get; set; }
        public string CloudFrontDomain { get; set; }
    }
}
