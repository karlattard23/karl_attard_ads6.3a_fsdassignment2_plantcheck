using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantCheck.Data;
using PlantCheck.Models;

namespace PlantCheck.Controllers;
public class AccountController(PlantDb db, IPasswordHasher<Member> hasher) : Controller
{
    [HttpGet("/signin")]
    public IActionResult Login() => User.Identity!.IsAuthenticated ? Redirect("/") : View();

    [HttpPost("/signin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string? username, string? password)
    {
        var user = await db.Members.SingleOrDefaultAsync(m => m.Name.ToLower() == (username ?? "").Trim().ToLower());
        if (user == null || hasher.VerifyHashedPassword(user, user.Hash, password ?? "") == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Check your username and password.");
            return View();
        }
        user.Session = Guid.NewGuid().ToString("N");
        await db.SaveChangesAsync();
        var identity = new ClaimsIdentity(new[] {
            new Claim(ClaimTypes.Name, user.Name), new Claim("session", user.Session)
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return Redirect("/");
    }

    [Authorize, HttpPost("/signout"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await db.Members.Where(x => x.Session == User.FindFirst("session")!.Value)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Session, (string?)null));
        await HttpContext.SignOutAsync();
        return Redirect("/signin");
    }
}
