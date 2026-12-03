using System.Text;
using System.Text.RegularExpressions;

namespace Ivf.Pinfoa.Web.Utility;

public static class CodiceFiscaleUtils
{
    #region Private Members
    private static readonly string Months = "ABCDEHLMPRST";
    private static readonly string Vocals = "AEIOU";
    private static readonly string Consonants = "BCDFGHJKLMNPQRSTVWXYZ";
    private static readonly string OmocodeChars = "LMNPQRSTUV";
    private static readonly int[] ControlCodeArray = new[] { 1, 0, 5, 7, 9, 13, 15, 17, 19, 21, 2, 4, 18, 20, 11, 3, 6, 8, 12, 14, 16, 10, 22, 25, 24, 23 };
    private static readonly Regex CheckRegex = new Regex(@"^[A-Z]{6}[\d]{2}[A-Z][\d]{2}[A-Z][\d]{3}[A-Z]$", RegexOptions.Compiled);
    #endregion Private Members

    #region Public Methods
    /// <summary>
    /// Costruisce un codice fiscale "formalmente corretto" sulla base dei parametri indicati.
    /// 
    /// - Il codice ISTAT, relativo al comune di nascita, può essere recuperato da questo elenco:
    ///   http://www.agenziaentrate.gov.it/wps/content/Nsilib/Nsi/Strumenti/Codici+attivita+e+tributo/Codici+territorio/Comuni+italia+esteri/
    ///   
    /// IMPORTANTE: Si ricorda che il Codice Fiscale generato potrebbe non corrispondere effettivamente a quello reale.
    /// </summary>
    /// <param name="nome">Nome</param>
    /// <param name="cognome">Cognome</param>
    /// <param name="dataDiNascita">Data di nascita</param>
    /// <param name="genere">Genere ('M' o 'F')</param>
    /// <param name="codiceIstat">Codice ISTAT (1 lettera e 3 numeri. Es.: H501 per Roma)</param>
    /// <returns>Un Codice Fiscale "formalmente corretto", calcolato sulla base dei parametri indicati.</returns>
    public static string CalcolaCodiceFiscale(string nome, string cognome, DateTime dataDiNascita, char genere, string codiceIstat)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentNullException(nameof(nome), "Il parametro 'nome' è obbligatorio.");
        if (string.IsNullOrWhiteSpace(cognome)) throw new ArgumentNullException(nameof(cognome), "Il parametro 'cognome' è obbligatorio.");
        if (genere != 'M' && genere != 'F' && genere != 'm' && genere != 'f') throw new ArgumentException("Il parametro 'genere' deve essere 'M' oppure 'F'.", nameof(genere));
        if (string.IsNullOrWhiteSpace(codiceIstat)) throw new ArgumentNullException(nameof(codiceIstat), "Il parametro 'codiceISTAT' è obbligatorio.");

        string cf = string.Format("{0}{1}{2}{3}",
                                     CalcolaCodiceCognome(cognome),
                                     CalcolaCodiceNome(nome), 
                                     CalcolaCodiceDataDiNascitaGenere(dataDiNascita, genere),
                                     codiceIstat
                                    );
        cf += CalcolaCarattereDiControllo(cf);
        return cf;
    }

    /// <summary>
    /// Effettua un "controllo formale" del Codice Fiscale indicato secondo i seguenti criteri:
    /// 
    /// - Controlla che non sia un valore nullo/vuoto.
    /// - Controlla che il codice sia coerente con le specifiche normative per i Codici Fiscali (inclusi possibili casi di omocodia).
    /// - Controlla che il carattere di controllo sia coerente rispetto al Codice Fiscale indicato.
    /// 
    /// IMPORTANTE: Si ricorda che, anche se il Codice Fiscale risulta "formalmente corretto", 
    /// non ci sono garanzie che si tratti di un Codice Fiscale relativo a una persona realmente esistente o esistita.
    /// </summary>
    /// <param name="cf">il codice fiscale da controllare</param>
    /// <returns>TRUE se il codice è formalmente corretto, FALSE in caso contrario</returns>
    public static bool ControlloFormaleOk(string cf)
    {
        if (string.IsNullOrEmpty(cf) || cf.Length < 16) return false;
        // Normalizza a maiuscolo e rimuove spazi
        cf = cf.Trim().ToUpperInvariant();
        // 1. Controllo caratteri ammessi (solo lettere e numeri)
        if (!cf.All(char.IsLetterOrDigit)) return false;
        // 2. Controllo validità mese
        if (cf.Length >= 9 && !Months.Contains(cf[8])) return false;
        // 3. Controllo giorno (dopo gestione omocodia)
        string cfNoOmocodia = cf;
        if (!CheckRegex.Match(cf).Success)
        {
            cfNoOmocodia = SostituisciLettereOmocodia(cf);
            if (!CheckRegex.Match(cfNoOmocodia).Success) return false; // invalid Fiscal Code
        }
        // giorno: posizioni 9-10 (indici 8-9)
        if (cfNoOmocodia.Length >= 11)
        {
            string giornoStr = cfNoOmocodia.Substring(9, 2);
            if (!int.TryParse(giornoStr, out int giorno)) return false;
            // 3. giorno valido: 1-31 (maschi), 41-71 (femmine)
            if (!((giorno >= 1 && giorno <= 31) || (giorno >= 41 && giorno <= 71))) return false;
        }
        // 5. Controllo lettere omocodia solo nelle posizioni consentite
        int[] posOmocodia = new[] { 6, 7, 9, 10, 12, 13, 14 };
        for (int i = 0; i < cf.Length; i++)
        {
            if (char.IsLetter(cf[i]) && char.IsUpper(cf[i]) && char.IsDigit(cfNoOmocodia[i]) && OmocodeChars.Contains(cf[i]))
            {
                if (!posOmocodia.Contains(i)) return false;
            }
        }
        // Controllo carattere di controllo
        return cf[15] == CalcolaCarattereDiControllo(cf.Substring(0, 15));
    }

    /// <summary>
    /// Effettua un "controllo formale" del Codice Fiscale indicato secondo i seguenti criteri:
    /// 
    /// - Controlla che non sia un valore nullo/vuoto.
    /// - Controlla che il codice sia coerente con le specifiche normative per i Codici Fiscali (inclusi possibili casi di omocodia).
    /// - Controlla che il carattere di controllo sia coerente rispetto al Codice Fiscale indicato.
    /// - Controlla la corrispondenza tra il codice fiscale e i dati anagrafici indicati.
    /// 
    /// IMPORTANTE: Si ricorda che, anche se il Codice Fiscale risulta "formalmente corretto", 
    /// non ci sono garanzie che si tratti di un Codice Fiscale relativo a una persona realmente esistente o esistita.
    /// </summary>
    /// <param name="cf">il codice fiscale da controllare</param>
    /// <param name="nome">Nome</param>
    /// <param name="cognome">Cognome</param>
    /// <param name="dataDiNascita">Data di nascita</param>
    /// <param name="genere">Genere ('M' o 'F')</param>
    /// <param name="codiceIstat">Codice ISTAT (1 lettera e 3 numeri. Es.: H501 per Roma)</param>
    /// <returns>TRUE se il codice è formalmente corretto, FALSE in caso contrario</returns>
    public static bool ControlloFormaleOk(string cf, string nome, string cognome, DateTime dataDiNascita, char genere, string codiceIstat)
    {
        if (string.IsNullOrEmpty(cf) || cf.Length < 16) return false;
        cf = Normalize(cf, false);
        string cfNoOmocodia;
        if (!CheckRegex.Match(cf).Success)
        {
            // Regex failed: it can be either an omocode or an invalid Fiscal Code
            cfNoOmocodia = SostituisciLettereOmocodia(cf);
            if (!CheckRegex.Match(cfNoOmocodia).Success) return false; // invalid Fiscal Code
        }
        else cfNoOmocodia = cf;

        if (string.IsNullOrEmpty(nome) || cfNoOmocodia.Substring(3, 3) != CalcolaCodiceNome(nome)) return false;
        if (string.IsNullOrEmpty(cognome) || cfNoOmocodia.Substring(0, 3) != CalcolaCodiceCognome(cognome)) return false;
        if (cfNoOmocodia.Substring(6, 5) != CalcolaCodiceDataDiNascitaGenere(dataDiNascita, genere)) return false;
        if (string.IsNullOrEmpty(codiceIstat) || cfNoOmocodia.Substring(11, 4) != Normalize(codiceIstat, false)) return false;

        if (cf[15] != CalcolaCarattereDiControllo(cf.Substring(0, 15))) return false;

        return true;
    }

    /// <summary>
    /// Effettua un "controllo formale" della Partita IVA italiana indicata secondo i seguenti criteri:
    /// 
    /// - Controlla che non sia un valore nullo/vuoto.
    /// - Controlla che sia composta esattamente da 11 cifre numeriche.
    /// - Controlla che le 3 cifre identificative dell'ufficio (posizioni 8-10) non siano "000".
    /// - Controlla la correttezza del check digit (ultima cifra) tramite l'algoritmo di Luhn.
    /// 
    /// IMPORTANTE: Un esito positivo attesta solo la correttezza formale del numero;
    /// non garantisce che la Partita IVA sia effettivamente attiva o assegnata a un soggetto reale.
    /// </summary>
    /// <param name="piva">La Partita IVA da controllare (11 cifre numeriche)</param>
    /// <returns>TRUE se la Partita IVA è formalmente corretta, FALSE in caso contrario</returns>
    public static bool ControlloFormalePIvaOk(string piva)
    {
        if (string.IsNullOrEmpty(piva)) return false;

        piva = piva.Trim();

        if (piva.Length != 11) return false;
        if (!piva.All(char.IsDigit)) return false;

        // Le 3 cifre identificative dell'ufficio (indici 7-9) non possono essere "000"
        if (piva.Substring(7, 3) == "000") return false;

        // Calcolo check digit con algoritmo di Luhn
        // Posizioni pari (0-indexed: 0,2,4,6,8)  → cifra as-is
        // Posizioni dispari (0-indexed: 1,3,5,7,9) → cifra × 2; se ≥ 10 sottrai 9
        int sum = 0;
        for (int i = 0; i < 10; i++)
        {
            int digit = piva[i] - '0';
            if (i % 2 == 0)
                sum += digit;
            else
            {
                int doubled = digit * 2;
                sum += doubled > 9 ? doubled - 9 : doubled;
            }
        }

        int expectedCheckDigit = (10 - (sum % 10)) % 10;
        return expectedCheckDigit == (piva[10] - '0');
    }
    #endregion Public Methods

    #region Private Methods
    /// <summary>
    /// Calcola le 3 lettere del cognome indicato, utilizzate per il calcolo del Codice Fiscale.
    /// </summary>
    /// <param name="s">Il cognome della persona</param>
    /// <returns>Le 3 lettere che saranno utilizzate per il calcolo del Codice Fiscale</returns>
    private static string CalcolaCodiceCognome(string s)
    {
        s = Normalize(s, true);
        var consonanti = s.Where(c => Consonants.Contains(c)).ToArray();
        var vocali = s.Where(c => Vocals.Contains(c)).ToArray();
        var sb = new StringBuilder();
        foreach (var c in consonanti) sb.Append(c);
        foreach (var v in vocali) if (sb.Length < 3) sb.Append(v);
        while (sb.Length < 3) sb.Append('X');
        return sb.ToString(0, 3);
    }

    /// <summary>
    /// Calcola le 3 lettere del nome indicato, utilizzate per il calcolo del Codice Fiscale.
    /// </summary>
    /// <param name="s">Il nome della persona</param>
    /// <returns>Le 3 lettere che saranno utilizzate per il calcolo del Codice Fiscale</returns>
    private static string CalcolaCodiceNome(string s)
    {
        s = Normalize(s, true);
        var consonanti = s.Where(c => Consonants.Contains(c)).ToArray();
        var vocali = s.Where(c => Vocals.Contains(c)).ToArray();
        var sb = new StringBuilder();
        if (consonanti.Length > 3)
        {
            sb.Append(consonanti[0]);
            sb.Append(consonanti[2]);
            sb.Append(consonanti[3]);
        }
        else
        {
            foreach (var c in consonanti) sb.Append(c);
        }
        foreach (var v in vocali) if (sb.Length < 3) sb.Append(v);
        while (sb.Length < 3) sb.Append('X');
        return sb.ToString(0, 3);
    }

    /// <summary>
    /// Calcola le 5 lettere relative a data di nascita e genere, utilizzate per il calcolo del Codice Fiscale.
    /// </summary>
    /// <param name="d">La data di nascita</param>
    /// <param name="g">Il genere ('M' o 'F')</param>
    /// <returns>Le 5 lettere che saranno utilizzate per il calcolo del Codice Fiscale.</returns>
    private static string CalcolaCodiceDataDiNascitaGenere(DateTime d, char g)
    {
        string code = d.Year.ToString().Substring(2);
        code += Months[d.Month - 1];
        if (g == 'M' || g == 'm') code += (d.Day <= 9) ? "0" + d.Day.ToString() : d.Day.ToString();
        else if (g == 'F' || g == 'f') code += (d.Day + 40).ToString();
        else throw new ArgumentException("Il parametro 'genere' deve essere 'M' oppure 'F'.", nameof(g));
        return code;
    }

    /// <summary>
    /// Calcola il carattere di controllo sulla base dei precedenti 15 caratteri del Codice Fiscale.
    /// </summary>
    /// <param name="f15">I primi 15 caratteri del Codice Fiscale (ovvero tutti tranne il Carattere di Controllo)</param>
    /// <returns>Il carattere di controllo da utilizzare per il calcolo del Codice Fiscale</returns>
    private static char CalcolaCarattereDiControllo(string f15)
    {
        int tot = 0;
        byte[] arrCode = Encoding.ASCII.GetBytes(f15.ToUpper());
        for (int i = 0; i < f15.Length; i++)
        {
            if ((i + 1) % 2 == 0) tot += (char.IsLetter(f15, i))
                ? arrCode[i] - (byte)'A'
                : arrCode[i] - (byte)'0';
            else tot += (char.IsLetter(f15, i))
                ? ControlCodeArray[(arrCode[i] - (byte)'A')]
                : ControlCodeArray[(arrCode[i] - (byte)'0')];
        }
        tot %= 26;
        char l = (char)(tot + 'A');
        return l;
    }

    /// <summary>
    /// Sostituisce le lettere utilizzate per modificare il Codice Fiscale in caso di omocodia (se presenti) con i relativi numeri.
    /// </summary>
    /// <param name="cf">Fiscal Code potentially containing omocode chars</param>
    /// <returns>Il Codice Fiscale epurato dalle eventuali modifiche dovute a casi di omocodia (da utilizzare per il calcolo di nome, cognome et. al.)</returns>
    private static string SostituisciLettereOmocodia(string cf)
    {
        char[] cfChars = cf.ToCharArray();
        int[] pos = new[] { 6, 7, 9, 10, 12, 13, 14 };
        foreach (int i in pos)
        {
            if (i < cfChars.Length && !char.IsNumber(cfChars[i]))
            {
                int idx = OmocodeChars.IndexOf(cfChars[i]);
                if (idx >= 0)
                    cfChars[i] = idx.ToString()[0];
            }
        }
        return new string(cfChars);
    }

    /// <summary>
    /// Effettua varie operazioni di normalizzazione su una stringa, rimuovendo spazi e/o caratteri non utilizzati.
    /// </summary>
    /// <param name="s">Stringa da normalizzare</param>
    /// <param name="normalizeDiacritics">TRUE per sostituire le lettere accentate con il loro equivalente non accentato</param>
    /// <returns>Stringa normalizzata</returns>
    private static string Normalize(string s, bool normalizeDiacritics)
    {
        if (string.IsNullOrEmpty(s)) return s;
        s = s.Trim().ToUpper();
        if (normalizeDiacritics)
        {
            string src = "ÀÈÉÌÒÙàèéìòù";
            string rep = "AEEIOUAEEIOU";
            for (int i = 0; i < src.Length; i++) s = s.Replace(src[i], rep[i]);
        }
        return s;
    }
    #endregion Private Methods
}
