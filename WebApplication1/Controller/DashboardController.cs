using WebApplication1.Context;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controller;


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        int userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var notes = _db.UserNotes
            .Where(n => n.AppUserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToList();

        return View(notes);
    }

    

    [HttpGet]
    public IActionResult CreateNote()
    {
        return View();
    }


    [HttpPost]
    public IActionResult CreateNote(CreateNoteViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        int userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var note = new UserNote
        {
            AppUserId = userId,
            Title = model.Title,
            Content = model.Content,
            CreatedAt = DateTime.UtcNow
        };

        _db.UserNotes.Add(note);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}