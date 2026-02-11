namespace ex04_MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {


            // .https://learn.microsoft.com/fr-fr/dotnet/api/system.security.cryptography.md5?view=net-8.0


            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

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
                pattern: "{controller=Warehouse}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
