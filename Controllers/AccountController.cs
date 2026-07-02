using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Okta.AspNetCore;

namespace OktaWebApp.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult SignIn()
        {
            // Challenge using the correct Okta scheme
            return Challenge(new AuthenticationProperties { RedirectUri = "/" }, OktaDefaults.MvcAuthenticationScheme);
        }

        public IActionResult SignOut()
        {
            return SignOut(
                new AuthenticationProperties { RedirectUri = "/" },
                CookieAuthenticationDefaults.AuthenticationScheme,
                OktaDefaults.MvcAuthenticationScheme
            );
        }
    }//Just for testing
} 