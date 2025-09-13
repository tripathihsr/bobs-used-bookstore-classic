
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Data.Entity;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration from appsettings.json
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Add services to the container
            builder.Services.AddControllersWithViews(options =>
            {
                options.EnableEndpointRouting = true;
            }).AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            });

            builder.Services.AddRazorPages();

            // Configure Entity Framework
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            if (!string.IsNullOrEmpty(connectionString))
            {
                // Using EF6 with .NET Core
                // Note: You'll need to configure DbContext in a separate class
            }

            // Add session support
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Add application settings from Web.config
            builder.Services.Configure<ClientValidationSettings>(options =>
            {
                options.Enabled = builder.Configuration.GetValue<bool>("ClientValidationEnabled", true);
            });

            // Add service configuration
            builder.Services.Configure<ServiceSettings>(options =>
            {
                options.Environment = builder.Configuration.GetValue<string>("Environment", "Development");
                options.Authentication = builder.Configuration.GetValue<string>("Services/Authentication", "local");
                options.Database = builder.Configuration.GetValue<string>("Services/Database", "local");
                options.FileService = builder.Configuration.GetValue<string>("Services/FileService", "local");
                options.ImageValidationService = builder.Configuration.GetValue<string>("Services/ImageValidationService", "local");
                options.LoggingService = builder.Configuration.GetValue<string>("Services/LoggingService", "local");
            });

            // Add authentication configuration
            builder.Services.Configure<AuthenticationSettings>(options =>
            {
                options.CognitoLocalClientId = builder.Configuration.GetValue<string>("Authentication/Cognito/LocalClientId", "");
                options.CognitoAppRunnerClientId = builder.Configuration.GetValue<string>("Authentication/Cognito/AppRunnerClientId", "");
                options.CognitoMetadataAddress = builder.Configuration.GetValue<string>("Authentication/Cognito/MetadataAddress", "");
                options.CognitoDomain = builder.Configuration.GetValue<string>("Authentication/Cognito/CognitoDomain", "");
            });

            // Add file service configuration
            builder.Services.Configure<FileSettings>(options =>
            {
                options.BucketName = builder.Configuration.GetValue<string>("Files/BucketName", "");
                options.CloudFrontDomain = builder.Configuration.GetValue<string>("Files/CloudFrontDomain", "");
            });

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

                endpoints.MapRazorPages();
            });

            app.Run();
        }
    }

    public class ClientValidationSettings
    {
        public bool Enabled { get; set; }
    }

    public class ServiceSettings
    {
        public string Environment { get; set; }
        public string Authentication { get; set; }
        public string Database { get; set; }
        public string FileService { get; set; }
        public string ImageValidationService { get; set; }
        public string LoggingService { get; set; }
    }

    public class AuthenticationSettings
    {
        public string CognitoLocalClientId { get; set; }
        public string CognitoAppRunnerClientId { get; set; }
        public string CognitoMetadataAddress { get; set; }
        public string CognitoDomain { get; set; }
    }

    public class FileSettings
    {
        public string BucketName { get; set; }
        public string CloudFrontDomain { get; set; }
    }
}