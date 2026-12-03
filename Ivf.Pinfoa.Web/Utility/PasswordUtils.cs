using System.Security.Cryptography;

namespace Ivf.Pinfoa.Web.Utility;

/// <summary>
/// Password per gli utenti creati dai flussi SPID/CIE, dall'API e dall'aggiunta delegati.
/// Questi utenti accedono senza password (SignInAsync dopo l'autenticazione esterna):
/// la password serve solo perché Identity la richiede, quindi è casuale e non viene comunicata.
/// </summary>
public static class PasswordUtils
{
    private const string Maiuscole = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Minuscole = "abcdefghijkmnopqrstuvwxyz";
    private const string Cifre = "23456789";
    private const string Simboli = "!@#$%^&*-_=+?";

    /// <summary>Password casuale crittograficamente sicura, conforme alle regole predefinite di Identity.</summary>
    public static string GeneraPasswordCasuale(int lunghezza = 32)
    {
        if (lunghezza < 8) throw new ArgumentOutOfRangeException(nameof(lunghezza));

        var tutti = Maiuscole + Minuscole + Cifre + Simboli;
        var caratteri = new char[lunghezza];
        // almeno un carattere per ogni classe richiesta da Identity
        caratteri[0] = Maiuscole[RandomNumberGenerator.GetInt32(Maiuscole.Length)];
        caratteri[1] = Minuscole[RandomNumberGenerator.GetInt32(Minuscole.Length)];
        caratteri[2] = Cifre[RandomNumberGenerator.GetInt32(Cifre.Length)];
        caratteri[3] = Simboli[RandomNumberGenerator.GetInt32(Simboli.Length)];
        for (var i = 4; i < lunghezza; i++)
        {
            caratteri[i] = tutti[RandomNumberGenerator.GetInt32(tutti.Length)];
        }
        RandomNumberGenerator.Shuffle(caratteri.AsSpan());
        return new string(caratteri);
    }
}
