using Microsoft.EntityFrameworkCore;
using SvnrValidierungsTool.Data;
using SvnrValidierungsTool.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC (Controller + Views)
builder.Services.AddControllersWithViews();

// Datenbank: SQLite über Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Standard")));

// Eigene Services (Dependency Injection)
builder.Services.AddSingleton<ISvnrValidator, SvnrValidator>();
builder.Services.AddSingleton<IQrCodeService, QrCodeService>();
builder.Services.AddScoped<ISvnrPruefungService, SvnrPruefungService>();

var app = builder.Build();

// Beim Start: Migrationen anwenden (legt die Datenbank/Tabelle an) und Testdaten einspielen
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (app.Configuration.GetValue<bool>("Testdaten:Einspielen"))
    {
        DbSeeder.Seed(
            db,
            scope.ServiceProvider.GetRequiredService<ISvnrValidator>(),
            scope.ServiceProvider.GetRequiredService<IQrCodeService>());
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
