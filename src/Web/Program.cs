using EternalPhoto.ServiceDefaults;
using EternalPhoto.Web.Components;
using EternalPhoto.Web.Data;
using EternalPhoto.Web.Models;
using EternalPhoto.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Database
builder.AddNpgsqlDbContext<AppDbContext>("eternalphoto");

// Auth
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// Razor Pages (for login/logout)
builder.Services.AddRazorPages();

// Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// MVC Controllers (for images API)
builder.Services.AddControllers();

// Services
builder.Services.AddScoped<GaleriaService>();
builder.Services.AddScoped<BlogService>();
builder.Services.AddScoped<ReservaService>();
builder.Services.AddScoped<ImageService>();
builder.Services.AddScoped<EmailService>();

var app = builder.Build();

// Migrate DB and seed admin user
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    // Seed config
    if (!await db.ConfiguracoesSite.AnyAsync())
    {
        db.ConfiguracoesSite.Add(new ConfiguracaoSite
        {
            Id = 1,
            BioTexto = "Fotógrafo profissional desde 2020, apaixonado pela arte desde 2002. Especializado em retratos e eventos.",
            BioTextoCompleto = """
                Olá, sou o Danilo Saraiva, fotógrafo profissional sob o nome artístico "Danisky Photo".
                A minha paixão pela fotografia começou em 2002, mas foi em 2020 que dei o passo para a
                profissionalizar. Especializo-me em retratos e cobertura de eventos, procurando sempre
                capturar momentos autênticos e emoções genuínas.
                """,
            EmailContacto = "foto@dsaraiva.pt",
            InstagramUrl = "https://instagram.com/daniskyphoto",
            FacebookUrl = "https://facebook.com/daniskyphoto",
            BehanceUrl = "https://behance.net/daniskyphoto",
            LinkedInUrl = "https://linkedin.com/in/daniskyphoto"
        });
        await db.SaveChangesAsync();
    }

    // Seed admin user
    if (!await db.UtilizadoresAdmin.AnyAsync())
    {
        var adminPassword = builder.Configuration["ADMIN_PASSWORD"] ?? "Admin@123!";
        db.UtilizadoresAdmin.Add(new UtilizadorAdmin
        {
            Username = "admin",
            PasswordHash = EternalPhoto.Web.Pages.LoginModel.HashPassword(adminPassword),
            Role = "Admin"
        });
        await db.SaveChangesAsync();
    }
}

app.MapDefaultEndpoints();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorPages();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
