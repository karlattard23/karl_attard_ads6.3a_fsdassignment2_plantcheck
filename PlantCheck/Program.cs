using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PlantCheck.Data;
using PlantCheck.Models;
using PlantCheck.Repositories;
using PlantCheck.Services;

var builder = WebApplication.CreateBuilder(args);
var root = builder.Environment.ContentRootPath;
builder.Configuration.AddJsonFile(Path.GetFullPath(Path.Combine(root, "../cloudinary.local.json")), true, true)
    .AddEnvironmentVariables();
builder.Services.AddDbContext<PlantDb>(o => o.UseSqlite($"Data Source={Path.Combine(root, "plantcheck.db")}"));
builder.Services.AddScoped<IPasswordHasher<Member>, PasswordHasher<Member>>();
builder.Services.AddScoped<ICheckRepository, CheckRepository>();
builder.Services.AddScoped<IImageRepository, CloudinaryImageRepository>();
builder.Services.AddScoped<CodexService>();
builder.Services.AddControllersWithViews().ConfigureApiBehaviorOptions(options =>
{
    // MVC can reject a multipart section before the action runs.
    options.InvalidModelStateResponseFactory = _ => new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(
        new { error = "Invalid multipart upload. Send one JPEG or PNG up to 5 MB in the image field." });
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.Cookie.Name = "PlantCheck.Session";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.LoginPath = "/signin";
    o.ExpireTimeSpan = TimeSpan.FromHours(2);
    o.SlidingExpiration = false;
    o.Events.OnValidatePrincipal = async context =>
    {
        var db = context.HttpContext.RequestServices.GetRequiredService<PlantDb>();
        var id = context.Principal?.FindFirst("session")?.Value;
        var name = context.Principal?.Identity?.Name;
        if (id == null || !await db.Members.AnyAsync(x => x.Name == name && x.Session == id))
            context.RejectPrincipal();
    };
    o.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = 401;
            return context.Response.WriteAsJsonAsync(new { error = "Sign in with a valid session cookie." });
        }
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PlantDb>();
    db.Database.EnsureCreated();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Member>>();
    var path = Path.GetFullPath(Path.Combine(root, "../demo-accounts.local.json"));
    if (!File.Exists(path) && !db.Members.Any())
    {
        var passwords = new[] { "Alex", "Sam" }.ToDictionary(name => name,
            _ => Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(10)));
        var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write };
        if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
        using var output = new FileStream(path, options);
        System.Text.Json.JsonSerializer.Serialize(output, passwords, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }
    if (!db.Members.Any()) Console.WriteLine($"Local demo logins saved in {path}");
    var accounts = File.Exists(path)
        ? System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path))!
        : new Dictionary<string, string>();
    foreach (var (name, password) in accounts)
    {
        if (db.Members.Any(m => m.Name == name)) continue;
        var member = new Member { Name = name };
        member.Hash = hasher.HashPassword(member, password);
        db.Add(member);
    }
    db.SaveChanges();
}
app.UseExceptionHandler(a => a.Run(async c =>
{
    c.Response.StatusCode = 500;
    await c.Response.WriteAsJsonAsync(new { error = "Could not complete the request. Please try again." });
}));
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
