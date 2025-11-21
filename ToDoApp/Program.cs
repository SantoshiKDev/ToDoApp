var builder = WebApplication.CreateBuilder(args);

// Add MVC services so controllers and views work
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Serve static files (CSS, JS)
app.UseStaticFiles();

// Routing
app.UseRouting();

// Set default route to ToDo controller
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ToDo}/{action=Index}/{id?}");

app.Run();
