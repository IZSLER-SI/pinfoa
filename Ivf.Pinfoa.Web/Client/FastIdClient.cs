using System.Net.Http.Headers;
using System.Text;
using Ivf.Pinfoa.Web.Models.Client.FastId;
using Ivf.Pinfoa.Web.Utility;
using Ivf.Pinfoa.Data.Model;
using Newtonsoft.Json;

namespace Ivf.Pinfoa.Web.Client;

public class FastIdClient
{
    private readonly ILogger<FastIdClient> _logger;

    public FastIdClient(ILogger<FastIdClient> logger)
    {
        _logger = logger;
    }
    
    public TokenRequest PrepareTokenCall(DzEndpoint endpoint, string type)
    {
        TokenRequest tr = new TokenRequest();
        tr.applicationId = endpoint.Username;
        tr.autoRedirectOnError = true;
        string[] variabiliNote = endpoint.Note.Split(';');
        tr.returnURLError = variabiliNote[2];
        tr.returnURL = variabiliNote[1];
        tr.type = type.ToUpper().Equals(FastIdHelper.SPID_CODE) ? FastIdHelper.SPID_TYPE : FastIdHelper.CIE_TYPE; 
        tr.attrSet = variabiliNote[0];
        tr.serviceName = endpoint.Password;
        return tr;
    }
    
    public async Task<TokenResponse> CallToken(string urlToken, string apiKey, TokenRequest request)
    {
        TokenResponse tokenResponse = new TokenResponse();
        tokenResponse.errors = new List<string>();
        try
        {
            HttpClient httpClient = new HttpClient();
            string payload = JsonConvert.SerializeObject(request);
            StringContent content = new StringContent(payload, Encoding.UTF8, FastIdHelper.MEDIA_TYPE_JSON);
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(FastIdHelper.MEDIA_TYPE_JSON));
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            HttpResponseMessage httpResponse = await httpClient.PostAsync(urlToken, content);
            if(httpResponse!=null && httpResponse.IsSuccessStatusCode)
            {
                string responseContent = await httpResponse.Content.ReadAsStringAsync();
                tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(responseContent);
            }
            else
            {
                string responseContent = await httpResponse.Content.ReadAsStringAsync();
                tokenResponse.success = false;   
                tokenResponse.errors.Add("Errore nella chiamata al servizio Token : " + responseContent);
                _logger.LogError("Errore nella chiamata al servizio Token : " + responseContent);
            }
        }
        catch (Exception ex)
        {
            tokenResponse.success = false;   
            tokenResponse.errors.Add("Errore nella chiamata al servizio Token");
            _logger.LogError("Eccezione nella chiamata al servizio Token:"+ex.Message);
            return tokenResponse;
        }
        if (tokenResponse == null)
        {
            tokenResponse.success = false;   
            tokenResponse.errors.Add("Risposta nulla");
            _logger.LogError("Risposta nulla al servizio Token");
            return tokenResponse;
        }
        return tokenResponse;
    }
    
    public ProfileRequest PrepareProfileCall(string token)
    {
        ProfileRequest pr = new ProfileRequest();
        pr.token = token;
        return pr;
    }
    
    public async Task<ProfileResponse> CallProfile(string urlProfile, string apiKey, ProfileRequest request)
    {
        ProfileResponse profileResponse = new ProfileResponse();
        string responseContent = string.Empty;
        string ss = "0";
        try
        {
            HttpClient httpClient = new HttpClient();
            HttpContent httpContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, FastIdHelper.MEDIA_TYPE_JSON);
            httpContent.Headers.ContentType.MediaType = FastIdHelper.MEDIA_TYPE_JSON;
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            HttpResponseMessage httpResponse = await httpClient.PostAsync(urlProfile, httpContent);
            responseContent = await httpResponse.Content.ReadAsStringAsync();
            profileResponse = JsonConvert.DeserializeObject<ProfileResponse>(responseContent);
        }
        catch (Exception ex)
        {
            profileResponse = new ProfileResponse();
            profileResponse.success = false;
            profileResponse.errors = new List<string>();
            profileResponse.errors.Add("Errore nella chiamata al servizio Profile - e:" + ex.Message);
            profileResponse.errors.Add("responseContent:" + responseContent);
            _logger.LogError("Eccezione nella chiamata al servizio Profile:"+ex.Message);
            return profileResponse;
        }
        if (profileResponse == null)
        {
            profileResponse = new ProfileResponse();
            profileResponse.success = false;
            profileResponse.errors = new List<string>();
            profileResponse.errors.Add("Risposta nulla");
            _logger.LogError("Risposta nulla al servizio Profile");
        }
        return profileResponse;
    }
}
