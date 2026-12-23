using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantCheck.Repositories;

namespace PlantCheck.Controllers;
[Authorize, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class PlantsController(ICheckRepository checks) : Controller
{
    [HttpGet("/")]
    public IActionResult Index() => View();

    [HttpGet("/history")]
    public async Task<IActionResult> History() => View(await checks.History(User.Identity!.Name!));

    [HttpGet("/results/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var result = await checks.Find(User.Identity!.Name!, id);
        return result == null ? NotFound() : View(result);
    }

    [HttpGet("/history/compare")]
    public async Task<IActionResult> Compare([FromQuery] int[] ids)
    {
        if (ids.Length != 2 || ids[0] == ids[1]) return BadRequest("Choose two different checks.");
        var owner = User.Identity!.Name!;
        var first = await checks.Find(owner, ids[0]);
        var second = await checks.Find(owner, ids[1]);
        if (first == null || second == null) return NotFound();
        return View(new[] { first, second }.OrderBy(x => x.CreatedUtc).ThenBy(x => x.Id).ToList());
    }
}
