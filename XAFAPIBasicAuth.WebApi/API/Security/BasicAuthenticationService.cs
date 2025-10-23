using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Security.Authentication;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Text;

namespace XAFAPIBasicAuth.WebApi.Security;

public class BasicAuthenticationService : IStandardAuthenticationService
{
    private readonly SignInManager signInManager;

    public BasicAuthenticationService(SignInManager signInManager)
    {
        this.signInManager = signInManager;
    }

    public ClaimsPrincipal Authenticate(object logonParameters)
    {
        var result = signInManager.AuthenticateByLogonParameters(logonParameters);
        if (result.Succeeded)
        {
            return result.Principal;
        }
        
        return null;
    }
}