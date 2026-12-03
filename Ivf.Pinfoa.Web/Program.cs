using BlazorDownloadFile;
using Ivf.Pinfoa.Web.Areas.Identity;
using Ivf.Pinfoa.Data.Model;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Radzen;
using Serilog.Events;
using Serilog;
using Blazored.LocalStorage;
using Ivf.Pinfoa.Web.Client;
using Ivf.Pinfoa.Web.Controllers;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Services;
using Ivf.Pinfoa.Web.Services.Interfaces;
using Ivf.Pinfoa.Web.ViewModels;
using Ivf.Pinfoa.Web.Utility;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.RateLimiting;

namespace Ivf.Pinfoa.Web;

public class Program
{
    public static void Main(string[] args)
    {
        var pathLog = Environment.GetEnvironmentVariable("LOG_PATH") ?? string.Empty;
        //var connectionString = builder.Configuration.GetConnectionString("PinfoaDbContextConnection") ?? throw new InvalidOperationException("Connection string 'PinfoaDbContextConnection' not found.");
        Serilog.Log.Logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(Path.Combine(pathLog, LogHelper.LOG_FORMAT_FILE), rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: LogEventLevel.Information, retainedFileCountLimit: 3)
            .CreateLogger();

        LogHelper.Info("Main", "Program Starting...");
        var builder = WebApplication.CreateBuilder(args);
        // builder.Configuration legge appsettings.json, appsettings.{Ambiente}.json, user secrets (Development),
        // variabili d'ambiente (es. ConnectionStrings__DefaultConnection, Jwt__Key) e riga di comando.
        var config = builder.Configuration;

        // Chiave di firma JWT delle API esterne (Jwt:Key o variabile ambiente Jwt__Key): obbligatoria
        JwtSettings.Configure(config);

        // Add services to the container.
        var connectionString = config.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' non configurata (variabile d'ambiente ConnectionStrings__DefaultConnection).");
        }
        builder.Services.AddDbContext<PinfoaDbContext>(options =>
            options.UseSqlServer(connectionString, b => b.MigrationsAssembly("Ivf.Pinfoa.Data")));

        builder.Services.AddDatabaseDeveloperPageExceptionFilter();
        builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                // blocco temporaneo dopo tentativi di login con password falliti
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<PinfoaDbContext>().AddDefaultTokenProviders().AddDefaultUI();

        // Marcatore di "login appena avvenuto": scritto qui perché tutti i flussi
        // di autenticazione (Identity, SPID, enti, consultatori) passano dal
        // cookie handler. Il client lo legge e lo cancella per mostrare il popup
        // degli avvisi una volta sola per login.
        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.Events.OnSignedIn = ctx =>
            {
                ctx.Response.Cookies.Append(GeneralUtils.COOKIE_AVVISO_PENDING, "1", new CookieOptions
                {
                    HttpOnly = false, // deve essere leggibile da JavaScript
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                    Secure = ctx.Request.IsHttps,
                    Path = "/"
                });
                return Task.CompletedTask;
            };
        });

        builder.Services.AddRazorPages();
        builder.Services.AddServerSideBlazor().AddCircuitOptions(o =>
        {
            // dettagli degli errori al browser solo in sviluppo
            o.DetailedErrors = builder.Environment.IsDevelopment();
        });
        builder.Services.AddHealthChecks();

        // Chiavi di Data Protection (cookie di login, antiforgery) su cartella persistente:
        // senza, a ogni riavvio del container gli utenti vengono disconnessi.
        var cartellaChiavi = config["DataProtection:KeysPath"];
        if (!string.IsNullOrWhiteSpace(cartellaChiavi))
        {
            builder.Services.AddDataProtection()
                .SetApplicationName("Pinfoa")
                .PersistKeysToFileSystem(new DirectoryInfo(cartellaChiavi));
        }

        // Limite di frequenza sui login con password (pagina Identity e /Api/Login), per indirizzo IP.
        // Dietro un reverse proxy serve ASPNETCORE_FORWARDEDHEADERS_ENABLED=true, altrimenti l'IP è quello del proxy.
        // Uffici dietro un unico IP condividono il limite: configurabile con RateLimit:LoginPerMinuto.
        var loginPerMinuto = config.GetValue<int?>("RateLimit:LoginPerMinuto") ?? 20;
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(GeneralUtils.RATE_LIMIT_LOGIN, httpContext =>
                !HttpMethods.IsPost(httpContext.Request.Method)
                    ? RateLimitPartition.GetNoLimiter("get")
                    : RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "sconosciuto",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = loginPerMinuto,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));
        });
       
        builder.Services.AddScoped<AuthenticationStateProvider, RevalidatingIdentityAuthenticationStateProvider<IdentityUser>>();
        builder.Services.AddScoped<LoggerFactory>();
        // Radzen
        builder.Services.AddScoped<DialogService, DialogService>();
        builder.Services.AddScoped<ContextMenuService>();
        builder.Services.AddScoped<NotificationService>();
        builder.Services.AddScoped<TooltipService>();
        builder.Services.AddScoped<SiteConfig>();
        builder.Services.AddTransient<BaseViewModel>();
        builder.Services.AddScoped<SearchProgrammiFormativiViewModel>();
        builder.Services.AddScoped<SearchEntiValidatoriViewModel>();
        builder.Services.AddScoped<SearchUsersViewModel>();
        builder.Services.AddScoped<SearchEntiFormatoriViewModel>();
        builder.Services.AddScoped<SearchEventiViewModel>();
        builder.Services.AddScoped<ValidaProgrammiFormativiViewModel>();
        builder.Services.AddScoped<ValidaEventiViewModel>();
        builder.Services.AddScoped<EdizioneViewModel>();
        builder.Services.AddScoped<ProgrammaFormativoViewModel>();
        builder.Services.AddScoped<RegistrationProgrammaFormativoViewModel>();
        builder.Services.AddScoped<ViewEnteValidatoreViewModel>();
        builder.Services.AddScoped<SoggettiFormatiViewModel>();
        builder.Services.AddScoped<ExportController>();
        builder.Services.AddScoped<PasswordHasher<ApplicationUser>>();
        builder.Services.AddScoped<SearchSoggettiFormatiViewModel>();
        builder.Services.AddScoped<ViewSoggettoFormatoViewModel>();
        builder.Services.AddScoped<UserViewModel>();
        builder.Services.AddScoped<SearchPortFolioFormativoViewModel>();
        builder.Services.AddScoped<SendEmailViewModel>();
        builder.Services.AddScoped<IDestinatariService, DestinatariService>();
        builder.Services.AddScoped<IDictionaryService, DictionaryService>();
        builder.Services.AddScoped<FastIdClient>();
        builder.Services.AddScoped<UserUtility>();
        builder.Services.AddSweetAlertService();
        builder.Services.AddBlazoredLocalStorage();
        builder.Services.AddBlazorDownloadFile();
        builder.Host.UseSerilog();
        // Dimensione massima dei messaggi dal browser al circuito Blazor (default ASP.NET: 32 KB).
        // Serve un valore più alto per le ricerche salvate nel localStorage e rilette dal server
        // (SearchSoggettiFormati); i file passano dagli endpoint di upload, non dal circuito.
        var maxMessaggioSignalR = config.GetValue<long?>("SignalR:MaximumReceiveMessageSize") ?? 10L * 1024 * 1024;
        builder.Services.AddSignalR(e => { e.MaximumReceiveMessageSize = maxMessaggioSignalR; });
        var app = builder.Build();
        // Inizializzazione Db e Migrazioni
        using (var scope = app.Services.CreateScope())
        {
            scope.ServiceProvider.GetRequiredService<PinfoaDbContext>().Database.Migrate();
        }
        // Dati iniziali (ruoli, dizionari, comuni, primo amministratore): solo se Seed:Enabled = true
        DatabaseSeeder.SeedAsync(app.Services, config).GetAwaiter().GetResult();
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseMigrationsEndPoint();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }
        app.UseHttpsRedirection();
        // Header di sicurezza: niente incorporamento in iframe di altri siti (clickjacking),
        // niente MIME sniffing, referrer ridotto. La CSP è limitata alle direttive che non
        // interferiscono con gli script inline di Blazor/Radzen.
        app.Use(async (context, next) =>
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "SAMEORIGIN";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            headers["Content-Security-Policy"] = "frame-ancestors 'self'; object-src 'none'; base-uri 'self'";
            await next();
        });
        app.UseStaticFiles();
        app.UseRouting();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapHealthChecks("/health");
        app.MapBlazorHub(option =>
        {
            option.CloseOnAuthenticationExpiration = true; //This option is used to enable authentication expiration tracking which will close connections when a token expires  
        });
        app.MapFallbackToPage("/_Host");
        LogHelper.Warning("Main", "PINFOA Web APP Program starting...");
        app.Run();
    }
}
