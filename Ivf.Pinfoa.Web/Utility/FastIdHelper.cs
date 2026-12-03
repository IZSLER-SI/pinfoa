namespace Ivf.Pinfoa.Web.Utility;

public class FastIdHelper
{
    private static string MMG_APPLICATION_ID = "mmgApplicationId";
    private static string FAST_ID_API_KEY = "apikey";
    private static string URL_FAST_ID = "urlFastId";
    private static string SUB_PATH_FAST_ID = "subPathFastId";
    private static string ATTR_SET = "attrSet";
    private static string SERVICE_NAME = "serviceName";
    public static string MEDIA_TYPE_JSON = "application/json";
    public static string METHOD_TOKEN = "/Auth/Token";
    public static string METHOD_GET_PROFILE = "/Auth/getProfile";
    public static string REDIRECT_PAGE = "/Profile";
    public static string SPID_TOKEN_PARAM = "SpidToken";
    public static string SPID_CODE = "S";
    public static string SPID_TYPE = "spid";
    public static string ROLE_CONSULATORI = "C";
    public static string CIE_TYPE = "cie";
    public static string RED_POST_LOGIN = "PostLogin";
    public static string RED_POST_LOGIN_ERROR = "PostLoginError";
    public static string ENDPOINT_TOKEN_CONS = "FASTIDTOKC";
    public static string ENDPOINT_TOKEN_ENTI = "FASTIDTOKE";
    public static string ENDPOINT_PROFILE= "FASTIDPROF";
    public static string ENDPOINT_REDIRECT= "FASTIDREDI";
    public static string HTTP_KO = "500";
    public static int CF_LENGHT = 16;
    public static int CF_LENGHT_TINIT = 22;
    public static int COD_TIPO_LOGIN_FAST_ID = 2;
    
    public static String getUrlFastId()
    {
        return Environment.GetEnvironmentVariable(URL_FAST_ID);
        //return "https://test3-api.spidstart.it";
    }
}
