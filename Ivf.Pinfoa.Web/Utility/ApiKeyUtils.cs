using System.Security.Cryptography;
using System.Text;
using Ivf.Pinfoa.Data.Model;

namespace Ivf.Pinfoa.Web.Utility;

/// <summary>
/// Verifica della chiave dei servizi batch (DZ_CLASSIFICATION, codice APIKEYBATC, VLR3).
/// </summary>
public static class ApiKeyUtils
{
    public const string CODICE_APIKEY_BATCH = "APIKEYBATC";
    public const string MESSAGGIO_NON_AUTORIZZATO = "Non autorizzato";

    /// <summary>
    /// True solo se la chiave è configurata e coincide con quella ricevuta.
    /// Chiave non configurata o non inviata: sempre false (prima null == null era accettato).
    /// Il confronto è a tempo costante.
    /// </summary>
    public static bool IsChiaveBatchValida(PinfoaDbContext db, string? apiKey)
    {
        var chiaveAttesa = db.DzClassification
            .Where(dz => dz.Codice == CODICE_APIKEY_BATCH)
            .Select(dz => dz.Val3)
            .FirstOrDefault();
        return ChiaviUguali(apiKey, chiaveAttesa);
    }

    public static bool ChiaviUguali(string? ricevuta, string? attesa)
    {
        if (string.IsNullOrEmpty(ricevuta) || string.IsNullOrEmpty(attesa))
            return false;
        return CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(ricevuta)),
            SHA256.HashData(Encoding.UTF8.GetBytes(attesa)));
    }
}
