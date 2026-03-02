using Microsoft.EntityFrameworkCore;
using TaskNexus.Data;
namespace TaskNexus
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
            sqlServerOptionsAction: sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure();
            }));

            // 2. Agregar Identity (Esto ya agrega Authentication y Authorization internamente, 
            // pero si te da el error, agrégalo explícitamente)
            builder.Services.AddAuthorization(); // <--- ESTA ES LA LÍNEA QUE TE FALTA

            builder.Services.AddControllersWithViews();
            builder.Services.AddControllers();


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

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Projects}/{action=Create}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
