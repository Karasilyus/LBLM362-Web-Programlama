using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EventregSystem.Models;
using EventregSystem.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventregSystem.Controllers;

public class EventController : Controller
{
    private readonly AppDbContext _context;

    public EventController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var events = _context.Events.ToList();
        return View(events);
    }

    public IActionResult Create()
    {
        //ViewBag.Events = new SelectList(_context.Events.ToList(), "Id", "EventName");
        // ViewBag.Bag.Participants = new SelectList(_context.Participants.ToList(), "Id", "FullName");
        return View();
    }

    [HttpPost]
    public IActionResult Create(Event newEvent)
    {
        if (ModelState.IsValid)
        {
            _context.Events.Add(newEvent);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(newEvent);
    }
    public IActionResult Details(int id)
    {
        var eventDetails = _context.Events
            .Include(e => e.Registrations)
            .ThenInclude(r => r.Participant)
            .FirstOrDefault(e => e.Id == id);

        if (eventDetails == null)
        {
            return NotFound();
        }

        return View(eventDetails);
    }

    public IActionResult Edit(int id)
    {
        var eventToEdit = _context.Events.Find(id);
        if (eventToEdit == null)
        {
            return NotFound();
        }
        return View(eventToEdit);
    }

    [HttpPost]
    public IActionResult Edit(Event updatedEvent)
    {
        if (ModelState.IsValid)
        {
            _context.Events.Update(updatedEvent);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
        return View(updatedEvent);
    }

    public IActionResult Delete(int id)
    {
        var eventToDelete = _context.Events.Find(id);
        if (eventToDelete == null)
        {
            return NotFound();
        }
        return View(eventToDelete);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var eventToDelete = _context.Events.Find(id);
        if (eventToDelete == null)
        {
            return NotFound();
        }
        _context.Events.Remove(eventToDelete);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

}