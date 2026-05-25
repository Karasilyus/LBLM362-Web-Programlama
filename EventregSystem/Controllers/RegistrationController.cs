using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EventregSystem.Models;
using EventregSystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EventregSystem.Controllers;

public class RegistrationController : Controller
{
    private readonly AppDbContext _context;

    public RegistrationController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var registrations = _context.Registrations
            .Include(r => r.Event)
            .Include(r => r.Participant)
            .ToList();
        return View(registrations);
    }

    public IActionResult Create()
    {
        ViewBag.Events = new SelectList(_context.Events.ToList(), "Id", "EventName");
        ViewBag.Participants = new SelectList(_context.Participants.ToList(), "Id", "FullName");
        return View();
    }

    [HttpPost]
    public IActionResult Create(Registration newRegistration)
    {
        if (ModelState.IsValid)
        {
            newRegistration.RegistrationDate = DateTime.Now;
            _context.Registrations.Add(newRegistration);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        ViewBag.Events = new SelectList(_context.Events.ToList(), "Id", "EventName", newRegistration.EventId);
        ViewBag.Participants = new SelectList(_context.Participants.ToList(), "Id", "FullName", newRegistration.ParticipantId);
        return View(newRegistration);
    }

    public IActionResult Delete(int id)
{
    var registrationToDelete = _context.Registrations
        .Include(r => r.Event)
        .Include(r => r.Participant)
        .FirstOrDefault(r => r.Id == id);

    if (registrationToDelete == null)
        return NotFound();

    return View(registrationToDelete);
}
    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        var registrationToDelete = _context.Registrations.Find(id);
        if (registrationToDelete != null)
        {
            _context.Registrations.Remove(registrationToDelete);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}