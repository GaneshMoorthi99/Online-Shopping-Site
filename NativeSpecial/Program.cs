var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var app = builder.Build();
app.UseStaticFiles();


//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}"
//    );


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Loginpage}/{id?}")
    .WithStaticAssets();
app.Run();