using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.EntityFramework;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http; // SameSiteMode için gerekli

var builder = WebApplication.CreateBuilder(args);

// --- SERVÝS KAYITLARI ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Kimlik Doðrulama Servisi (GÜVENLÝK AYARLARI EKLENMÝÞ HALÝ)
builder.Services.AddAuthentication("MyCookieAuth").AddCookie("MyCookieAuth", options =>
{
    options.Cookie.Name = "MyCookieAuth";
    options.LoginPath = "/Account/Login";
    //options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(120);

    // BU ÝKÝ SATIR GÜVENLÝK UYARISINI ÇÖZER
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// Katmanlý Mimari Servisleri
builder.Services.AddScoped<IUserService, UserManager>();
builder.Services.AddScoped<IUserDal, EfUserDal>();

builder.Services.AddScoped<IGoalService, GoalManager>();
builder.Services.AddScoped<IGoalDal, EfGoalDal>();

builder.Services.AddScoped<IDailyLogService, DailyLogManager>();
builder.Services.AddScoped<IDailyLogDal, EfDailyLogDal>();

builder.Services.AddScoped<INoteService, NoteManager>();
builder.Services.AddScoped<INoteDal, EfNoteDal>();  

builder.Services.AddControllersWithViews();

// Session servisi ekleniyor
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// --- HTTP ÝSTEK ÝÞ HATTI (MIDDLEWARE) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//Gelen tüm HTTP isteklerini HTTPS'e yönlendirir.
app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();

app.UseSession(); // Session middleware'ini ekle


// BU ÝKÝ SATIRIN SIRALAMASI ÇOK ÖNEMLÝ
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();