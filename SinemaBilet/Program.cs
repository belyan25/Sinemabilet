using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SinemaBilet.Data;
using SinemaBilet.ModelBinders;

// Tarih, para ve sayı biçimleri tüm sayfalarda Türkçe gösterilsin
var turkce = new CultureInfo("tr-TR");
CultureInfo.DefaultThreadCurrentCulture = turkce;
CultureInfo.DefaultThreadCurrentUICulture = turkce;

var kurulum = args.Contains("--veritabani-kur", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(a => a != "--veritabani-kur").ToArray());

if (kurulum)
{
    VeritabaniBaslatici.Kur(builder.Configuration.GetConnectionString("SinemaKurulum")
        ?? throw new InvalidOperationException("ConnectionStrings:SinemaKurulum ayarını girin."), builder.Environment);
    return;
}

builder.Services.AddControllersWithViews(secenekler =>
{
    // Formda ondalık sayı hem "8,5" hem "8.5" yazılabilsin (Film Yönetimi → IMDb puanı)
    secenekler.ModelBinderProviders.Insert(0, new OndalikSayiBinderProvider());

    // Sayı alanına harf yazmak gibi hatalarda çıkan hazır mesajlar Türkçe olsun
    var mesajlar = secenekler.ModelBindingMessageProvider;
    mesajlar.SetValueMustBeANumberAccessor(alan => $"{alan} alanına bir sayı girin.");
    mesajlar.SetAttemptedValueIsInvalidAccessor((deger, alan) => $"\"{deger}\", {alan} için geçerli bir değer değil.");
    mesajlar.SetValueMustNotBeNullAccessor(_ => "Bu alan boş bırakılamaz.");
    mesajlar.SetValueIsInvalidAccessor(deger => $"\"{deger}\" geçerli bir değer değil.");
    mesajlar.SetUnknownValueIsInvalidAccessor(alan => $"{alan} için girilen değer geçerli değil.");
});

var baglanti = builder.Configuration.GetConnectionString("SinemaDb")
    ?? throw new InvalidOperationException("ConnectionStrings:SinemaDb ayarını girin. Kurulum için README.md dosyasına bakın.");
builder.Services.AddDbContext<SinemaDbContext>(secenekler => secenekler.UseNpgsql(baglanti));
builder.Services.AddDataProtection();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(ayar =>
{
    ayar.LoginPath = "/Yonetim/Giris";
    ayar.Cookie.Name = "sb_yonetim";
    ayar.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    ayar.ExpireTimeSpan = TimeSpan.FromHours(2);
    ayar.SlidingExpiration = false;
});
builder.Services.AddRateLimiter(ayar =>
{
    ayar.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    ayar.AddPolicy("kimlik", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "yerel",
        _ => new FixedWindowRateLimiterOptions { Window = TimeSpan.FromMinutes(1), PermitLimit = 10 }));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

var programGunu = DateOnly.MinValue;
var programKilidi = new SemaphoreSlim(1);
app.Use(async (context, next) =>
{
    if (context.GetEndpoint() is not null)
    {
        await programKilidi.WaitAsync(context.RequestAborted);
        try
        {
            var bugun = DateOnly.FromDateTime(SinemaVeri.Simdi);
            if (programGunu != bugun)
            {
                await context.RequestServices.GetRequiredService<SinemaDbContext>().Database
                    .ExecuteSqlRawAsync("CALL sinema.program_hazirla()", context.RequestAborted);
                programGunu = bugun;
            }
        }
        finally
        {
            programKilidi.Release();
        }
    }
    await next(context);
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
