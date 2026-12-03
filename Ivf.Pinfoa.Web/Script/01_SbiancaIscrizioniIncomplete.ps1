echo "START BATCH 01_SbiancaIscrizioniIncomplete"
# La chiave dei batch (DZ_CLASSIFICATION APIKEYBATC) si legge dalla variabile d'ambiente PINFOA_BATCH_APIKEY:
# non va scritta in questo file.
if ([string]::IsNullOrEmpty($env:PINFOA_BATCH_APIKEY)) {
    echo "Variabile d'ambiente PINFOA_BATCH_APIKEY non impostata"
    exit 1
}
# Indirizzo base dell'applicazione, es. https://pinfoa.example.org (default: sviluppo locale)
$BaseUrl = if ($env:PINFOA_BASE_URL) { $env:PINFOA_BASE_URL.TrimEnd('/') } else { "http://localhost:5046" }
$Url = "$BaseUrl/batch/SbiancaIscrizioniIncomplete"
$headers = @{
    "ApiKey"=$env:PINFOA_BATCH_APIKEY
}
$Response = Invoke-RestMethod -Method 'GET' -Uri $url -Headers $headers
$RC = $Response.returnCode
$EsitoMsg = "Esito chiamata : " + $RC
echo $EsitoMsg
echo "END BATCH 01_SbiancaIscrizioniIncomplete"
