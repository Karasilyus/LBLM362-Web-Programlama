using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInfoSystem.Models;
using StudentInfoSystem.Data;

namespace StudentInfoSystem.Controllers;

public class CourseController : Controller
{
    private readonly AppDbContext _context;
    public CourseController(AppDbContext context)
    {
        _context = context;
    }
    
    public IActionResult Index()
    {
        var courses = _context.Courses.ToList();
        return View(courses);
    }

    public IActionResult Details(int id)
    {
        var course = _context.Courses
            .Include(c => c.Enrollments)
            .ThenInclude(e => e.Student)
            .FirstOrDefault(c => c.Id == id);
        if(course == null)
        {
            return NotFound();
        }
        return View(course);
    }

    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(Course course)
    {
        if(ModelState.IsValid)
        {
            _context.Courses.Add(course);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(course);
    }

    public IActionResult Edit(int id)
    {
        var course = _context.Courses.FirstOrDefault(c => c.Id == id);
        if(course == null)
        {
            return NotFound();
        }
        return View(course);
    }

    [HttpPost]
    public IActionResult Edit(int id, Course course)
    {
        if(id != course.Id)
        {
            return NotFound();
        }

        if(ModelState.IsValid)
        {
            _context.Courses.Update(course);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(course);
    }

    public IActionResult Delete(int id)
    {
        var course = _context.Courses.FirstOrDefault(c => c.Id == id);
        if(course == null)
        {
            return NotFound();
        }
        return View(course);
    }

    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        var course = _context.Courses.FirstOrDefault(c => c.Id == id);
        if(course != null)
        {
            _context.Courses.Remove(course);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    
    }


}