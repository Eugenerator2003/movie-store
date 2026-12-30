using MovieStore.WebApp.Localization;
using MovieStore.WebApp.Services;
using MovieStore.WebApp.Services.Contexts;
using MovieStore.WebApp.Services.Generators;
using My.Extensions.Localization.Json;

namespace MovieStore.WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddJsonLocalization(options =>
            {
                options.ResourcesPath = ["Localization"];
                options.ResourcesType = ResourcesType.CultureBased;
            });
            builder.Services.AddControllersWithViews()
                .AddDataAnnotationsLocalization(options =>
                {
                    options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(LocalizationResource));
                }); ;
            builder.Services.AddScoped<MovieService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
