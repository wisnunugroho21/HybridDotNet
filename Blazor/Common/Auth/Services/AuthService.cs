using System.Security.Claims;
using General.Data;
using General.Data.Types;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Blazor.Common.Auth.Services;

public class AuthService(IHttpContextAccessor httpContextAccessor, AppDbContext db)
{
    public async Task<IEnumerable<string>> Login(string username, string password)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.Username == username);
        
        if (user == null)
            return ["username or password is incorrect"];

        var pwd = new PasswordHasher<User>();
        var passwordVerificationResult = pwd.VerifyHashedPassword(user, user.Password, password);

        if (passwordVerificationResult == PasswordVerificationResult.Failed)
            return ["username or password is incorrect"];

        var claims = new List<Claim>()
        {
            new Claim(ClaimTypes.Name, user.Username),
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext != null) 
            await httpContext.SignInAsync(principal);

        return [];
    }

    public async Task<IEnumerable<string>> Logout()
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext == null) 
            return [];
        
        if (httpContext.User.Identity is not { IsAuthenticated: true })
            return ["No user logged in"];
        
        await httpContext.SignOutAsync();
        return [];
    }
}