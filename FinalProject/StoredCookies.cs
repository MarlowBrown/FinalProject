using System.Text.Json;
using FinalProject.Models;

namespace FinalProject;

public class StoredCookies
{

    // We don't need cookeis for login as the IdentityManager/SigninManger handles it
    // I guess we keep cookies for other stuff.
    
    private IRequestCookieCollection _requestCookies { get; set; }
    private IResponseCookies _responseCookies { get; set; }

    public StoredCookies(IRequestCookieCollection requestCookies)
    {
        _requestCookies = requestCookies;
    }

    public StoredCookies(IResponseCookies responseCookies)
    {
        _responseCookies = responseCookies;
    }
    
}