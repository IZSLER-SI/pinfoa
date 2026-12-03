using System.Diagnostics;
using System.Reflection;

namespace Ivf.Pinfoa.Web
{

    public class LogHelper
    {
        public static string LOG_PATH = "Log";
        public static string LOG_FORMAT_FILE = "log-pinfoa_.txt";

        /// <summary>
        /// Pseudonimo per i log al posto di dati personali (codice fiscale, email):
        /// stesso valore → stesso pseudonimo, così si possono correlare le righe senza scrivere il dato.
        /// </summary>
        public static string Maschera(string? valore)
        {
            if (string.IsNullOrWhiteSpace(valore)) return "(vuoto)";
            var hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(valore.Trim().ToUpperInvariant()));
            return "#" + Convert.ToHexString(hash, 0, 4);
        }

        public static void Info(string message)
        {
            Serilog.Log.Information(message);
        }

        public static void Info(params string[] msgparts)
        {
            Serilog.Log.Information(String.Join(";", msgparts));
        }

        public static void Warning(params string[] msgparts)
        {
            Serilog.Log.Warning(String.Join(";", msgparts));
        }

        public static void Error(params string[] msgparts)
        {
            Serilog.Log.Error(String.Join(";", msgparts));
        }

        public static string GetCurrentMethod()
        {
            return MethodBase.GetCurrentMethod()?.Name ?? "";
        }

        public static string GetCurrentModule()
        {
            return MethodBase.GetCurrentMethod()?.DeclaringType?.Name ?? "";
        }
    }
}
