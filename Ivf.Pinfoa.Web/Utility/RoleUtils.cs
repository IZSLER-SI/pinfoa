namespace Ivf.Pinfoa.Web.Utility;

public class RoleUtils
{
    public static string ROLE_ENTE_VALIDATORE = "ENTE_VALIDATORE";
    public static string ROLE_ENTE_FORMATORE = "ENTE_FORMATORE";
    public static string ROLE_OPERATORE_IZSLER = "OPERATORE_IZSLER";
    public static string ROLE_AMMINISTRATORE = "AMMINISTRATORE";
    public static string ROLE_REFERENTE = "REFERENTE";
    public static string ROLE_CONSULTATORE = "CONSULTATORE";

    public const int COD_RUOLO_AMMINISTRATORE = 1;
    public const int COD_RUOLO_OPERATORE_IZSLER = 2;
    public const int COD_RUOLO_ENTE_VALIDATORE = 3;
    public const int COD_RUOLO_REFERENTE = 4;
    public const int COD_RUOLO_ENTE_FORMATORE = 5;
    public const int COD_RUOLO_CONSULTATORE = 6;

    /// <summary>
    /// Traduce il nome del ruolo nel codice numerico usato in DZ_CLASSIFICATION.VLR0.
    /// Restituisce null per ruolo vuoto o sconosciuto.
    /// </summary>
    public static int? GetCodiceRuolo(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return null;
        }

        var r = role.ToUpper().Trim();

        if (r.Equals(ROLE_AMMINISTRATORE)) return COD_RUOLO_AMMINISTRATORE;
        if (r.Equals(ROLE_OPERATORE_IZSLER)) return COD_RUOLO_OPERATORE_IZSLER;
        if (r.Equals(ROLE_ENTE_VALIDATORE)) return COD_RUOLO_ENTE_VALIDATORE;
        if (r.Equals(ROLE_REFERENTE)) return COD_RUOLO_REFERENTE;
        if (r.Equals(ROLE_ENTE_FORMATORE)) return COD_RUOLO_ENTE_FORMATORE;
        if (r.Equals(ROLE_CONSULTATORE)) return COD_RUOLO_CONSULTATORE;

        return null;
    }

    public static bool isAmministratore(string role)
    {
        return !string.IsNullOrEmpty(role) && role.ToUpper().Trim().Equals(ROLE_AMMINISTRATORE);
    }
    
    public static bool isOperatoreIszler(string role)
    {
        return !string.IsNullOrEmpty(role) && role.ToUpper().Trim().Equals(ROLE_OPERATORE_IZSLER);
    }
    
    public static bool isReferente(string role)
    {
        return !string.IsNullOrEmpty(role) && role.ToUpper().Trim().Equals(ROLE_REFERENTE);
    }
    
    public static bool isEnteValidatore(string role)
    {
        return !string.IsNullOrEmpty(role) && role.ToUpper().Trim().Equals(ROLE_ENTE_VALIDATORE);
    }
    
    public static bool isEnteFormatore(string role)
    {
        return !string.IsNullOrEmpty(role) && role.ToUpper().Trim().Equals(ROLE_ENTE_FORMATORE);
    }
    
    public static bool isConsultatore(string role)
    {
        return !string.IsNullOrEmpty(role) && role.ToUpper().Trim().Equals(ROLE_CONSULTATORE);
    }
}
