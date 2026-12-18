using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using p2ExamenWeb.Data;
using p2ExamenWeb.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddDbContext<PrimeVideoContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PrimeVideoConnection")));
builder.Services.AddDbContext<ApplicationIdentityContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PrimeVideoIdentity")));
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        // Activar al incorporar el envío real de correo de confirmación.
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddRoles<IdentityRole>()
    .AddErrorDescriber<SpanishIdentityErrorDescriber>()
    .AddEntityFrameworkStores<ApplicationIdentityContext>();
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.Zero);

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

app.MapRazorPages();

// Las migraciones se aplican explícitamente con dotnet ef database update.
// No recrear automáticamente la base que ya fue importada en pgAdmin.
if (app.Configuration.GetValue<bool>("Identity:InitializeRoles"))
{
    using var scope = app.Services.CreateScope();
    await IdentitySeed.InitializeAsync(scope.ServiceProvider, app.Configuration);
}

app.Run();
