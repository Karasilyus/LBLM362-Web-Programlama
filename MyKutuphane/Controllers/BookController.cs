using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyKutuphane.Models;
using System.Collections.Generic;

namespace MyKutuphane.Controllers;

public class BookController : Controller
{

     static List<Book> books = new List<Book>
        {
            new Book { Id = 1, BookName = "C++", AuthorName = "Hamdi Aydin", Category = "Programming", PublishYear = 2020, IsAvailable = true },
            new Book { Id = 2, BookName = "C#", AuthorName = "Efe Aydin", Category = "Programming", PublishYear = 2021, IsAvailable = true },
            new Book { Id = 3, BookName = "Java", AuthorName = "Mustafa Aydin", Category = "Programming", PublishYear = 2019, IsAvailable = false },
            new Book { Id = 4, BookName = "Python", AuthorName = "Hüsniye Aydin", Category = "Programming", PublishYear = 2022, IsAvailable = true },
            new Book { Id = 5, BookName = "JavaScript", AuthorName = "Su Aydin", Category = "Programming", PublishYear = 2020, IsAvailable = true },
        
        };
    


    public IActionResult Index()
    {
        return View(books);
    }

    public IActionResult Details(int id)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        return View(book);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Book book)
    {
        book.Id = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;
        books.Add(book);
        
        return RedirectToAction("Index");
    }
   
    public IActionResult Edit(int id)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        return View(book);
    }

[HttpPost]
    public IActionResult Edit(Book book)
    {
        var existingBook = books.FirstOrDefault(b => b.Id == book.Id);
        if (existingBook != null)
        {
            existingBook.BookName = book.BookName;
            existingBook.AuthorName = book.AuthorName;
            existingBook.Category = book.Category;
            existingBook.PublishYear = book.PublishYear;
            existingBook.IsAvailable = book.IsAvailable;    
        }
        return RedirectToAction("Index");
    }

public IActionResult Delete(int id)
    {
       var book = books.FirstOrDefault(b => b.Id == id);
        if (book != null)
        {
            books.Remove(book);
        }
        return RedirectToAction("Index");
    }

    public IActionResult DeleteConfirmed(int id){
        return View();
    }
}
