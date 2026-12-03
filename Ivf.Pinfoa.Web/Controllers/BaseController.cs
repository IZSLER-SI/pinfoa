using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text;
using Ivf.Pinfoa.Web.Utility;

namespace Ivf.Pinfoa.Web.Controllers;

public class BaseController(ILogger<BaseController> logger) : Controller
{
    public ActionResult SendResponse<T>(T response, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        JsonResult jsonResult = new(response)
        {
            ContentType = "application/json",
            StatusCode = (int)statusCode
        };

        return jsonResult;
    }
    public virtual bool IsJwtValid(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            // Issuer, audience, firma e scadenza vengono tutti verificati (vedi JwtSettings)
            tokenHandler.ValidateToken(token, JwtSettings.ParametriValidazione, out _);
            return true;
        }
        catch (Exception e)
        {
            logger.LogWarning("Token JWT non valido: {Motivo}", e.Message);
            return false;
        }
    }
    
    protected ActionResult? ValidateAuthorizationHeader(out string token)
    {
        token = string.Empty;
        var authHeader = HttpContext.Request.Headers.Authorization.ToString();
        if (string.IsNullOrEmpty(authHeader))
        {
            logger.LogError("Header Authorization non presente");
            return Unauthorized();
        }
            

        var parts = authHeader.Split(' ');
        if (parts.Length != 2)
        {
            logger.LogError("Header Authorization non valido");
            return Unauthorized();
        }


        token = parts[1];
        if (!IsJwtValid(token))
        {
            logger.LogError("Token JWT non valido");
            return Unauthorized();
        }

        return null; // OK
    }
}