using Microsoft.EntityFrameworkCore;
using MoralesAgustinCRUD.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();//

//
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".MoralesCRUD.Session";
    options.IdleTimeout = TimeSpan.FromMinutes(30);
   // options.Http = true;
    //options.IsEssential = true;
});
//

builder.Services.AddDbContext<CrudactividadesContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("cadenaSQL"))

);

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

app.UseSession();//
app.UseRouting();

app.UseAuthorization();

//app.UseSession();//

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Portada}/{id?}");

app.Run();
