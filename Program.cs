namespace MVC02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers(); // API 
            builder.Services.AddControllersWithViews(); // MVC
            var app = builder.Build();
            app.UseStaticFiles();
            //app.MapGet("/", () => "Hello World!");
            app.MapControllerRoute(name: "Deafult",
                pattern: "{Controller=home}/{Action=index}/{id?}");

                
            app.Run();
        }
    }
}
