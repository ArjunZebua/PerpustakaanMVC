using Microsoft.EntityFrameworkCore;
using Perpustakaan.Interface;
using Perpustakaan.Models;
using Perpustakaan.Service;

var builder = WebApplication.CreateBuilder(args);

var serverVersion = new MySqlServerVersion(new Version(8, 0, 29));

builder.Services.AddDbContext<ApplicationContext>(
    dbContextOptions => dbContextOptions
        .UseMySql(builder.Configuration.GetConnectionString("MySQLconnection"), serverVersion)
        .LogTo(Console.WriteLine, LogLevel.Information)
        .EnableSensitiveDataLogging()
        .EnableDetailedErrors()
);

// Tambahkan Authentication + Cookie
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/HalamanLoginDanRegister/HalamanLogin"; // redirect ke login
        options.AccessDeniedPath = "/HalamanLoginDanRegister/AccessDenied"; // kalau ditolak
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // session 30 menit
        options.SlidingExpiration = true; // auto refresh cookie
    });

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ILoginLayout, LoginLayoutService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUser, UserService>();
builder.Services.AddScoped<IBuku, BukuService>();
builder.Services.AddScoped<IPeminjaman,PeminjamanService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Harus urut: Authentication dulu baru Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=HalamanLoginDanRegister}/{action=HalamanLogin}/{id?}");

app.Run();
