using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using System.Collections.Generic;


namespace MyMvcApp.Controllers;

public class ProductController : Controller
{
    static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Phone", Price = 1000 },
            new Product { Id = 2, Name = "Laptop", Price = 2500 },
        
        };
        public IActionResult Index()
    {
        
        return View(products);
    }
    public IActionResult Details(int id)
    {
        var product =products.FirstOrDefault(p => p.Id == id);
        return View(product);
    }
    public IActionResult Edit(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        return View(product);
    }
    [HttpPost]
    public IActionResult Edit(Product product)
    {
        var existingProduct = products.FirstOrDefault(p => p.Id == product.Id);
        if (existingProduct != null)
        {
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
        }
        return RedirectToAction("Index");
        
    }


    public IActionResult Delete(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            products.Remove(product);
        }
        return RedirectToAction("Index");
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        product.Id = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;
        products.Add(product);
        return RedirectToAction("Index");
    }
}   


