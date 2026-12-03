using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Ivf.Pinfoa.Web.Utility;

/// <summary>
/// Impostazioni JWT delle API esterne (/Api/*).
/// La chiave di firma si legge da configurazione (<c>Jwt:Key</c>, oppure variabile ambiente <c>Jwt__Key</c>)
/// ed è obbligatoria: senza chiave l'applicazione non parte.
/// </summary>
public static class JwtSettings
{
    public const string Issuer = "Pinfoa";
    public const string Audience = "Pinfoa";

    // HS256 richiede almeno 256 bit di chiave
    private const int LunghezzaMinimaChiave = 32;

    private static string? _chiave;

    /// <summary>Da chiamare all'avvio con la configurazione dell'applicazione.</summary>
    public static void Configure(IConfiguration configuration)
    {
        var chiave = configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(chiave))
        {
            throw new InvalidOperationException("Jwt:Key non configurata (variabile d'ambiente Jwt__Key).");
        }
        if (chiave.Length < LunghezzaMinimaChiave)
        {
            throw new InvalidOperationException($"Jwt:Key deve avere almeno {LunghezzaMinimaChiave} caratteri.");
        }
        _chiave = chiave;
    }

    private static string Chiave => _chiave ?? throw new InvalidOperationException("JwtSettings.Configure non chiamato.");

    /// <summary>Chiave di firma (UTF8).</summary>
    public static SymmetricSecurityKey ChiaveFirma => new(Encoding.UTF8.GetBytes(Chiave));

    public static TokenValidationParameters ParametriValidazione => new()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = ChiaveFirma,
        ValidateIssuer = true,
        ValidIssuer = Issuer,
        ValidateAudience = true,
        ValidAudience = Audience,
        ValidateLifetime = true,
        // nessuna tolleranza: il token scade esattamente alla scadenza indicata
        ClockSkew = TimeSpan.Zero
    };
}
