using DevExpress.ExpressApp.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace XAFAPIBasicAuth.WebApi.Security;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly SignInManager signInManager;

    public AuthenticationController(SignInManager signInManager)
    {
        this.signInManager = signInManager;
    }

    [HttpPost("Authenticate")]
    [SwaggerOperation("Checks if the user with the specified logon parameters exists in the database. If it does, authenticates this user.", "Refer to the following help topic for more information on authentication methods in the XAF Security System: <a href='https://docs.devexpress.com/eXpressAppFramework/119064/data-security-and-safety/security-system/authentication'>Authentication</a>.")]
    [AllowAnonymous]
    public IActionResult Authenticate(
        [FromBody]
        [SwaggerRequestBody(@"For example: <br /> { ""userName"": ""Admin"", ""password"": """" }")]
        AuthenticationStandardLogonParameters logonParameters)
    {
        if (logonParameters == null || string.IsNullOrEmpty(logonParameters.UserName))
        {
            return BadRequest("Invalid credentials");
        }

        try
        {
            var result = signInManager.AuthenticateByLogonParameters(logonParameters);
            if (result.Succeeded)
            {
                var userInfo = new
                {
                    UserName = logonParameters.UserName,
                    IsAuthenticated = true,
                    Message = "Authentication successful. Use Basic Authentication with username and password in subsequent requests.",
                    Claims = result.Principal.Claims.Select(c => new { c.Type, c.Value })
                };

                return Ok(userInfo);
            }
            else
            {
                return Unauthorized("Invalid username or password");
            }
        }
        catch (Exception ex)
        {
            return Unauthorized($"Authentication failed: {ex.Message}");
        }
    }

    [HttpGet("userinfo")]
    [Authorize]
    public IActionResult GetUserInfo()
    {
        var userInfo = new
        {
            UserName = User.Identity?.Name,
            IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
            AuthenticationType = User.Identity?.AuthenticationType,
            Claims = User.Claims.Select(c => new { c.Type, c.Value })
        };

        return Ok(userInfo);
    }
}
