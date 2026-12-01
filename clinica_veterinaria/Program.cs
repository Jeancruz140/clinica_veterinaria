using clinica_veterinaria.Data;
using clinica_veterinaria.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ClinicaVeterinariaContext>(options =>
 options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));


// Add services to the container.
builder.Services.AddControllersWithViews();
// Configuración de la autenticación mediante cookies.
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme
).AddCookie(opciones =>
{
    opciones.LoginPath = "/Acceso/Index";
    opciones.AccessDeniedPath = "/Acceso/AccesoDenegado";
    opciones.ExpireTimeSpan = TimeSpan.FromHours(1);
});
builder.Services.AddAuthorization();

builder.Services.AddScoped<PasswordHasher<Usuario>>();
builder.Services.AddScoped<IGestionar<Propietario>, GestionarPropietarios>();
builder.Services.AddScoped<IConsultar<Propietario>, GestionarPropietarios>();
builder.Services.AddScoped<IGestionar<Mascota>, GestionarMascotas>();
builder.Services.AddScoped<IConsultar<Mascota>, GestionarMascotas>();
builder.Services.AddScoped<IGestionar<Veterinario>, GestionarVeterinarios>();
builder.Services.AddScoped<IConsultar<Veterinario>, GestionarVeterinarios>();
builder.Services.AddScoped<IGestionar<HorarioVeterinario>, GestionarHorarios>();
builder.Services.AddScoped<IGestionar<Medicamento>, GestionarMedicamentos>();
builder.Services.AddScoped<IGestionar<Servicio>, GestionarServicios>();
builder.Services.AddScoped<IGestionarCitas, GestionarCitas>();
builder.Services.AddScoped<IOperacionesCitas, OperacionesCitas>();
builder.Services.AddScoped<IOperacionesAtencion, OperacionesAtencion>();
builder.Services.AddScoped<IGestionar<Mascota>, GestionarMascotas>();
builder.Services.AddScoped<IConsultarHistoria, GestionarMascotas>();
builder.Services.AddScoped<IGestionarInformes, GestionarInformes>();
builder.Services.AddScoped<IGenerarPdf, GenerarPdf>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
