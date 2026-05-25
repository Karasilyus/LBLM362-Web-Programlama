using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInfoSystem.Models;
using StudentInfoSystem.Data;   

namespace StudentInfoSystem.Controllers;

public class StudentController : Controller
{
    private readonly AppDbContext _context;
    public StudentController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var students = _context.Students.ToList();
        return View(students);
    }

    public IActionResult Details(int id)
    {
        var student = _context.Students
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .FirstOrDefault(s => s.Id == id);
        if(student == null)
        {
            return NotFound();
        }
        return View(student);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Student student)
    {
        if(ModelState.IsValid)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(student);
        
    }

    public IActionResult Edit(int id)
    {
        var student = _context.Students.FirstOrDefault(s => s.Id == id);
        if(student == null)
        {
            return NotFound();
        }
        return View(student);
    }

    [HttpPost]
    public IActionResult Edit(int id, Student student)
    {
        if(id != student.Id)
        {
            return NotFound();
        }

        if(ModelState.IsValid)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(student);
    }

    public IActionResult Delete(int id)
    {
        var student = _context.Students.FirstOrDefault(s => s.Id == id);
        if(student == null)
        {
            return NotFound();
        }
        return View(student);
    }
    
    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        var student = _context.Students.FirstOrDefault(s => s.Id == id);
        if(student != null)
        {
            _context.Students.Remove(student);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    
    }
}