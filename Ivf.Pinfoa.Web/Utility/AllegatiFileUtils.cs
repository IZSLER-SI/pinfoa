namespace Ivf.Pinfoa.Web.Utility;

/// <summary>
/// Controlli sui percorsi degli allegati: impediscono che un percorso o un nome file
/// ricevuto dal client esca dalla cartella <see cref="GeneralUtils.PATHFOLDERALLEGATI"/>.
/// </summary>
public static class AllegatiFileUtils
{
    private const int LunghezzaMassimaNomeFile = 200;

    /// <summary>Percorso assoluto della cartella allegati, con separatore finale.</summary>
    public static string CartellaAllegati(string contentRootPath)
    {
        var root = Path.GetFullPath(Path.Combine(contentRootPath, GeneralUtils.PATHFOLDERALLEGATI));
        return root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
    }

    /// <summary>
    /// Risolve un percorso relativo (es. <c>Allegati/{guid}/file.pdf</c>) in un percorso assoluto,
    /// solo se resta dentro la cartella allegati.
    /// </summary>
    /// <param name="contentRootPath">Cartella dell'applicazione.</param>
    /// <param name="percorsoRelativo">Percorso ricevuto dal client, con separatore '/' o '\'.</param>
    /// <param name="percorsoAssoluto">Percorso assoluto normalizzato, se valido.</param>
    /// <param name="percorsoNormalizzato">Percorso relativo con separatore '/', come salvato in ALLEGATI.ENDPOINT.</param>
    public static bool TryRisolviPercorso(string contentRootPath, string? percorsoRelativo,
        out string percorsoAssoluto, out string percorsoNormalizzato)
    {
        percorsoAssoluto = string.Empty;
        percorsoNormalizzato = string.Empty;

        if (string.IsNullOrWhiteSpace(percorsoRelativo) || percorsoRelativo.Contains('\0'))
            return false;

        var relativo = percorsoRelativo.Replace('\\', '/').TrimStart('/');
        if (Path.IsPathRooted(relativo))
            return false;

        var root = CartellaAllegati(contentRootPath);
        var assoluto = Path.GetFullPath(Path.Combine(contentRootPath, relativo));

        var confronto = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!assoluto.StartsWith(root, confronto))
            return false;

        percorsoAssoluto = assoluto;
        percorsoNormalizzato = Path.GetRelativePath(Path.GetFullPath(contentRootPath), assoluto).Replace('\\', '/');
        return true;
    }

    /// <summary>True se <paramref name="uuid"/> è un GUID: è usato come nome di cartella.</summary>
    public static bool IsUuidValido(string? uuid) => Guid.TryParse(uuid, out _);

    /// <summary>
    /// True se il nome file è un nome semplice, senza cartelle, caratteri non ammessi o nomi riservati.
    /// Il nome non viene modificato perché il client lo usa per comporre ALLEGATI.ENDPOINT.
    /// </summary>
    public static bool IsNomeFileValido(string? nomeFile)
    {
        if (string.IsNullOrWhiteSpace(nomeFile) || nomeFile.Length > LunghezzaMassimaNomeFile)
            return false;
        if (nomeFile != nomeFile.Trim() || nomeFile is "." or "..")
            return false;
        if (nomeFile.IndexOfAny(['/', '\\', ':', '\0']) >= 0 || nomeFile.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            return false;
        return Path.GetFileName(nomeFile) == nomeFile;
    }

    /// <summary>Estensione senza punto, in maiuscolo (formato di DZ_CLASSIFICATION FORMATO_OK).</summary>
    public static string Estensione(string nomeFile) => Path.GetExtension(nomeFile).TrimStart('.').ToUpperInvariant();
}
