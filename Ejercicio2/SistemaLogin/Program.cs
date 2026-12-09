using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie
(
    options =>
    {
        options.Cookie.Name = "UsuarioOriginal";
        options.Cookie.HttpOnly = true;
        options.LoginPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(120);
    }
);
   
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();