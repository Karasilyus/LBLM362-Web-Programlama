using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInfoSystem.Models;
using StudentInfoSystem.Data;

namespace StudentInfoSystem.Controllers;

public class EnrollmentController : Controller
{
    private readonly AppDbContext _context;
    public EnrollmentController(AppDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var enrollments = _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .ToList();
        return View(enrollments);
    }
    public IActionResult Create()
    {
        var students = _context.Students.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.FullName }).ToList();
        var courses = _context.Courses.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.CourseName }).ToList();
        
        ViewBag.Students = students;
        ViewBag.Courses = courses;
        return View();
    }
    [HttpPost]
    public IActionResult Create(Enrollment enrollment)
    {
        try
        {
            if(!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
            }

            if(ModelState.IsValid)
            {
                _context.Enrollments.Add(enrollment);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            ModelState.AddModelError("", $"Error saving enrollment: {ex.InnerException?.Message}");
        }
        
        var students = _context.Students.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.FullName }).ToList();
        var courses = _context.Courses.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.CourseName }).ToList();
        
        ViewBag.Students = students;
        ViewBag.Courses = courses;
        return View(enrollment);
    }
    public IActionResult Delete(int id)
    {
        var enrollment = _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefault(e => e.Id == id);
        if(enrollment == null)
        {
            return NotFound();
        }
        return View(enrollment);
    }

    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        var enrollment = _context.Enrollments.FirstOrDefault(e => e.Id == id);
        if(enrollment != null)
        {
            _context.Enrollments.Remove(enrollment);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}


