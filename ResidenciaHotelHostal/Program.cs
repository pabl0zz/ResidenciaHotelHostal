
using Microsoft.EntityFrameworkCore;
using ResidenciaHotelHostal.Models;
using ResidenciaHotelHostal.Services;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddDbContext<HotelDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("HotelDB")));



builder.Services.AddSession();
builder.Services.AddScoped<ReservacionService>();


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
app.UseSession();


// En Program.cs, después de app.UseSession();
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower();
    var isAuthPath = path?.StartsWith("/auth") == true;
    var isLoggedIn = !string.IsNullOrEmpty(context.Session.GetString("UsuarioId"));

    if (!isAuthPath && !isLoggedIn && path != "/")
    {
        context.Response.Redirect("/Auth/Login");
        return;
    }

    await next();
});
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
