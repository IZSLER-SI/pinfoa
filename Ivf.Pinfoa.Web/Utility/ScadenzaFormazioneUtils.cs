using Ivf.Pinfoa.Data.Model;

namespace Ivf.Pinfoa.Web.Utility;

/// <summary>
/// Calcolo della data di scadenza della formazione in base alla tipologia di destinatari
/// del programma formativo (DZ_CLASSIFICATION, CODICE = 'RUODESTFOR': VLR1 = codice ruolo,
/// VLR0 = anni di validità; es. operatori 3 anni, altri destinatari 5 anni).
/// </summary>
public static class ScadenzaFormazioneUtils
{
    /// <summary>Anni di validità usati quando il destinatario non ha VLR0 configurato.</summary>
    public const int ANNI_VALIDITA_DEFAULT = 5;

    public static int AnniValidita(int? anniConfigurati)
        => anniConfigurati is > 0 ? anniConfigurati.Value : ANNI_VALIDITA_DEFAULT;

    public static int AnniValidita(PinfoaDbContext db, string? codiceRuoloDestinatario)
    {
        if (string.IsNullOrWhiteSpace(codiceRuoloDestinatario))
        {
            return ANNI_VALIDITA_DEFAULT;
        }

        var anniConfigurati = db.DzClassification
            .Where(dz => dz.Codice == DzType.RUODESTFOR.ToString()
                         && dz.Val1 == codiceRuoloDestinatario
                         && dz.Attivo)
            .Select(dz => dz.Val0)
            .FirstOrDefault();

        return AnniValidita(anniConfigurati);
    }

    public static DateOnly CalcolaDataScadenza(DateOnly dataSuperamentoCorso, int anniValidita)
        => dataSuperamentoCorso.AddYears(anniValidita);
}
