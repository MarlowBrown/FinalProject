using System.Text.Json;
using FinalProject.Models;

namespace FinalProject;

public class StoredCookies
{

    private const string loginCookieKey = "login";
    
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

    public void SetLoginCookie(User user)
    {
        CookieOptions options = new CookieOptions
        {
            Expires = DateTime.Now.AddMinutes(3)
        };
        string serializedString = JsonSerializer.Serialize(user);
        _responseCookies.Append(loginCookieKey, serializedString, options);
    }

    public User? GetLoginCookie()
    {
        // Check first if we have a login cookie
        if (!_requestCookies.ContainsKey(loginCookieKey))
        {
            return null;
        }
        
        try
        {
            return JsonSerializer.Deserialize<User>(_requestCookies[loginCookieKey]!);
        }
        catch (Exception e)
        {
            // Unable to deserialize
            return null;
        }
    }

    public void RemoveLoginFromCookies()
    {
        _responseCookies.Delete(loginCookieKey);
    }
    
    
}