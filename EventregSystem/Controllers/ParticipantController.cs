using EventregSystem.Models;
using EventregSystem.Data;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.EntityFrameworkCore;

namespace EventregSystem.Controllers;
public class ParticipantController : Controller
{
    private readonly AppDbContext _context;

    public ParticipantController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var participants = _context.Participants.ToList();
        return View(participants);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Participant newParticipant)
    {
        if (ModelState.IsValid)
        {
            _context.Participants.Add(newParticipant);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(newParticipant);
    }
}   