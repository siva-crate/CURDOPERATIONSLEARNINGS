using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using System.Security.Principal;
using System.Text;

namespace CURDOPERATIONSLEARNINGS.Filters
{
    public class BasicAuthenticationAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

            if (authHeader != null && authHeader.StartsWith("Basic "))
            {
                var encodedCredentials = authHeader.Substring("Basic ".Length).Trim();
                var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials)).Split(':');
                if (credentials.Length == 2)
                {
                    var username = credentials[0];
                    var password = credentials[1];

                    if (IsAuthorizedUser(username, password))
                    {
                        var identity = new GenericIdentity(username);
                        context.HttpContext.User = new GenericPrincipal(identity, null);
                        return;
                    }
                }
            }

            context.Result = new ContentResult
            {
                StatusCode = (int)HttpStatusCode.Unauthorized,
                Content = "Unauthorized"
            };
            context.HttpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"StudentAPI\"";
        }

        private bool IsAuthorizedUser(string username, string password)
        {
            // For demo: simple hardcoded username/password
            return username == "admin" && password == "pass123";
        }
    }
}