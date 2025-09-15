using System;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using Bookstore.Domain.Customers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Bookstore.Web.Helpers
{
    public class LocalAuthenticationMiddleware
    {
        private const string UserId = "FB6135C7-1464-4A72-B74E-4B63D343DD09";

        private readonly RequestDelegate _next;
        private readonly ICustomerService _customerService;

        public LocalAuthenticationMiddleware(RequestDelegate next, ICustomerService customerService)
        {
            _next = next;
            _customerService = customerService;
        }

        public async Task InvokeAsync(Microsoft.AspNetCore.Http.HttpContext httpContext)
        {
            if (httpContext.Request.Path.Value.StartsWith("/Authentication/Login"))
            {
                CreateClaimsPrincipal(httpContext);

                await SaveCustomerDetailsAsync();

                var cookieOptions = new Microsoft.AspNetCore.Http.CookieOptions
                {
                    Expires = DateTime.Now.AddDays(1),
                    Path = "/"
                };
                httpContext.Response.Cookies.Append("LocalAuthentication", "true", cookieOptions);

                httpContext.Response.Redirect("/");
                return;
            }
            else if (httpContext.Request.Cookies.ContainsKey("LocalAuthentication"))
            {
                CreateClaimsPrincipal(httpContext);

                await SaveCustomerDetailsAsync();

                await _next(httpContext);
            }
            else
            {
                await _next(httpContext);
            }
        }

        private void CreateClaimsPrincipal(Microsoft.AspNetCore.Http.HttpContext httpContext)
        {
            var identity = new ClaimsIdentity("Application");

            identity.AddClaim(new Claim(ClaimTypes.Name, "bookstoreuser"));
            identity.AddClaim(new Claim("nameidentifier", UserId));
            identity.AddClaim(new Claim("given_name", "Bookstore"));
            identity.AddClaim(new Claim("family_name", "User"));
            identity.AddClaim(new Claim(ClaimTypes.Role, "Administrators"));

            httpContext.User = new ClaimsPrincipal(identity);
        }

        private async Task SaveCustomerDetailsAsync()
        {
            var identity = (ClaimsIdentity)System.Web.HttpContext.Current.User.Identity;

            var dto = new CreateOrUpdateCustomerDto(
                identity.FindFirst("nameidentifier").Value,
                identity.Name,
                identity.FindFirst("given_name").Value,
                identity.FindFirst("family_name").Value);

            await _customerService.CreateOrUpdateCustomerAsync(dto);
        }
    }
}
