using DNMX_Man_Power_Control.Models;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace DNMX_Man_Power_Control
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            var appSettings = builder.Configuration.GetSection("APP");
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Version = appSettings["version"],
                    Title = "Manpower Control",
                    Description = "Manpower Control API"
                });
            });
            
            var connectionString = builder.Configuration.GetConnectionString("dbMCPtest") ?? throw new InvalidOperationException("No se encontró ConnectionStrings:dbMCPtest.");

            builder.Services.AddDbContext<ManpowerContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
            builder.Services.AddHealthChecks();
            builder.Services.AddProblemDetails();
            builder.Services.AddProblemDetails();

            var supportedCultures = new[] { "en", "es", "ja-JP" };
            var defaultCulture = "es";

            var localizationOptions = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(defaultCulture),
                SupportedCultures = supportedCultures.Select(c => new CultureInfo(c)).ToList(),
                SupportedUICultures = supportedCultures.Select(c => new CultureInfo(c)).ToList()
            };

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler();
            }

            app.UseRequestLocalization(localizationOptions);

            app.UseAuthorization();
            app.UseCors(x => x.AllowAnyMethod()
                .AllowAnyOrigin()
                .AllowAnyHeader());

            app.MapControllers();
            app.MapHealthChecks("/health");

            app.Run();
        }
    }
}