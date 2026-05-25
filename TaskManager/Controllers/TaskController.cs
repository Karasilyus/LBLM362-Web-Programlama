using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Models;
using TaskManager.Data;


namespace TaskManager.Controllers;

public class TaskController : Controller
{
    private readonly AppDbContext _context;

    public TaskController(AppDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var tasks = _context.Tasks.ToList();
        return View(tasks);
    }
    public IActionResult Create(int id)
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(TaskItem task)
    {
        _context.Tasks.Add(task);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Details(int id)
    {
        var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }
        return View(task);
    }
    public IActionResult Edit(int id)
    {
        var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }
        return View(task);
    }
    [HttpPost]
    public IActionResult Edit(TaskItem task)
    {
        _context.Tasks.Update(task);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
    public IActionResult Delete(int id)
    {
        var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }
        return View(task);
    }
    [HttpPost]
public IActionResult DeleteConfirmed(int id)
    {
        var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
        if (task != null)
        {
            _context.Tasks.Remove(task);
            _context.SaveChanges();
        
        }
        
        return RedirectToAction("Index");
    }

}