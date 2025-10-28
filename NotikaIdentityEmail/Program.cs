using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models.IdentityModels;
using NotikaIdentityEmail.Models.JwtModels;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// DbContext ve Identity
builder.Services.AddDbContext<EmailContext>(); // DbContext ekleme
builder.Services.AddIdentity<AppUser, IdentityRole>() // Identity servislerini ekleme
    .AddEntityFrameworkStores<EmailContext>() // DbContext ile Identity'yi ilişkilendirme
    .AddErrorDescriber<CustomIdentityValidator>() // özelleştirilmiş hata mesajları
    .AddTokenProvider<DataProtectorTokenProvider<AppUser>>(TokenOptions.DefaultProvider); // email için token provider

// JWT Ayarları
builder.Services.Configure<JwtSettingsModel>(builder.Configuration.GetSection("JwtSettingsKey"));

// Cookie + JWT birlikte authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme; // Varsayılan kimlik doğrulama şeması olarak Cookie kullan
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme; // Yetkilendirme zorluğu durumunda Cookie kullan
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = "/Login/UserLogin";
    options.AccessDeniedPath = "/Error/403";
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, opt =>
{
    var jwtSettings = builder.Configuration.GetSection("JwtSettingsKey").Get<JwtSettingsModel>();

    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key))
    };
})

// Google Authentication Konfigürasyonu
    .AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
 {
     options.ClientId = "515409500653-tpfu78h132v28cgm28dueeip2pb86j3l.apps.googleusercontent.com"; // Örnek Client ID
     options.ClientSecret = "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"; // Örnek Client Secret
     options.CallbackPath = "/signin-google"; // default zaten bu ama netlik için yazdık
 });

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStatusCodePagesWithReExecute("/Error/{0}");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Auth sırası önemli
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.IdentityModel.Tokens;
//using NotikaIdentityEmail.Context;
//using NotikaIdentityEmail.Entities;
//using NotikaIdentityEmail.Models.JwtModels;
//using System.Text;

//var builder = WebApplication.CreateBuilder(args);

//// ✅ Add DbContext and Identity
//builder.Services.AddDbContext<EmailContext>();
//builder.Services.AddIdentity<AppUser, IdentityRole>()
//    .AddEntityFrameworkStores<EmailContext>()
//    .AddDefaultTokenProviders()
//    .AddTokenProvider<DataProtectorTokenProvider<AppUser>>(TokenOptions.DefaultProvider);

//// ✅ Add JwtSettings configuration from appsettings.json
//builder.Services.Configure<JwtSettingsModel>(
//    builder.Configuration.GetSection("JwtSettingsKey"));

//// ✅ Authentication configuration
//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
//})
//.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
//{
//    options.LoginPath = "/Login/UserLogin";
//    options.AccessDeniedPath = "/Error/403";
//})
//.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, opt =>
//{
//    var jwtSettings = builder.Configuration.GetSection("JwtSettingsKey").Get<JwtSettingsModel>();
//    opt.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidateAudience = true,
//        ValidateLifetime = true,
//        ValidateIssuerSigningKey = true,
//        ValidIssuer = jwtSettings.Issuer,
//        ValidAudience = jwtSettings.Audience,
//        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key))
//    };
//})
//// ✅ Google authentication
//.AddGoogle(googleOptions =>
//{
//    googleOptions.ClientId = "515409500653-tpfu78h132v28cgm28dueeip2pb86j3l.apps.googleusercontent.com";
//    googleOptions.ClientSecret = "GOCSPX - QUO5jbjcnYFCHzJAnlgnD_jFesol";
//    googleOptions.CallbackPath = "/signin-google";
//});

//// ✅ MVC
//builder.Services.AddControllersWithViews();

//var app = builder.Build();

//// ✅ Error pages
//app.UseStatusCodePagesWithReExecute("/Error/{0}");

//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.Run();