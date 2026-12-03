namespace Ivf.Pinfoa.Web.Models
{
    public class Constants
    {
        public static string Dz_LoginExpireInMutes=>"LOGEXP_MIN";

        public static string Dz_SmtpUseSsl => "SMTPSSL";

        public static string Dz_EmailData => "MAILREG";

        /// <summary>
        /// Chiave di appsettings che attiva la modalità di prova: se valorizzata, le email non
        /// vengono inviate ma salvate come file .eml nella cartella indicata. Vuota o assente = invio reale.
        /// </summary>
        public static string EmailPickupDirectory => "EmailPickupDirectory";
    }
}
